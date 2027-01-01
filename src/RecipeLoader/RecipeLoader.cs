using System;
using System.Collections.Generic;
using MechanicalExpanse.extension;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace MechanicalExpanse.RecipeLoader;

public class RecipeLoader : ModSystem
{

    private ReciperRegister _reciperRegister= new ReciperRegister();
    
    public override double ExecuteOrder() => 1;
    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Server;
   
       
    public override void Start(ICoreAPI api)
    {
        
        ReciperRegister.ChisselRecipes = api.RegisterRecipeRegistry<RecipeRegistryGeneric<ChisselingRecipe>>("chisselrecipe").Recipes;
    }

    
    public override void AssetsLoaded(ICoreAPI api)
    {
        ICoreServerAPI serverApi = api as ICoreServerAPI;
        if (serverApi == null)
            return;
        
        
        LoadRecipes<ChisselingRecipe>(serverApi, "chisseling", "recipes/chisseling", false, delegate(IRecipeBase r)
        {
            r.RecipeId = ReciperRegister.ChisselRecipes.Count+ 1;
            ReciperRegister.ChisselRecipes.Add(r as ChisselingRecipe);
        });
        serverApi.World.Logger.StoryEvent(Lang.Get("Mechanizing..."));
    }
    
    
    
    public static void LoadRecipes<TRecipe>(ICoreServerAPI api, string name, string path, bool classExclusiveRecipes, Action<IRecipeBase> registerDelegate) where TRecipe : IRecipeBase
    {
        Dictionary<AssetLocation, JToken> files = api.Assets.GetMany<JToken>(api.Logger, path);
        int recipeQuantity = 0;

        int recipesLoaded = 0;
        int failedResolveCount = 0;

        foreach ((AssetLocation location, JToken content) in files)
        {
            if (content is JObject recipeObject)
            {
                TRecipe? parsedContent = recipeObject.ToObject<TRecipe>(location.Domain);
                if (parsedContent == null)
                {
                    api.Logger.Error($"Failed to parse {name} recipe: {location}");
                    continue;
                }

                LoadRecipe(api, location, parsedContent, classExclusiveRecipes, registerDelegate, loaded: ref recipesLoaded, failedResolveCount: ref failedResolveCount);
                recipeQuantity++;
            }
            else if (content is JArray arrayOfRecipes)
            {
                foreach (JToken token in arrayOfRecipes)
                {
                    TRecipe? parsedContent = token.ToObject<TRecipe>(location.Domain);
                    if (parsedContent == null)
                    {
                        api.Logger.Error($"Failed to parse {name} recipe: {location}");
                        continue;
                    }

                    LoadRecipe(api, location, parsedContent, classExclusiveRecipes, registerDelegate, loaded: ref recipesLoaded, failedResolveCount: ref failedResolveCount);
                    recipeQuantity++;
                }
            }
        }

        if (failedResolveCount > 0)
        {
            api.Logger.Event($"{recipeQuantity} {name} recipes loaded from {files.Count} files, failed to resolve {failedResolveCount} recipes");
        } else
        {
            api.Logger.Event($"{recipeQuantity} {name} recipes loaded from {files.Count} files");
        }
            

        RecipeBase.CollectiblePreSearchResultsCache.Clear();
    }

    public static void LoadRecipe(ICoreServerAPI api, AssetLocation assetLocation, IRecipeBase recipe, bool classExclusiveRecipes, Action<IRecipeBase> registerDelegate, ref int loaded, ref int failedResolveCount)
    {
        if (!recipe.Enabled) return;

        if (!classExclusiveRecipes)
        {
            recipe.RequiresTrait = null;
        }

        if (recipe.Name == null)
        {
            recipe.Name = assetLocation;
        }

        recipe.OnParsed(api.World);

        IEnumerable<IRecipeBase> recipes = recipe.GenerateRecipesForAllIngredientCombinations(api.World);

        foreach (IRecipeBase subRecipe in recipes)
        {
            if (subRecipe.Resolve(api.World, "RecipeLoader"))
            {
                registerDelegate.Invoke(subRecipe);
                loaded++;
            }
            else
            {
                failedResolveCount++;
            }
        }
    }
}
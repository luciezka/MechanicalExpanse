using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace MechanicalExpanse.extension;

public class ReciperRegister : ModSystem
{

    public static List<ChisselingRecipe> ChisselRecipes = new List<ChisselingRecipe>();
    private ICoreAPI api;

    public override void StartPre(ICoreAPI api)
    {
        api = this.api;
        base.StartPre(api);
    }

    public override void Start(ICoreAPI api)
    {
      //  ChisselRecipes = api.RegisterRecipeRegistry<RecipeRegistryGeneric<ChisselingRecipe>>("chisselrecipe").Recipes;
    }
   
    
    public void RegisterChisselingRecipe(ChisselingRecipe recipe)
    {
        if (!RecipeRegistrySystem.canRegister)
            throw new InvalidOperationException(
                "Coding error: Can no long register chisseling recipes. Register them during AssetsLoad/AssetsFinalize and with ExecuteOrder < 99999");
        recipe.RecipeId = ChisselRecipes.Count + 1;
        if (recipe.Code == (AssetLocation)null)
            this.api.Logger.Warning(
                "Chisseling recipe with output {0} has no code. For 1.23 all Chisseling recipes need to have a unique, unchanging code",
                (object)recipe.Output.Code);
        else if (ChisselRecipes.FirstOrDefault<ChisselingRecipe>(
                     (System.Func<ChisselingRecipe, bool>)(r => r.Code == recipe.Code)) != null)
            this.api.Logger.Warning(
                "Chisseling recipe with output {0} has a code that is already used by another recipe. For 1.23 all Chisseling recipes need to have a unique, unchanging code",
                (object)recipe.Output.Code);
        ChisselRecipes.Add(recipe);
    }

    
}
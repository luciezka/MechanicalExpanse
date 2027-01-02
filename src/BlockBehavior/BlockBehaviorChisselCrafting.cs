using System.Linq;
using MechanicalExpanse.extension;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace MechanicalExpanse.BlockBehavior;

public class BlockBehaviorChisselCrafting : Vintagestory.API.Common.BlockBehavior
{
    public BlockBehaviorChisselCrafting(Block block) : base(block)
    {
    }


    public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ref EnumHandling handling)
    {
        handling = EnumHandling.PassThrough;

        ItemSlot slot = byPlayer.InventoryManager.ActiveHotbarSlot;
        if (slot == null || slot.Empty) return false;
        if (world.BlockAccessor.GetBlockEntity(blockSel.Position) is not BlockEntityChisel chisel) return false;

        ChisselingRecipe? recipe = FindRecipe(world, chisel, slot.Itemstack);
        if (recipe == null) return false;

       
        if (!world.Claims.TryAccess(byPlayer, blockSel.Position, EnumBlockAccessFlags.BuildOrBreak)) return false;

        handling = EnumHandling.PreventSubsequent;
        if (world.Side == EnumAppSide.Server)
        {
            Craft(world, byPlayer, blockSel.Position.Copy(), slot, recipe);
        }

        return true;
    }
    
    private static ChisselingRecipe? FindRecipe(IWorldAccessor world, BlockEntityChisel chisel, ItemStack held)
    {
        var recipes = ReciperRegister.ChisselRecipes;
        var candidates = recipes.Where(r => r.Ingredient?.SatisfiesAsIngredient(held) == true).ToList();
        if (candidates.Count == 0) return null;

        chisel.ConvertToVoxels(out BoolArray16x16x16 voxels, out byte[,,] materials);

        return candidates.FirstOrDefault(r => ShapeMatches(world, chisel, r, voxels, materials));
    }
    
    private static bool ShapeMatches(IWorldAccessor world, BlockEntityChisel chisel, ChisselingRecipe recipe,
        BoolArray16x16x16 voxels, byte[,,] materials)
    {
        for (int rotation = 0; rotation < 4; rotation++)
        {
            if (MatchesRotated(world, chisel, recipe, voxels, materials, rotation)) return true;
        }

        return false;
    }

    
    private static bool MatchesRotated(IWorldAccessor world, BlockEntityChisel chisel, ChisselingRecipe recipe,
        BoolArray16x16x16 voxels, byte[,,] materials, int rotation)
    {
        for (int x = 0; x < 16; x++)
        {
            for (int z = 0; z < 16; z++)
            {
               
                const int last = 15; 

                int recipeX;
                int recipeZ;

                switch (rotation)
                {
                    case 1:
                        recipeX = last - z;
                        recipeZ = x;
                        break;

                    case 2: 
                        recipeX = last - x;
                        recipeZ = last - z;
                        break;

                    case 3: 
                        recipeX = z;
                        recipeZ = last - x;
                        break;

                    default: 
                        recipeX = x;
                        recipeZ = z;
                        break;
                }
                
                for (int y = 0; y < 16; y++)
                {
                    if (voxels[x, y, z] != recipe.Voxels[recipeX, y, recipeZ]) return false;

                    if (voxels[x, y, z] && !recipe.MatchesMaterial(world.GetBlock(chisel.BlockIds[materials[x, y, z]])))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
    
    private static void Craft(IWorldAccessor world, IPlayer byPlayer, BlockPos pos, ItemSlot slot, ChisselingRecipe recipe)
    {
        ItemStack output = recipe.Output.ResolvedItemStack.Clone();

        if (byPlayer.WorldData.CurrentGameMode != EnumGameMode.Creative)
        {
            CraftingRecipeIngredient ingredient = recipe.Ingredient!;
            if (ingredient.IsTool)
            {
                slot.Itemstack.Collectible.DamageItem(world, byPlayer.Entity, slot, ingredient.ToolDurabilityCost);
            }
            else if (ingredient.Consume)
            {
                slot.TakeOut(ingredient.Quantity);
            }

            slot.MarkDirty();
        }

        if (recipe.PlaceOutput && output.Class == EnumItemClass.Block)
        {
            world.BlockAccessor.SetBlock(output.Block.Id, pos, output);
            output.StackSize--;
        }
        else
        {
            world.BlockAccessor.SetBlock(0, pos);
        }

        world.BlockAccessor.TriggerNeighbourBlockUpdate(pos);

        if (output.StackSize > 0 && !byPlayer.InventoryManager.TryGiveItemstack(output, true))
        {
            world.SpawnItemEntity(output, pos.ToVec3d().Add(0.5, 0.5, 0.5));
        }

        world.PlaySoundAt(new AssetLocation("sounds/player/build"), pos, 0, null);
    }
}
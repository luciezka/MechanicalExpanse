using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Vintagestory.API.Common;
using Vintagestory.API.Util;

namespace MechanicalExpanse;

public class ChisselingRecipe : LayeredVoxelRecipe, IConcreteCloneable<ChisselingRecipe>
{
    public AssetLocation? Code;
    public AssetLocation[]? Materials;
    public int Depth;
    public bool PlaceOutput;
    public override int QuantityLayers => 16;
    public override string RecipeCategoryCode => "chisseling";

    public override void OnParsed(IWorldAccessor world)
    {
        base.OnParsed(world);

        if (Depth > 1 && Pattern?.Length == 1)
        {
            Pattern = Enumerable.Repeat(Pattern[0], Depth).ToArray();
        }
        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                for (int k = 0; k < 16; k++)
                {
                    var value =  Pattern[i][j].ToCharArray();
                    Voxels[i,j,k] = value[k].ToString() == "#" ? true : false;
                }
            }
        }
    }

    public bool MatchesMaterial(Block block)
    {
        if (Materials == null || Materials.Length == 0) return true;
        return Materials.Any(wildcard => WildcardUtil.Match(wildcard, block.Code));
    }

    protected override void FillPlaceHolder(string key, string value)
    {
        if (Code != null) Code = Code.CopyWithPath(Code.Path.Replace($"{{{key}}}", value));
        base.FillPlaceHolder(key, value);
    }

    public override ChisselingRecipe Clone()
    {
        ChisselingRecipe recipe = new();
        CloneTo(recipe);
        recipe.Code = Code?.Clone();
        recipe.Materials = Materials?.Select(material => material.Clone()).ToArray();
        recipe.Depth = Depth;
        recipe.PlaceOutput = PlaceOutput;
        return recipe;
    }
    
    public override void ToBytes(BinaryWriter writer)
    {
        base.ToBytes(writer);
        writer.Write(PlaceOutput);
        writer.WriteArray(Materials?.Select(material => material.ToString()).ToArray() ?? new string[0]);
    }

    public override void FromBytes(BinaryReader reader, IWorldAccessor resolver)
    {
        base.FromBytes(reader, resolver);
        PlaceOutput = reader.ReadBoolean();
        Materials = reader.ReadStringArray().Select(code => new AssetLocation(code)).ToArray();
    }
}
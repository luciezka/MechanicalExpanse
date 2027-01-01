using System;
using System.Runtime.CompilerServices;
using Vintagestory.API.Common;

namespace MechanicalExpanse;

public class ChisselingRecipe : LayeredVoxelRecipe, IConcreteCloneable<ChisselingRecipe>
{
    
    
    public AssetLocation? Code;
    private IConcreteCloneable<ChisselingRecipe> _concreteCloneableImplementation;

    public override int QuantityLayers => 16;
    public override string RecipeCategoryCode => "chisseling";
    
    
    
    protected override void FillPlaceHolder(string key, string value)
    {
        if (this.Code != (AssetLocation) null)
            this.Code = this.Code.CopyWithPath(this.Code.Path.Replace($"{{{key}}}", value));
        base.FillPlaceHolder(key, value);
    }


    ChisselingRecipe IConcreteCloneable<ChisselingRecipe>.Clone()
    {
        throw new NotImplementedException();
    }

    public override RecipeBase Clone()
    {
        throw new NotImplementedException();
    }
}
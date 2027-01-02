using System;
using System.Collections.Generic;
using System.Linq;
using MechanicalExpanse.BlockBehavior;
using Vintagestory.API.Client;
using Vintagestory.API.Server;
using Vintagestory.API.Config;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace MechanicalExpanse;

public class MechanicalExpanseModSystem : ModSystem
{
    private ICoreAPI api;
    public override void StartPre(ICoreAPI api)
    {
        api.RegisterBlockBehaviorClass("ChisselCrafting", typeof(BlockBehaviorChisselCrafting));

    }
    
    public override void AssetsFinalize(ICoreAPI api)
    {
        foreach (Block block in api.World.Blocks)
        {
            if (block is not BlockChisel) continue;

            var behavior = new BlockBehaviorChisselCrafting(block) { propertiesAtString = "{}" };
            block.BlockBehaviors = block.BlockBehaviors.Append(behavior).ToArray();
            block.CollectibleBehaviors= block.CollectibleBehaviors.Append(behavior).ToArray();
        }
    }
}
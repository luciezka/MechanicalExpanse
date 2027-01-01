using System;
using System.Collections.Generic;
using System.Linq;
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
        this.api = api;
    }
}
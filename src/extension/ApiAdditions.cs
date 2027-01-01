using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace MechanicalExpanse.extension;

public class ApiAdditions
{
        public static void RegisterChisselingRecipe(ReciperRegister reciperRegister, ChisselingRecipe r)
        {
            reciperRegister.RegisterChisselingRecipe(r);
        }   
    
}
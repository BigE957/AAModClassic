using Terraria.ModLoader;

namespace AAModClassic._CrossMod.ModOfRedemption
{
    public class ModOfRedemption : ModSystem
    {
        internal static Mod modOfRedemption = null;
        public static bool IsEnabled => modOfRedemption != null;

        public override void Load()
        {
            ModLoader.TryGetMod("Redemption", out modOfRedemption);
        }

        public static object Call(params object[] args) => modOfRedemption?.Call(args);
    }
}

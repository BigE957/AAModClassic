using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit
{
    public  class RajahRabbit_Unofficial_Carrot : ModProjectile
    {
        public override string Texture => "AAModClassic/_Content/Bunny/__Hardmode/NPCs/__BossRajahRabbit/RajahRabbit_Carrot";

        public ref float Gravity => ref Projectile.ai[0];
        public ref float Angling => ref Projectile.ai[1];

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 360;
        }

        public override void AI()
        {
            if(Angling != 0)
                Projectile.velocity = Projectile.velocity.RotatedBy(Angling);

            if (Gravity != 0)
                Projectile.velocity.Y += Gravity;

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.timeLeft < 60)
            {
                Projectile.scale = Projectile.timeLeft / 60f;
                Projectile.damage = 0;
            }
        }

        public override bool? CanHitNPC(NPC target) => target.CountsAsACritter ? false : null;

        public override void OnKill(int timeleft)
        {
            for (int num468 = 0; num468 < 20; num468++)
            {
                int num469 = Dust.NewDust(Projectile.Center, Projectile.width, Projectile.height, ModContent.DustType<Dusts.CarrotDust>(), -Projectile.velocity.X * 0.2f,
                    -Projectile.velocity.Y * 0.2f, 100);
                Main.dust[num469].velocity *= 2f;
            }
        }
    }
}

using AAModClassic._Content._Misc.__Hardmode.Items.Consumables;
using AAModClassic._Content.Bunny.__Hardmode.NPCs.__BossRajahRabbit;
using AAModClassic._Content.Bunny._PostMoonlord.NPCs.__BossRajahRabbitA;
using AAModClassic._CrossMod.ModOfRedemption;
using AAModClassic._Unofficial.Content.Bunny.___PreHardmode.NPCs;
using AAModClassic.Base;
using AAModClassic.Utilities;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace AAModClassic._Unofficial.Content.Bunny
{
    public class RajahReputationSystem : ModSystem
    {
        internal static HashSet<int> NPCsWhoHurtBunnies = [];

        public override void ClearWorld()
        {
            NPCsWhoHurtBunnies.Clear();
        }

        public override void PostUpdateNPCs()
        {
            if (NPCsWhoHurtBunnies.Count > 0)
                NPCsWhoHurtBunnies.RemoveWhere(i => !Main.npc[i].active);
        }
    }

    public enum RajahReputation : int
    {
        Irredeemable = -3,
        Evil,
        Dubious,
        Neutral = 0,
        Kind,
        Good,
        Paragon = 3
    }

    public class RajahReputationPlayer : ModPlayer
    {
        public bool HasMetRajah = false;
        public float MyRajahReputation = 0f;
        public bool BeyondSaving = false;
        public bool ThinIce = false;
        public bool HasActivatedBunnySanctuary = false;
        public RajahReputation Reputation 
        { 
            get  
            {
                if (BeyondSaving)
                    return RajahReputation.Irredeemable;

                float trueRep = MyRajahReputation;

                if(ModOfRedemption.IsEnabled)
                {
                    int morAlignment = (int)ModOfRedemption.Call("alignment");
                    trueRep = trueRep + (morAlignment * 0.075f);
                }

                return trueRep switch
                {
                    <= -1f => RajahReputation.Irredeemable,
                    <= -0.5f => RajahReputation.Evil,
                    <= -0.25f => RajahReputation.Dubious,
                    >= 1f => RajahReputation.Paragon,
                    >= 0.5f => RajahReputation.Good,
                    >= 0.25f => RajahReputation.Kind,
                    _ => RajahReputation.Neutral
                };
            } 
        }

        public void ModifyReputation(float change)
        {
            if (BeyondSaving)
                return;

            if (!HasMetRajah)
                change /= 2f;

            if (ThinIce && change <= -0.03f)
            {
                MyRajahReputation = 0.75f;
                RajahReputationUtils.SpawnRajah(Player, Player.Center - Vector2.UnitY * -2000);
                return;
            }

            if (MyRajahReputation > -0.25f && MyRajahReputation + change <= -0.25f)
                BaseUtility.Chat(Language.GetTextValue("Mods.AAModClassic.Common.RajahGlobalInfo3"), 107, 137, 179);

            MyRajahReputation += change;
            if (Reputation == RajahReputation.Irredeemable)
                BeyondSaving = true;
        }

        public void ResetReputation()
        {
            HasMetRajah = false;
            MyRajahReputation = 0f;
            BeyondSaving = false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.IsBunny())
            {
                Player.ModifyRajahReputation((target.life <= 0) ? -0.05f : -0.001f);
                if (target.life <= 0)
                    target.GetGlobalNPC<BunnyDeathGlobalNPC>().DeathType = RabbitDeathType.KilledByEnemy;
            }
            else if (target.IsGoodToKill())
                Player.ModifyRajahReputation((target.life <= 0) ? 0.075f : 0.0015f);
            else if (RajahReputationSystem.NPCsWhoHurtBunnies.Contains(target.whoAmI))
                Player.ModifyRajahReputation((target.life <= 0) ? 0.1f : 0.002f);
        }

        public override void SaveData(TagCompound tag)
        {
            tag.Add("HasMetRajah", HasMetRajah);
            tag.Add("MyRajahReputation", MyRajahReputation);
            tag.Add("BeyondSaving", BeyondSaving);
            tag.Add("HasEnteredBunnySanctuary", HasActivatedBunnySanctuary);
        }

        public override void LoadData(TagCompound tag)
        {
            ResetReputation();

            tag.TryGet("HasMetRajah", out HasMetRajah);
            tag.TryGet("MyRajahReputation", out MyRajahReputation);
            tag.TryGet("BeyondSaving", out BeyondSaving);
            tag.TryGet("HasEnteredBunnySanctuary", out HasActivatedBunnySanctuary);
        }
    }

    public static class RajahReputationUtils
    {
        public static readonly HashSet<int> BunnyTypes = 
        [
            NPCID.Bunny,
            NPCID.GoldBunny,
            NPCID.BunnySlimed,
            NPCID.BunnyXmas,
            NPCID.ExplosiveBunny,
            NPCID.GemBunnyAmber,
            NPCID.GemBunnyAmethyst,
            NPCID.GemBunnyDiamond,
            NPCID.GemBunnyEmerald,
            NPCID.GemBunnyRuby,
            NPCID.GemBunnySapphire,
            NPCID.GemBunnyTopaz,
            NPCID.TownBunny,
            NPCID.PartyBunny,
            ModContent.NPCType<WoundedBunny>()
        ];

        public static readonly HashSet<int> BetterOffDeadTypes =
        [
            NPCID.CorruptBunny,
            NPCID.CrimsonBunny
        ];

        public static void ModifyRajahReputation(this Player player, float change) => player.GetModPlayer<RajahReputationPlayer>().ModifyReputation(change);

        public static bool IsBunny(this NPC npc) => BunnyTypes.Contains(npc.type);

        public static bool IsGoodToKill(this NPC npc) => BetterOffDeadTypes.Contains(npc.type);

        public static bool CanBecomeWounded(this NPC npc) => npc.type == NPCID.Bunny && !npc.SpawnedFromStatue && !npc.GetGlobalNPC<BunnyDeathGlobalNPC>().BeenHealed;

        public static bool SpawnRajah(Player player, Vector2 npcCenter)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return false;

            bool awakened = NPC.downedMoonlord || NPCExtensions.BeenKilled<RajahRabbit>();
            int rajahType = awakened ? ModContent.NPCType<RajahRabbitA>() : ModContent.NPCType<RajahRabbit>();

            if (NPC.AnyNPCs(rajahType))
                return false;

            NPC npc = NPC.NewNPCDirect(NPC.GetBossSpawnSource(player.whoAmI), (int)npcCenter.X, (int)npcCenter.Y, rajahType, 0, 0, 0, player.whoAmI);
            npc.Center = npcCenter;
            npc.netUpdate = true;

            SoundEngine.PlaySound(new SoundStyle("AAModClassic/Sounds/Rajah"), npc.Center);

            ChatUtils.Chat(npc.TypeName + " " + Language.GetTextValue("Mods.AAModClassic.Common.BosshasAwoken"), new Color(175, 75, 255));
            return awakened;
        }
    }

    public class BunnyCarrotGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.IsBunny();
        public bool FedCarrot = false;
    }

    public class RajahReputationGlobalNPC : GlobalNPC
    {
        public override bool PreHoverInteract(NPC npc, bool mouseIntersects)
        {
            Point tileCoords = npc.Hitbox.ClosestPointInRect(Main.LocalPlayer.Center).ToTileCoordinates();
            bool inRange = Main.LocalPlayer.InInteractionRange(tileCoords.X, tileCoords.Y, TileReachCheckSettings.Simple);

            if (!mouseIntersects || !inRange)
                return true;

            if (!npc.IsBunny() || npc.type == ModContent.NPCType<WoundedBunny>() || npc.GetGlobalNPC<BunnyCarrotGlobalNPC>().FedCarrot)
                return true;

            if (Main.LocalPlayer.HasItem(ModContent.ItemType<Carrot>()))
            {
                Player player = Main.LocalPlayer;
                player.noThrow = 2;
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = ModContent.ItemType<Carrot>();

                if (!player.dead && Main.mouseRight)
                {
                    if (PlayerInput.UsingGamepad)
                        player.releaseInventory = false;

                    if (!player.tileInteractionHappened && Main.LocalPlayer.ConsumeItem(ModContent.ItemType<Carrot>()))
                    {
                        player.ModifyRajahReputation(0.025f);
                        npc.GetGlobalNPC<BunnyCarrotGlobalNPC>().FedCarrot = true;
                        SoundEngine.PlaySound(SoundID.Item2, npc.Center);
                    }
                }

                return false;
            }

            return true;
        }

        public override void OnChatButtonClicked(NPC npc, bool firstButton)
        {
            if (npc.type == NPCID.TownBunny && firstButton)
                Main.LocalPlayer.ModifyRajahReputation(0.001f);
        }

        public override void ModifyHitNPC(NPC npc, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.CanBecomeWounded())
                modifiers.SetMaxDamage(target.life - 1);
        }

        public override void OnHitNPC(NPC npc, NPC target, NPC.HitInfo hit)
        {
            if (target.IsBunny())
            {
                RajahReputationSystem.NPCsWhoHurtBunnies.Add(npc.whoAmI);

                bool canBecomeWounded = target.CanBecomeWounded();
                if (target.life <= (canBecomeWounded ? 1 : 0))
                {
                    target.GetGlobalNPC<BunnyDeathGlobalNPC>().DeathType = RabbitDeathType.KilledByEnemy;
                    if (canBecomeWounded)
                    {
                        target.Transform(ModContent.NPCType<WoundedBunny>());
                        target.life = 1;
                    }
                }
            }
        }
    }

    public class RajahReputationGlobalItem : GlobalItem
    {
        public override void OnCreated(Item item, ItemCreationContext context)
        {
            if (context is RecipeItemCreationContext)
            {
                switch (item.type)
                {
                    case ItemID.ExplosiveBunny:
                        Main.LocalPlayer.ModifyRajahReputation(-0.06f);
                        break;
                    case ItemID.BunnyStew:
                        Main.LocalPlayer.ModifyRajahReputation(-0.04f);
                        break;
                }
            }
            else if (context is BuyItemCreationContext)
            {
                switch (item.type)
                {
                    case ItemID.DontHurtCrittersBook:
                        Main.LocalPlayer.ModifyRajahReputation(0.05f);
                        break;
                    case ItemID.LicenseBunny:
                        Main.LocalPlayer.ModifyRajahReputation(0.05f);
                        break;
                }
            }
        }
    }
}

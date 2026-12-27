using AAModClassic._Content.Bunny.__Hardmode.NPCs.__BossRajahRabbit;
using AAModClassic._Unofficial.Content.Bunny.__Hardmode.NPCs.BossRajahRabbit;
using AAModClassic.UI.Dialogue;
using AAModClassic.Utilities;
using AAModClassic.Utilities.AbstractsLikeDigitalCircus.NPCs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.___PreHardmode.NPCs
{
    public enum AmbientRajahState : byte
    {
        Stalking,
        AtGrave,
    }

    public class AmbientRajahRabbit : ModNPC
    {
        public override string Texture => "AAModClassic/_Content/Bunny/__Hardmode/NPCs/__BossRajahRabbit/RajahRabbit";

        private const string DialoguePath = "Mods.AAModClassic.DialogueTrees.Rajah.";

        public static readonly DialoguePool<(Player player, AmbientRajahRabbit self)> pool = new(
            // Graves
            (DialoguePath + "Graves.First", (ctx) => ctx.self.MyState == AmbientRajahState.AtGrave, 200, false),
            (DialoguePath + "Graves.Good", (ctx) => ctx.self.MyState == AmbientRajahState.AtGrave && Reputation(ctx.player) >= RajahReputation.Good, 199, true),
            (DialoguePath + "Graves.Kind", (ctx) => ctx.self.MyState == AmbientRajahState.AtGrave && Reputation(ctx.player) == RajahReputation.Kind, 199, true),
            (DialoguePath + "Graves.Neutral", (ctx) => ctx.self.MyState == AmbientRajahState.AtGrave && Reputation(ctx.player) == RajahReputation.Neutral, 199, true),
            (DialoguePath + "Graves.Dubious", (ctx) => ctx.self.MyState == AmbientRajahState.AtGrave && Reputation(ctx.player) <= RajahReputation.Dubious, 199, true)
        );

        private static RajahReputation Reputation(Player p) => p.GetModPlayer<RajahReputationPlayer>().Reputation;

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Rajah Rabbit");
            Main.npcFrameCount[NPC.type] = 8;
            this.HideFromBestiary();

            DialogueUISystem.DialogueTreeSetup += RajahModifyTree;
            DialogueUISystem.ResponseSelect += RajahDialogueReponseClicked;
            DialogueUISystem.DialogueEnd += RajahDialogueEnd;
        }

        private static void RajahModifyTree(string treeKey, ref DialogueTree tree)
        {
            if (DialogueUISystem.CurrentContext.Arguments[0] < 0 || DialogueUISystem.CurrentContext.Arguments[0] > 200)
                return;

            NPC npc = Main.npc[(int)DialogueUISystem.CurrentContext.Arguments[0]];

            if (!npc.active || npc.ModNPC is not AmbientRajahRabbit)
                return;

            string name = treeKey.Replace(DialoguePath, "");
            RabbitDeathType t = (RabbitDeathType)npc.ai[0];

            switch (name)
            {
                case "Grave.First":
                    switch (t)
                    {
                        case RabbitDeathType.KilledByCircumstance:
                            tree.Dialogues[3].Responses[0].Unlocked = false;
                            tree.Dialogues[3].Responses[2].Unlocked = false;
                            tree.Dialogues[11].Responses[0].Unlocked = false;
                            tree.Dialogues[11].Responses[2].Unlocked = false;
                            break;
                        case RabbitDeathType.KilledByEnemy:
                            tree.Dialogues[3].Responses[0].Unlocked = false;
                            tree.Dialogues[11].Responses[0].Unlocked = false;
                            break;
                        case RabbitDeathType.KilledByPlayer:
                            tree.Dialogues[3].Responses[2].Unlocked = false;
                            tree.Dialogues[11].Responses[2].Unlocked = false;
                            break;
                    }
                    break;
                case "Grave.Neutral":
                    switch (t)
                    {
                        case RabbitDeathType.KilledByPlayer:
                            tree.Dialogues[1].Responses[0].Heading = 2;
                            tree.Dialogues[7].Responses[0].Heading = 2;
                            tree.Dialogues[7].Responses[1].Heading = 2;
                            break;
                        case RabbitDeathType.KilledByCircumstance:
                            tree.Dialogues[7].Responses[0].Unlocked = false;
                            break;
                        case RabbitDeathType.KilledByEnemy:
                            tree.Dialogues[7].Responses[1].Unlocked = false;
                            break;
                    }
                    break;
                case "Grave.Dubious":
                    switch (t)
                    {
                        case RabbitDeathType.KilledByPlayer:
                            tree.Dialogues[2].Responses[0].Heading = -1;
                            break;
                    }
                    break;
            }
        }

        private static void RajahDialogueReponseClicked(string treeKey, int dialogueID, int buttonID)
        {
            if (DialogueUISystem.CurrentContext.Arguments[0] < 0 || DialogueUISystem.CurrentContext.Arguments[0] > 200)
                return;

            NPC npc = Main.npc[(int)DialogueUISystem.CurrentContext.Arguments[0]];

            if (!npc.active || npc.ModNPC is not AmbientRajahRabbit me)
                return;

            string name = treeKey.Replace(DialoguePath, "");
            switch (name)
            {
                case "Grave.First":
                    if ((dialogueID == 4 && buttonID == 0) || dialogueID == 9 || dialogueID == 12)
                        me.RajahLeave();
                    else if ((dialogueID == 6 && buttonID == 1) || (dialogueID == 10 && buttonID == 1))
                        me.RajahEnrage();
                    else if (dialogueID == 8)
                        Main.LocalPlayer.ModifyRajahReputation(buttonID == 0 ? 0.02f : -0.02f);
                    else
                        Main.LocalPlayer.ModifyRajahReputation(0.01f);
                    break;
            }
        }

        private void RajahLeave()
        {
            int p = Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + new Vector2(-80, -16), NPC.velocity, ModContent.ProjectileType<RajahRabbitBookIt>(), 100, 0, Main.myPlayer);
            NPC.active = false;
            NPC.netUpdate = true;
            Main.LocalPlayer.ModifyRajahReputation(0.01f);
        }

        private void RajahEnrage()
        {
            NPC.Transform(ModContent.NPCType<RajahRabbit_Unofficial>());
            NPC.position.X -= 36;
            NPC.ai[3] = -1;
            NPC.netUpdate = true;
            //(NPC.ModNPC as RajahRabbit).Roar(RajahRabbit.RoarTimerMax);
            Main.LocalPlayer.ModifyRajahReputation(-5f);
            Main.LocalPlayer.GetModPlayer<DialoguePlayer>().chattingLastFrame = false;
        }

        private static void RajahDialogueEnd(string treeKey, int dialogueID)
        {
            if (DialogueUISystem.CurrentContext.Arguments[0] < 0 || DialogueUISystem.CurrentContext.Arguments[0] > 200)
                return;

            NPC npc = Main.npc[(int)DialogueUISystem.CurrentContext.Arguments[0]];

            if (!npc.active || npc.ModNPC is not AmbientRajahRabbit me)
                return;

            string name = treeKey.Replace(DialoguePath, "");
            switch (name)
            {
                case "Grave.Good":
                case "Grave.Kind":
                    Main.LocalPlayer.ModifyRajahReputation(0.025f);
                    me.RajahLeave();
                    break;
                case "Grave.Neutral":
                    switch (dialogueID)
                    {
                        case 3:
                            Main.LocalPlayer.ModifyRajahReputation(-0.05f);
                            me.RajahEnrage();
                            break;
                        case 4:
                            Main.LocalPlayer.ModifyRajahReputation(-0.01f);
                            Main.LocalPlayer.GetModPlayer<RajahReputationPlayer>().ThinIce = true;
                            me.RajahLeave();
                            break;
                        case 6:
                            Main.LocalPlayer.ModifyRajahReputation(0.01f);
                            me.RajahLeave();
                            break;
                    }
                    break;
                case "Grave.Dubious":
                    switch (dialogueID)
                    {
                        case 4:
                            Main.LocalPlayer.ModifyRajahReputation(-0.01f);
                            me.RajahEnrage();
                            break;
                        case 5:
                            Main.LocalPlayer.ModifyRajahReputation(0.01f);
                            Main.LocalPlayer.GetModPlayer<RajahReputationPlayer>().ThinIce = true;
                            me.RajahLeave();
                            break;
                    }
                    break;
            }
        }

        public AmbientRajahState MyState { get => (AmbientRajahState)NPC.ai[2]; set => NPC.ai[2] = (float)value; }
        public ref float Uptime => ref NPC.ai[3];
        private enum StalkingState
        {
            Watching,
            Leaving,
            Pouncing
        }
        private float darkening = 0f;

        public override void SetDefaults()
        {
            NPC.width = 60;
            NPC.height = 150;
            NPC.aiStyle = -1;
            NPC.damage = 130;
            NPC.defense = 90;
            NPC.lifeMax = 65000;
            NPC.knockBackResist = 0f;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = new SoundStyle("AAModClassic/Sounds/Rajah");
            NPC.value = Item.buyPrice(0, 1, 10, 0);
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.friendly = true;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            RajahReputationPlayer rep = spawnInfo.Player.GetModPlayer<RajahReputationPlayer>();
            if (rep.Reputation > RajahReputation.Dubious)
                return 0f;

            if (AnyRajah(-1))
                return 0f;

            return 0.5f;
        }

        private static bool AnyRajah(int self)
        {
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.whoAmI == self)
                    continue;

                if (n.type == ModContent.NPCType<AmbientRajahRabbit>() || n.type == ModContent.NPCType<RajahRabbit>() || n.type == ModContent.NPCType<RajahRabbit_Unofficial>())
                    return true;
            }

            return false;
        }

        public override void OnSpawn(IEntitySource source)
        {
            //MyState = AmbientRajahState.AtGrave;
            if (MyState == AmbientRajahState.Stalking)
            {
                NPC.hide = true;
                NPC.noTileCollide = true;
                NPC.noGravity = true;
                NPC.Center = CollisionUtils.FindSurfaceBelow(NPC.Center.ToTileCoordinates(), true).ToWorldCoordinates(8, 36);
                NPC.netUpdate = true;
            }
        }

        public override void AI()
        {
            if(AnyRajah(NPC.whoAmI))
            {
                NPC.active = false;
                return;
            }

            switch (MyState)
            {
                case AmbientRajahState.AtGrave:
                    foreach (Player p in Main.ActivePlayers)
                    {
                        if (p.dead)
                            continue;

                        RajahReputationPlayer repPlayer = p.GetModPlayer<RajahReputationPlayer>();
                        if (repPlayer.Reputation <= RajahReputation.Evil && p.DistanceSQ(NPC.Center) < 102400)
                            RajahEnrage();
                    }
                    break;
                case AmbientRajahState.Stalking:
                    switch ((StalkingState)NPC.ai[1])
                    {
                        case StalkingState.Watching:
                            darkening = 0.5f;
                            foreach (Player p in Main.ActivePlayers)
                            {
                                RajahReputationPlayer repPlayer = p.GetModPlayer<RajahReputationPlayer>();
                                if (p.dead || repPlayer.Reputation > RajahReputation.Dubious)
                                    continue;

                                if (p.DistanceSQ(NPC.Center) < 102400) //320^2
                                {
                                    NPC.ai[1] = (float)(repPlayer.Reputation <= RajahReputation.Evil ? StalkingState.Pouncing : StalkingState.Leaving);
                                    Uptime = 0;
                                    return;
                                }
                            }
                            break;
                        case StalkingState.Leaving:
                            NPC.velocity.Y += 0.05f + Uptime / 40f;
                            darkening += 0.01f;
                            if (Uptime > 120)
                                NPC.active = false;
                            break;
                        case StalkingState.Pouncing:
                            if (Uptime == 0)
                                NPC.velocity.Y = -18f;
                            NPC.velocity.Y += 0.6f;
                            if (darkening > 0f)
                                darkening -= 0.02f;
                            else
                                darkening = 0f;

                            if (NPC.velocity.Y >= 0)
                                RajahEnrage();
                            break;
                    }
                    break;
            }

            Uptime++;
        }

        public override bool CheckActive() => Uptime < 3600;

        public override bool CanChat() => MyState == AmbientRajahState.AtGrave && !Main.LocalPlayer.GetModPlayer<RajahReputationPlayer>().BeyondSaving;

        public override string GetChat()
        {
            int rajahType = ModContent.NPCType<RajahRabbit>();
            Main.BestiaryTracker.Chats.RegisterChatStartWith(ContentSamples.NpcsByNetId[rajahType]);
            Main.BestiaryTracker.Sights.RegisterWasNearby(ContentSamples.NpcsByNetId[rajahType]);

            Main.LocalPlayer.GetModPlayer<RajahReputationPlayer>().HasMetRajah = true;

            Main.LocalPlayer.GetModPlayer<DialoguePlayer>().StartDialogue(NPC, pool.GetTree((Main.LocalPlayer, this)));

            return "";
        }

        public override void FindFrame(int frameHeight)
        {
            int rajahFrameWidth = TextureAssets.Npc[NPC.type].Width() / 4;
            NPC.frame.Width = rajahFrameWidth;
            NPC.frame.X = 0;

            if (NPC.frameCounter++ > 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > frameHeight * 2)
                {
                    NPC.frame.Y = 0;
                }
            }
        }

        public override void DrawBehind(int index)
        {
            if(NPC.hide)
                Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - Vector2.UnitY * 31 - screenPos;
            Rectangle frame = NPC.frame;
            Vector2 origin = frame.Size() * 0.5f;
            if (MyState == AmbientRajahState.Stalking)
            {
                if (drawColor == Color.Black)
                    drawColor = Lighting.GetColor(NPC.Top.ToTileCoordinates());
                if ((StalkingState)NPC.ai[1] != StalkingState.Pouncing)
                {
                    frame.Y = 0;
                    int trim = 108;
                    frame.X += trim;
                    frame.Width -= trim * 2;
                    origin = frame.Size() * 0.5f;
                    frame.Height /= 2;
                }
            }
            spriteBatch.Draw(tex, drawPos, frame, drawColor.Darken(darkening), NPC.rotation, origin, NPC.scale, NPC.SpriteEffectDirection(true), 0);
            return false;
        }
    }
}

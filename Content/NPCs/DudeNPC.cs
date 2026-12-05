using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using System.Collections.Generic;
using DawnTheMightyStoryofaDudesStyle;
using DawnThemightyStoryofaDudesStyle.Common.Systems;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace DawnThemightyStoryofaDudesStyle.Content.NPCs
{
    public class DudeNPC : ModNPC
    {
        public int estado = 0;
        public int passoDialogo = 0;
        public override string Texture => "DawnTheMightyStoryofaDudesStyle/Assets/Textures/DudeNPC";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.SpawnsWithCustomName[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = 7;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 99999;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        public override bool PreAI()
        {
            if (estado == 0)
            {
                NPC.aiStyle = -1;
                NPC.rotation += 0.2f;

                if (NPC.velocity.Y == 0f && NPC.oldVelocity.Y > 0f)
                {
                    estado = 1;
                    NPC.rotation = MathHelper.PiOver2;
                    NPC.velocity = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.Item14, NPC.position);

                    for (int i = 0; i < 20; i++)
                    {
                        Dust.NewDust(NPC.Bottom, NPC.width, 4, DustID.Enchanted_Gold);
                    }
                }
                return false;
            }

            if (estado == 1)
            {
                NPC.aiStyle = -1;
                NPC.velocity.X = 0f;
                NPC.rotation = MathHelper.PiOver2;
                return false;
            }

            NPC.aiStyle = 7;
            NPC.rotation = 0f;
            return true;
        }

        public override bool CanChat()
        {
            return estado == 1 || estado == 2;
        }

        public override string GetChat()
        {
            if (estado == 1)
            {
                estado = 2;
                NPC.rotation = 0f;
                passoDialogo = 1;
            }

            if (passoDialogo == 1)
            {
                return "Nossa... O Ourdude me deu uma pancada mesmo";
            }
            if (passoDialogo == 2)
            {
                return "Me chama de My dude mesmo";
            }
            if (passoDialogo == 3)
            {
                return "Eu sou um tipo de Deus intergaláctico que tem poderes desde criança e agora meu irmão gêmeo esta tentando me matar denovo";
            }
            if (passoDialogo == 4)
            {
                return "Oiinn";
            }

            return "My Dude, Im feeling so good, on this Outfit";
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            if (passoDialogo == 1)
            {
                button = "Mano, quem é você?";
            }
            else if (passoDialogo == 2)
            {
                button = "Tabom... ? E como você Sobreviveu a queda? de onde você veio?";
            }
            else if (passoDialogo == 3)
            {
                button = "Que???";
            }
            else if (passoDialogo == 4)
            {
                button = "...";
            }
            else
            {
                button = "My dude?";
            }
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shop)
        {
            if (firstButton)
            {
                if (passoDialogo == 1)
                {
                    passoDialogo = 2;
                    Main.npcChatText = GetChat();
                }
                else if (passoDialogo == 2)
                {
                    passoDialogo = 3;
                    Main.npcChatText = GetChat();
                }
                else if (passoDialogo == 3)
                {
                    passoDialogo = 0;
                    Main.npcChatText = GetChat();
                }
                else
                {
                    passoDialogo = 1;
                    Main.npcChatText = GetChat();
                }
            }
        }
        
        public override List<string> SetNPCNameList()
        {
            return new List<string>()
            {
                "My Dude"
            };
        }

        public override void ModifyTypeName(ref string typeName)
        {
            typeName = "The Migthy Dude";
        }
        
        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (DudeSpawnSystem.dudeJaCaiuNoMundo)
            {
                estado = 2;
            }
        }

        public override void SaveData(TagCompound tag)
        {
            tag["estado"] = estado;
        }

        public override void LoadData(TagCompound tag)
        {
            estado = tag.GetInt("estado");
        }
    }
}
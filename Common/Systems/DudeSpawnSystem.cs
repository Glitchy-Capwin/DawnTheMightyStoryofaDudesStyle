using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace DawnThemightyStoryofaDudesStyle.Common.Systems
{
    public class DudeSpawnSystem : ModSystem
    {

        public static bool dudeJaCaiuNoMundo = false;

        public static bool contandoParaCair = false;

        public static int timerSpawn = 0;
        
        public override void ClearWorld()
        {
            dudeJaCaiuNoMundo = false;
            contandoParaCair = false;
            timerSpawn = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["dudeJaCaiuNoMundo"] = dudeJaCaiuNoMundo;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            dudeJaCaiuNoMundo = tag.GetBool("dudeJaCaiuNoMundo");
        }

        public override void PostUpdateWorld()
        {
            if (dudeJaCaiuNoMundo)
                return;

            if (!contandoParaCair)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    if (Main.player[i].active)
                    {
                        contandoParaCair = true;
                        timerSpawn = 0;
                        break;
                    }
                }
            }

            if (contandoParaCair)
            {
                timerSpawn++;

                if (timerSpawn >= 120)
                {
                    dudeJaCaiuNoMundo = true;
                    contandoParaCair = false;

                    Player alvo = Main.player[0];
                    for (int i = 0; i < Main.maxPlayers; i++)
                    {
                        if (Main.player[i].active)
                        {
                            alvo = Main.player[i];
                            break;
                        }
                    }

                    int posX = (int)alvo.Center.X + Main.rand.Next(-200, 201);
                    int posY = (int)alvo.Center.Y - 1000;
                    if (posY < 400)
                        posY = 400;

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        NPC.NewNPC(NPC.GetSource_NaturalSpawn(), posX, posY, ModContent.NPCType<Content.NPCs.DudeNPC>());
                    }
                }
            }
        }
    }
}
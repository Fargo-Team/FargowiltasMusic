using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class StoriaMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/Storia"), ModContent.ItemType<StoriaMusicBox>(), ModContent.TileType<StoriaMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void ModifyTooltips(List<TooltipLine> list)
    {
        foreach (TooltipLine line2 in list)
        {
            if (line2.Mod == "Terraria" && line2.Name == "ItemName")
            {
                line2.OverrideColor = new Color(Main.DiscoR, 51, 255 - (int)(Main.DiscoR * 0.4));
            }
        }
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<StoriaMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class StoriaMusicBoxTile : MusicBoxSystem.MusicBoxTile;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class SquirrelWorkshopMusicBox : MusicBoxSystem.MusicBoxItem 
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/SquirrelWorkshop"), ModContent.ItemType<SquirrelWorkshopMusicBox>(), ModContent.TileType<SquirrelWorkshopMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<SquirrelWorkshopMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class SquirrelWorkshopMusicBoxTile : MusicBoxSystem.MusicBoxTile;

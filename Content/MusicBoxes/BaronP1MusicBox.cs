using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class BaronP1MusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/Baron"), ModContent.ItemType<BaronP1MusicBox>(), ModContent.TileType<BaronP1MusicBoxTile>());
        base.SetStaticDefaults();
    }
    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<BaronP1MusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class BaronP1MusicBoxTile : MusicBoxSystem.MusicBoxTile;

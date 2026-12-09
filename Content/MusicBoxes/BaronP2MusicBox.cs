using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class BaronP2MusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/Baron2"), ModContent.ItemType<BaronP2MusicBox>(), ModContent.TileType<BaronP2MusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<BaronP2MusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class BaronP2MusicBoxTile : MusicBoxSystem.MusicBoxTile;

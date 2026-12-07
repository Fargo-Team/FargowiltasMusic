using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class LifelightMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/Lifelight"), ModContent.ItemType<LifelightMusicBox>(), ModContent.TileType<LifelightMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<LifelightMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class LifelightMusicBoxTile : MusicBoxSystem.MusicBoxTile;

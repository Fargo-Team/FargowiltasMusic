using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class CoffinMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/CursedCoffin"), ModContent.ItemType<CoffinMusicBox>(), ModContent.TileType<CoffinMusicBoxTile>());

        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<CoffinMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class CoffinMusicBoxTile : MusicBoxSystem.MusicBoxTile;

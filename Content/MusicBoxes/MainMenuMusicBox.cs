using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class MainMenuMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/Nein"), ModContent.ItemType<MainMenuMusicBox>(), ModContent.TileType<MainMenuMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<MainMenuMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class MainMenuMusicBoxTile : MusicBoxSystem.MusicBoxTile;

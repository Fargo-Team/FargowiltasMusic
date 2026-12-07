using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class EridanusMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/PlatinumStar"), ModContent.ItemType<EridanusMusicBox>(), ModContent.TileType<EridanusMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<EridanusMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class EridanusMusicBoxTile : MusicBoxSystem.MusicBoxTile;

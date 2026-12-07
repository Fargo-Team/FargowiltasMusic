using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class TrojanMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/TrojanSquirrel"), ModContent.ItemType<TrojanMusicBox>(), ModContent.TileType<TrojanMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<TrojanMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class TrojanMusicBoxTile : MusicBoxSystem.MusicBoxTile;

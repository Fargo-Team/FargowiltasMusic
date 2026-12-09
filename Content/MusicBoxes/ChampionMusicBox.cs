using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class ChampionMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/Champions"), ModContent.ItemType<ChampionMusicBox>(), ModContent.TileType<ChampionMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<ChampionMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class ChampionMusicBoxTile : MusicBoxSystem.MusicBoxTile;

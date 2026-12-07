using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasMusic.Content.MusicBoxes;

public class DeviMusicBox : MusicBoxSystem.MusicBoxItem
{
    public override void SetStaticDefaults()
    {
        MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, (Mod.Version >= Version.Parse("0.1.4")) ? "Assets/Music/Strawberry_Sparkly_Sunrise" : "Assets/Music/LexusCyanixs"), ModContent.ItemType<DeviMusicBox>(), ModContent.TileType<DeviMusicBoxTile>());
        base.SetStaticDefaults();
    }

    public override void SetDefaults()
    {
        Item.DefaultToMusicBox(ModContent.TileType<DeviMusicBoxTile>(), 0);
        base.SetDefaults();
    }
}

public class DeviMusicBoxTile : MusicBoxSystem.MusicBoxTile;

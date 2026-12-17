using System.Collections.Generic;
using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using ModArsonist.ModArsonistCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Cards.Basic;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Character;

public class ModArsonist : PlaceholderCharacterModel
{
    public const string CharacterId = "ModArsonist";

    public static readonly Color Color = new("ff7127");
    public override Color MapDrawingColor => new Color("dd3607");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 72;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeArsonist>(),
        ModelDb.Card<StrikeArsonist>(),
        ModelDb.Card<StrikeArsonist>(),
        ModelDb.Card<StrikeArsonist>(),
        ModelDb.Card<DefendArsonist>(),
        ModelDb.Card<DefendArsonist>(),
        ModelDb.Card<DefendArsonist>(),
        ModelDb.Card<DefendArsonist>(),
        ModelDb.Card<PourOil>(),
        ModelDb.Card<Light>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<AlluringFlame>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<ModArsonistCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<ModArsonistRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<ModArsonistPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "arsonist_char_icon.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_name_select_arsonist.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "arsonist_map_icon.png".CharacterUiPath();
    public override string CustomEnergyCounterPath => "res://ModArsonist/scenes/arsonist_energy_counter.tscn";
    public override Color EnergyLabelOutlineColor => new Color("#4b2818");

    public override string CustomCharacterSelectBg => "res://ModArsonist/scenes/arsonist_char_select_bg.tscn";
    
    public override NCreatureVisuals? CreateCustomVisuals()
    {
        return NodeFactory<NCreatureVisuals>.CreateFromScene("res://ModArsonist/scenes/arsonist.tscn");
    }
    // public override string CustomVisualPath => "res://ModArsonist/sceners/arsonist.tscn";
    
    // public override NCreatureVisuals? CreateCustomVisuals()
    // {
    //     NCreatureVisuals visuals = NodeFactory<NCreatureVisuals>.CreateFromResource(
    //         "res://ModArsonist/images/character/the_arsonist_temp.png"
    //     );

        // Sprite2D? sprite = visuals.GetNodeOrNull<Sprite2D>("%Visuals");

        // if (sprite != null)
        // {
        //     sprite.Centered = true;
        //
        //     // Only change the visible character.
        //     sprite.Scale = new Vector2(0.24f, 0.24f);
        //     sprite.Position = new Vector2(0f, 0f);
        //
        //     sprite.ZIndex = 0;
        // }

        // Control? bounds = visuals.GetNodeOrNull<Control>("Bounds");
        //
        // if (bounds != null)
        // {
        //     bounds.Position = new Vector2(-140f, -300f);
        //     bounds.Size = new Vector2(280f, 300f);
        // }
        //
        // Marker2D? centerPos = visuals.GetNodeOrNull<Marker2D>("%CenterPos");
        //
        // if (centerPos != null)
        //     centerPos.Position = new Vector2(0f, -160f);
        //
        // Marker2D? intentPos = visuals.GetNodeOrNull<Marker2D>("IntentPos");
        //
        // if (intentPos != null)
        //     intentPos.Position = new Vector2(0f, -330f);
        //
        // Marker2D? orbPos = visuals.GetNodeOrNull<Marker2D>("%OrbPos");
        //
        // if (orbPos != null)
        //     orbPos.Position = new Vector2(0f, -260f);
        //
        // Marker2D? talkPos = visuals.GetNodeOrNull<Marker2D>("%TalkPos");
        //
        // if (talkPos != null)
        //     talkPos.Position = new Vector2(0f, -270f);

    //     return visuals;
    // }
}
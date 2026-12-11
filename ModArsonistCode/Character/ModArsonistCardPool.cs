using BaseLib.Abstracts;
using ModArsonist.ModArsonistCode.Extensions;
using Godot;

namespace ModArsonist.ModArsonistCode.Character;

public class ModArsonistCardPool : CustomCardPoolModel
{
    public override string Title => ModArsonist.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => "charui/arsonist_energy_big2.png".ImagePath();
    public override string TextEnergyIconPath => "charui/arsonist_energy.png".ImagePath();


    /* These HSV values will determine the color of your card back.
    They are applied as a shader onto an already colored image,
    so it may take some experimentation to find a color you like.
    Generally they should be values between 0 and 1. */
    public override float H => 0.054f; //Hue; changes the color.
    public override float S => 0.98f; //Saturation
    public override float V => 1f; //Brightness

    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load ModArsonist/images/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
    }*/

    //Color of small card icons
    public override Color DeckEntryCardColor => new("ff6117");

    public override bool IsColorless => false;
}
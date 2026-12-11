using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;

namespace ModArsonist.ModArsonistCode;

public class ArsonistKeywords()
{
    [CustomEnum] [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Ferment;

    [CustomEnum] public static CardTag Bomb;
    
    public static LocString FermentSelectionPrompt => new LocString("card_selection", "TO_FERMENT");
}
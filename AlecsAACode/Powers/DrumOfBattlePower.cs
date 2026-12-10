using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace AlecsAA.AlecsAACode.Powers;

public class DrumOfBattlePower() : AlecsAAPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            for (int i = 0; i < Amount; i++)
            {
                CardPile pile = PileType.Hand.GetPile(Owner.Player);
                CardModel cardModel = Owner.Player.RunState.Rng.CombatCardSelection.NextItem(pile.Cards);
            
                if (cardModel != null)
                {
                    await CardCmd.Exhaust(choiceContext, cardModel);
                }
            }
        }
    }
}
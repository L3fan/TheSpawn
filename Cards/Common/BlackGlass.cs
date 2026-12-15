using System.Diagnostics.Metrics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheSpawn.Code.Character;
using TheSpawn.CustomNodes;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class BlackGlass() : CounterCard(1, CardType.Attack, CardRarity.Common, CounterPile.CounterTarget)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move), new DamageVar(8, ValueProp.Move)];
    public override int CanonicalRageCost => -1;

    protected override async Task OnHandPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
    }

    protected override async Task OnCounterPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(1);
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}
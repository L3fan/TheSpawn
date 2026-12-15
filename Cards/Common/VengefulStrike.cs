using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TheSpawn.Actions;
using TheSpawn.Code.Character;
using TheSpawn.CustomNodes;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class VengefulStrike() : CounterCard(1, CardType.Attack, CardRarity.Common, CounterPile.CounterTarget)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new RageVar(5), new DamageVar(8, ValueProp.Move)];
    public override int CanonicalRageCost => -1;

    protected override async Task OnHandPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await SpawnActions.GainRage(choiceContext, this);
    }

    protected override async Task OnCounterPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int hitCount = 1;
        if(TriggeringDamageResult != null)
            if (TriggeringDamageResult.WasBlockBroken)
                hitCount = 2;
        await CommonActions.CardAttack(this, play, hitCount).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Rage"].UpgradeValueBy(2);
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
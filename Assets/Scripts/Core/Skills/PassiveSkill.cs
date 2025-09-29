// Autobattler2D/Core/Skills/PassiveSkillSO.cs
using System;
using UnityEngine;

namespace Autobattler2D.Core
{
    [CreateAssetMenu(fileName = "PassiveSkill_", menuName = "Autobattler/Skills/Passive Skill", order = 22)]
    public class PassiveSkill : Skill
    {
        // Por padrão usamos os hooks da base:
        // OnBattleStart / OnCasterDeath
        // Se precisar de outros (OnTurnStart, OnDamageTaken...), você pode
        // adicionar depois um "event bus" e novos métodos virtuais aqui.
    }
}

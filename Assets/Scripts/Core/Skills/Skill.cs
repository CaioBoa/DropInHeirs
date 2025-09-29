// Autobattler2D/Core/Skills/Skill.cs
using UnityEngine;

namespace Autobattler2D.Core
{
    public abstract class Skill : ScriptableObject
    {
        [Header("Apresentação")]
        public string DisplayName;
        [TextArea] public string Description;
        public Sprite Icon;

        [Header("Regras Comuns")]
        public int CooldownTurns = 0;

        // hooks genéricos para passivas/ativáveis
        public virtual void OnBattleStart(UnitState caster, UnitState[] allies, UnitState[] enemies) { }
        public virtual void OnCasterDeath(UnitState caster, UnitState[] allies, UnitState[] enemies) { }
    }
}

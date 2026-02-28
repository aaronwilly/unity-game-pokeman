using System;
using System.Collections.Generic;
using UnityEngine;

namespace LostMagic.Combat
{
    public class CombatEngine
    {
        public List<CombatUnit> allUnits = new List<CombatUnit>();
        public List<CombatUnit> allies = new List<CombatUnit>();
        public List<CombatUnit> enemies = new List<CombatUnit>();
        public int currentTurnIndex;
        public CombatUnit CurrentUnit => currentTurnIndex >= 0 && currentTurnIndex < allUnits.Count ? allUnits[currentTurnIndex] : null;
        public bool IsPlayerTurn => CurrentUnit != null && !CurrentUnit.isEnemy;
        public event Action OnTurnChanged;
        public event Action<CombatUnit, CombatUnit, AbilityData, int> OnAbilityUsed;
        public event Action<CombatUnit> OnUnitDefeated;

        public void Initialize(List<CombatUnit> allyList, List<CombatUnit> enemyList)
        {
            allies.Clear();
            enemies.Clear();
            allUnits.Clear();
            allies.AddRange(allyList);
            enemies.AddRange(enemyList);
            foreach (var u in allies) allUnits.Add(u);
            foreach (var u in enemies) allUnits.Add(u);
            currentTurnIndex = 0;
            OnTurnChanged?.Invoke();
        }

        public void AdvanceTurn()
        {
            CurrentUnit?.TickCooldowns();
            currentTurnIndex = (currentTurnIndex + 1) % allUnits.Count;
            int start = currentTurnIndex;
            while (CurrentUnit != null && !CurrentUnit.IsAlive)
            {
                currentTurnIndex = (currentTurnIndex + 1) % allUnits.Count;
                if (currentTurnIndex == start) break;
            }
            OnTurnChanged?.Invoke();
        }

        public bool UseAbility(CombatUnit caster, AbilityData ability, CombatUnit target)
        {
            if (caster != CurrentUnit || !caster.IsAlive || ability == null || !ability.CanUse(caster.sp))
                return false;
            if (target != null && !target.IsAlive) return false;

            ability.Consume(caster);
            int effect = ability.power;

            switch (ability.category)
            {
                case AbilityCategory.Basic:
                    if (target != null) target.TakeDamage(effect);
                    break;
                case AbilityCategory.Defensive:
                    caster.Heal(effect);
                    break;
                case AbilityCategory.Signature:
                    if (target != null) target.TakeDamage(effect);
                    break;
            }

            OnAbilityUsed?.Invoke(caster, target, ability, effect);
            if (target != null && !target.IsAlive)
                OnUnitDefeated?.Invoke(target);

            AdvanceTurn();
            return true;
        }

        public CombatUnit GetNextAliveEnemy()
        {
            foreach (var e in enemies)
                if (e.IsAlive) return e;
            return null;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace LostMagic.Combat
{
    public class CombatUnit
    {
        public string id;
        public string displayName;
        public int level;
        public int maxHp;
        public int hp;
        public int maxSp;
        public int sp;
        public bool isEnemy;
        public bool isCapturable;
        public List<AbilityData> abilities = new List<AbilityData>();
        public Sprite portrait; // optional placeholder

        public bool IsAlive => hp > 0;
        public float HpPercent => maxHp > 0 ? (float)hp / maxHp : 0f;
        public float SpPercent => maxSp > 0 ? (float)sp / maxSp : 0f;

        public void TakeDamage(int amount)
        {
            hp = Mathf.Max(0, hp - amount);
        }

        public void Heal(int amount)
        {
            hp = Mathf.Min(maxHp, hp + amount);
        }

        public void SpendSp(int amount)
        {
            sp = Mathf.Max(0, sp - amount);
        }

        public void TickCooldowns()
        {
            foreach (var a in abilities)
                a.TickCooldown();
        }

        public AbilityData GetAbility(AbilityCategory category)
        {
            foreach (var a in abilities)
                if (a.category == category && a.CanUse(sp)) return a;
            return null;
        }
    }
}

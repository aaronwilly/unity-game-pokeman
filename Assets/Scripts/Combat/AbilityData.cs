using UnityEngine;

namespace LostMagic.Combat
{
    public enum AbilityCategory { Basic, Defensive, Signature }

    [System.Serializable]
    public class AbilityData
    {
        public string id;
        public string displayName;
        public AbilityCategory category;
        public int power;           // damage or heal amount
        public int spCost;
        public int cooldownMax;     // 0 = no cooldown
        [HideInInspector] public int cooldownLeft;

        public bool CanUse(int currentSp)
        {
            if (cooldownLeft > 0) return false;
            return currentSp >= spCost;
        }

        public void Consume(CombatUnit owner)
        {
            owner.SpendSp(spCost);
            if (cooldownMax > 0) cooldownLeft = cooldownMax;
        }

        public void TickCooldown()
        {
            if (cooldownLeft > 0) cooldownLeft--;
        }
    }
}

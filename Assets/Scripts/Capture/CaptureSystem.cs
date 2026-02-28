using System;
using System.Collections.Generic;
using UnityEngine;
using LostMagic.Combat;

namespace LostMagic.Capture
{
    public class CaptureSystem
    {
        public const float CaptureHpThreshold = 0.35f; // can attempt when enemy HP <= 35%
        public CombatUnit CaptureTarget { get; set; }
        public int RuneSampleCount = 20;
        public float RuneTolerance = 0.4f;

        public event Action<bool, string> OnCaptureAttemptFinished;

        public bool CanAttemptCapture(CombatUnit enemy)
        {
            if (enemy == null || !enemy.isCapturable || !enemy.IsAlive) return false;
            return enemy.HpPercent <= CaptureHpThreshold;
        }

        public float GetBaseSuccessChance(CombatUnit enemy)
        {
            if (enemy == null) return 0f;
            float hpFactor = 1f - enemy.HpPercent;
            float levelFactor = 1f / (1f + enemy.level * 0.1f);
            return Mathf.Clamp01(0.3f + hpFactor * 0.4f + levelFactor * 0.3f);
        }

        public void AttemptCapture(CombatUnit enemy, bool runeDrawnSuccessfully)
        {
            float chance = GetBaseSuccessChance(enemy);
            if (!runeDrawnSuccessfully) chance *= 0.5f;
            bool success = UnityEngine.Random.value <= chance;
            OnCaptureAttemptFinished?.Invoke(success, success ? "Captured!" : "Failed!");
        }
    }
}

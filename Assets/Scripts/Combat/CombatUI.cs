using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LostMagic.Combat;
using LostMagic.Capture;

namespace LostMagic.UI
{
    public class CombatUI : MonoBehaviour
    {
        [Header("References")]
        public CombatEngine engine;
        public CaptureSystem captureSystem;
        public RectTransform turnOrderContainer;
        public RectTransform allyPanel;
        public RectTransform enemyPanel;
        public GameObject unitBarPrefab;
        public Button basicButton;
        public Button defendButton;
        public Button specialButton;
        public Button captureButton;
        public GameObject capturePanel;
        public RuneDrawDetector runeDrawDetector;
        public TextMeshProUGUI captureResultText;
        public TextMeshProUGUI turnLabel;

        private List<UnitBar> unitBars = new List<UnitBar>();
        private CombatUnit selectedTarget;

        private void Start()
        {
            if (engine == null) return;
            engine.OnTurnChanged += Refresh;
            engine.OnAbilityUsed += (c, t, a, d) => Refresh();
            if (captureSystem != null)
                captureSystem.OnCaptureAttemptFinished += OnCaptureResult;
            if (basicButton) basicButton.onClick.AddListener(() => TryUse(AbilityCategory.Basic));
            if (defendButton) defendButton.onClick.AddListener(() => TryUse(AbilityCategory.Defensive));
            if (specialButton) specialButton.onClick.AddListener(() => TryUse(AbilityCategory.Signature));
            if (captureButton) captureButton.onClick.AddListener(ShowCapturePanel);
            if (runeDrawDetector != null)
                runeDrawDetector.OnRuneComplete += OnRuneDrawn;
            if (capturePanel) capturePanel.SetActive(false);
            Refresh();
        }

        private void OnDestroy()
        {
            if (engine != null) engine.OnTurnChanged -= Refresh;
            if (captureSystem != null) captureSystem.OnCaptureAttemptFinished -= OnCaptureResult;
        }

        public void Refresh()
        {
            RefreshTurnOrder();
            RefreshUnitBars();
            RefreshButtons();
            if (turnLabel) turnLabel.text = engine.CurrentUnit != null ? $"Turn: {engine.CurrentUnit.displayName}" : "";
        }

        private void RefreshTurnOrder()
        {
            if (turnOrderContainer == null) return;
            foreach (Transform c in turnOrderContainer)
                Destroy(c.gameObject);
            foreach (var u in engine.allUnits)
            {
                if (!u.IsAlive) continue;
                var go = new GameObject("TurnIcon");
                go.transform.SetParent(turnOrderContainer, false);
                var t = go.AddComponent<TextMeshProUGUI>();
                t.text = u.displayName.Substring(0, 1);
                t.fontSize = 14;
                t.alignment = TextAlignmentOptions.Center;
                if (u == engine.CurrentUnit)
                    t.color = Color.yellow;
            }
        }

        private void RefreshUnitBars()
        {
            unitBars.Clear();
            if (allyPanel != null)
            {
                foreach (Transform c in allyPanel)
                    Destroy(c.gameObject);
                foreach (var u in engine.allies)
                    if (u.IsAlive) CreateUnitBar(allyPanel, u);
            }
            if (enemyPanel != null)
            {
                foreach (Transform c in enemyPanel)
                    Destroy(c.gameObject);
                foreach (var u in engine.enemies)
                    if (u.IsAlive) CreateUnitBar(enemyPanel, u);
            }
        }

        private void CreateUnitBar(RectTransform parent, CombatUnit unit)
        {
            GameObject go = unitBarPrefab != null ? Instantiate(unitBarPrefab, parent) : CreateDefaultBar(parent);
            var bar = go.GetComponent<UnitBar>();
            if (bar == null) bar = go.AddComponent<UnitBar>();
            bar.Bind(unit, engine.CurrentUnit == unit);
            unitBars.Add(bar);
        }

        private GameObject CreateDefaultBar(RectTransform parent)
        {
            var go = new GameObject("UnitBar");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 44);
            var bar = go.AddComponent<UnitBar>();
            bar.CreateDefaultUI();
            return go;
        }

        private void RefreshButtons()
        {
            bool myTurn = engine.IsPlayerTurn;
            var u = engine.CurrentUnit;
            if (basicButton) basicButton.interactable = myTurn && u?.GetAbility(AbilityCategory.Basic) != null;
            if (defendButton) defendButton.interactable = myTurn && u?.GetAbility(AbilityCategory.Defensive) != null;
            if (specialButton) specialButton.interactable = myTurn && u?.GetAbility(AbilityCategory.Signature) != null;
            var enemy = engine.GetNextAliveEnemy();
            if (captureButton)
                captureButton.interactable = myTurn && captureSystem != null && captureSystem.CanAttemptCapture(enemy);
        }

        private void TryUse(AbilityCategory cat)
        {
            var u = engine.CurrentUnit;
            var ability = u?.GetAbility(cat);
            if (ability == null) return;
            CombatUnit target = null;
            if (ability.category != AbilityCategory.Defensive)
                target = engine.GetNextAliveEnemy();
            engine.UseAbility(u, ability, target);
        }

        private void ShowCapturePanel()
        {
            if (capturePanel == null) return;
            var enemy = engine.GetNextAliveEnemy();
            if (captureSystem != null && enemy != null) captureSystem.CaptureTarget = enemy;
            capturePanel.SetActive(true);
            if (captureResultText) captureResultText.text = "Draw a rune...";
            runeDrawDetector?.ResetDraw();
        }

        private void OnRuneDrawn(bool success)
        {
            var enemy = engine.GetNextAliveEnemy();
            if (enemy != null && captureSystem != null)
            {
                captureSystem.AttemptCapture(enemy, success);
            }
            else
            {
                if (captureResultText) captureResultText.text = "No target.";
                HideCapturePanelAfterDelay();
            }
        }

        private void OnCaptureResult(bool success, string message)
        {
            if (captureResultText) captureResultText.text = message;
            if (success && captureSystem?.CaptureTarget != null)
            {
                engine.enemies.Remove(captureSystem.CaptureTarget);
                captureSystem.CaptureTarget = null;
            }
            HideCapturePanelAfterDelay();
        }

        private void HideCapturePanelAfterDelay()
        {
            Invoke(nameof(HideCapturePanel), 1.5f);
        }

        private void HideCapturePanel()
        {
            if (capturePanel) capturePanel.SetActive(false);
            Refresh();
        }
    }
}

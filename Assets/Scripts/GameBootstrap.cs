using System.Collections.Generic;
using UnityEngine;
using LostMagic.Combat;
using LostMagic.Capture;
using LostMagic.UI;

namespace LostMagic
{
    /// <summary>
    /// Sets up one mock encounter: 2 allies, 1 wild enemy. Wires combat engine, capture system, and UI.
    /// Either add to a GameObject in the scene, or it auto-runs via RuntimeInitializeOnLoadMethod.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStart()
        {
            if (Object.FindObjectOfType<GameBootstrap>() != null) return;
            var go = new GameObject("GameBootstrap");
            go.AddComponent<GameBootstrap>();
        }
        [Header("Optional: assign in editor for quick setup")]
        public CombatUI combatUI;

        private CombatEngine engine;
        private CaptureSystem captureSystem;
        private List<CombatUnit> allies;
        private List<CombatUnit> enemies;

        private void Awake()
        {
            engine = new CombatEngine();
            captureSystem = new CaptureSystem();
            allies = CreateAllies();
            enemies = CreateEnemies();
            engine.Initialize(allies, enemies);
        }

        private void Start()
        {
            if (combatUI != null)
            {
                combatUI.engine = engine;
                combatUI.captureSystem = captureSystem;
                combatUI.Refresh();
            }
            else
            {
                TryFindOrCreateUI();
            }
        }

        private void TryFindOrCreateUI()
        {
            var ui = Object.FindObjectOfType<CombatUI>();
            if (ui != null)
            {
                ui.engine = engine;
                ui.captureSystem = captureSystem;
                return;
            }
            BuildMinimalUI();
        }

        private void BuildMinimalUI()
        {
            var canvasGo = new GameObject("CombatCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>().uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>().referenceResolution = new Vector2(400, 640);
            canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            var root = new GameObject("Root").AddComponent<RectTransform>();
            root.SetParent(canvas.transform, false);
            root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero; root.offsetMax = Vector2.zero;

            float top = 0.6f, bottom = 0.15f;
            var turnOrder = new GameObject("TurnOrder").AddComponent<RectTransform>();
            turnOrder.SetParent(root, false);
            turnOrder.anchorMin = new Vector2(0, 0.85f); turnOrder.anchorMax = new Vector2(1, 1f);
            turnOrder.offsetMin = new Vector2(10, 0); turnOrder.offsetMax = new Vector2(-10, -4);
            var hor = turnOrder.gameObject.AddComponent<HorizontalLayoutGroup>();
            hor.spacing = 8; hor.childAlignment = TextAnchor.MiddleCenter;

            var enemyPanel = new GameObject("EnemyPanel").AddComponent<RectTransform>();
            enemyPanel.SetParent(root, false);
            enemyPanel.anchorMin = new Vector2(0, top); enemyPanel.anchorMax = new Vector2(1, 0.85f);
            enemyPanel.offsetMin = new Vector2(10, 4); enemyPanel.offsetMax = new Vector2(-10, -4);
            var enemyLayout = enemyPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            enemyLayout.spacing = 4;

            var allyPanel = new GameObject("AllyPanel").AddComponent<RectTransform>();
            allyPanel.SetParent(root, false);
            allyPanel.anchorMin = new Vector2(0, bottom); allyPanel.anchorMax = new Vector2(1, top - 0.02f);
            allyPanel.offsetMin = new Vector2(10, 4); allyPanel.offsetMax = new Vector2(-10, -4);
            var allyLayout = allyPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            allyLayout.spacing = 4;

            var buttonRow = new GameObject("Buttons").AddComponent<RectTransform>();
            buttonRow.SetParent(root, false);
            buttonRow.anchorMin = new Vector2(0, 0); buttonRow.anchorMax = new Vector2(1, bottom - 0.02f);
            buttonRow.offsetMin = new Vector2(10, 10); buttonRow.offsetMax = new Vector2(-10, -4);
            var btnLayout = buttonRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            btnLayout.spacing = 8; btnLayout.childAlignment = TextAnchor.MiddleCenter;
            btnLayout.childControlWidth = true; btnLayout.childControlHeight = true;
            btnLayout.childForceExpandWidth = true;

            var basicBtn = CreateButton(buttonRow.transform, "Basic");
            var defendBtn = CreateButton(buttonRow.transform, "Defend");
            var specialBtn = CreateButton(buttonRow.transform, "Special");
            var captureBtn = CreateButton(buttonRow.transform, "Capture");

            var capturePanel = new GameObject("CapturePanel").AddComponent<RectTransform>();
            capturePanel.SetParent(root, false);
            capturePanel.anchorMin = Vector2.zero; capturePanel.anchorMax = Vector2.one;
            capturePanel.offsetMin = Vector2.zero; capturePanel.offsetMax = Vector2.zero;
            var capBg = capturePanel.gameObject.AddComponent<UnityEngine.UI.Image>();
            capBg.color = new Color(0, 0, 0, 0.8f);
            var runeArea = new GameObject("RuneArea").AddComponent<RectTransform>();
            runeArea.SetParent(capturePanel, false);
            runeArea.anchorMin = new Vector2(0.25f, 0.25f); runeArea.anchorMax = new Vector2(0.75f, 0.75f);
            runeArea.offsetMin = Vector2.zero; runeArea.offsetMax = Vector2.zero;
            var runeBg = runeArea.gameObject.AddComponent<UnityEngine.UI.Image>();
            runeBg.color = new Color(0.15f, 0.1f, 0.2f);
            var runeDetector = runeArea.gameObject.AddComponent<RuneDrawDetector>();
            var resultText = new GameObject("Result").AddComponent<TMPro.TextMeshProUGUI>();
            resultText.rectTransform.SetParent(capturePanel, false);
            resultText.rectTransform.anchorMin = new Vector2(0, 0.1f); resultText.rectTransform.anchorMax = new Vector2(1, 0.22f);
            resultText.rectTransform.offsetMin = Vector2.zero; resultText.rectTransform.offsetMax = Vector2.zero;
            resultText.alignment = TMPro.TextAlignmentOptions.Center;
            resultText.fontSize = 24;
            capturePanel.gameObject.SetActive(false);

            var turnLabel = new GameObject("TurnLabel").AddComponent<TMPro.TextMeshProUGUI>();
            turnLabel.rectTransform.SetParent(root, false);
            turnLabel.rectTransform.anchorMin = new Vector2(0, 0.78f); turnLabel.rectTransform.anchorMax = new Vector2(1, 0.85f);
            turnLabel.rectTransform.offsetMin = Vector2.zero; turnLabel.rectTransform.offsetMax = Vector2.zero;
            turnLabel.alignment = TMPro.TextAlignmentOptions.Center;
            turnLabel.fontSize = 14;

            var ui = canvasGo.AddComponent<CombatUI>();
            ui.engine = engine;
            ui.captureSystem = captureSystem;
            ui.turnOrderContainer = turnOrder;
            ui.allyPanel = allyPanel;
            ui.enemyPanel = enemyPanel;
            ui.basicButton = basicBtn;
            ui.defendButton = defendBtn;
            ui.specialButton = specialBtn;
            ui.captureButton = captureBtn;
            ui.capturePanel = capturePanel.gameObject;
            ui.runeDrawDetector = runeDetector;
            ui.captureResultText = resultText;
            ui.turnLabel = turnLabel;
        }

        private static UnityEngine.UI.Button CreateButton(Transform parent, string label)
        {
            var go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(90, 44);
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0.25f, 0.25f, 0.35f);
            var btn = go.AddComponent<UnityEngine.UI.Button>();
            var text = new GameObject("Text").AddComponent<TMPro.TextMeshProUGUI>();
            text.rectTransform.SetParent(rect, false);
            text.rectTransform.anchorMin = Vector2.zero; text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = Vector2.zero; text.rectTransform.offsetMax = Vector2.zero;
            text.text = label;
            text.alignment = TMPro.TextAlignmentOptions.Center;
            text.fontSize = 14;
            return btn;
        }

        private static List<CombatUnit> CreateAllies()
        {
            var list = new List<CombatUnit>();
            list.Add(CreateUnit("Ember", 5, 45, 30, false, false));
            list.Add(CreateUnit("Leaf", 5, 42, 28, false, false));
            return list;
        }

        private static List<CombatUnit> CreateEnemies()
        {
            var list = new List<CombatUnit>();
            list.Add(CreateUnit("Wild Fang", 4, 38, 25, true, true));
            return list;
        }

        private static CombatUnit CreateUnit(string name, int level, int hp, int sp, bool isEnemy, bool capturable)
        {
            var u = new CombatUnit
            {
                id = name.Replace(" ", "_").ToLowerInvariant(),
                displayName = name,
                level = level,
                maxHp = hp,
                hp = hp,
                maxSp = sp,
                sp = sp,
                isEnemy = isEnemy,
                isCapturable = capturable
            };
            u.abilities.Add(new AbilityData { id = "basic", displayName = "Strike", category = AbilityCategory.Basic, power = 8, spCost = 0, cooldownMax = 0 });
            u.abilities.Add(new AbilityData { id = "defend", displayName = "Heal", category = AbilityCategory.Defensive, power = 12, spCost = 5, cooldownMax = 0 });
            u.abilities.Add(new AbilityData { id = "special", displayName = "Flare", category = AbilityCategory.Signature, power = 18, spCost = 10, cooldownMax = 2 });
            return u;
        }
    }
}

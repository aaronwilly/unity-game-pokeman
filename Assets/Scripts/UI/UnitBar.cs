using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LostMagic.Combat;

namespace LostMagic.UI
{
    public class UnitBar : MonoBehaviour
    {
        public Image hpFill;
        public Image spFill;
        public TextMeshProUGUI nameLabel;
        public Image highlight;

        private CombatUnit unit;

        public void CreateDefaultUI()
        {
            var rect = GetComponent<RectTransform>();
            if (rect.sizeDelta.x < 10) rect.sizeDelta = new Vector2(200, 44);

            var bg = new GameObject("Bg").AddComponent<Image>();
            bg.transform.SetParent(transform, false);
            bg.color = new Color(0.2f, 0.2f, 0.2f);
            var bgR = bg.rectTransform;
            bgR.anchorMin = Vector2.zero; bgR.anchorMax = Vector2.one;
            bgR.offsetMin = Vector2.zero; bgR.offsetMax = Vector2.zero;

            var hpBg = new GameObject("HpBg").AddComponent<Image>();
            hpBg.transform.SetParent(transform, false);
            hpBg.color = new Color(0.4f, 0, 0);
            var hpBgR = hpBg.rectTransform;
            hpBgR.anchorMin = new Vector2(0, 0.5f); hpBgR.anchorMax = new Vector2(1, 0.85f);
            hpBgR.offsetMin = new Vector2(4, 2); hpBgR.offsetMax = new Vector2(-4, -2);

            var hp = new GameObject("HpFill").AddComponent<Image>();
            hp.transform.SetParent(hpBg.transform, false);
            hp.color = Color.green;
            hp.type = Image.Type.Filled; hp.fillMethod = Image.FillMethod.Horizontal;
            hp.rectTransform.anchorMin = Vector2.zero; hp.rectTransform.anchorMax = Vector2.one;
            hp.rectTransform.offsetMin = Vector2.zero; hp.rectTransform.offsetMax = Vector2.zero;
            hpFill = hp;

            var spBg = new GameObject("SpBg").AddComponent<Image>();
            spBg.transform.SetParent(transform, false);
            spBg.color = new Color(0, 0, 0.4f);
            var spBgR = spBg.rectTransform;
            spBgR.anchorMin = new Vector2(0, 0.15f); spBgR.anchorMax = new Vector2(1, 0.45f);
            spBgR.offsetMin = new Vector2(4, 2); spBgR.offsetMax = new Vector2(-4, -2);

            var sp = new GameObject("SpFill").AddComponent<Image>();
            sp.transform.SetParent(spBg.transform, false);
            sp.color = Color.cyan;
            sp.type = Image.Type.Filled; sp.fillMethod = Image.FillMethod.Horizontal;
            sp.rectTransform.anchorMin = Vector2.zero; sp.rectTransform.anchorMax = Vector2.one;
            sp.rectTransform.offsetMin = Vector2.zero; sp.rectTransform.offsetMax = Vector2.zero;
            spFill = sp;

            var label = new GameObject("Name").AddComponent<TextMeshProUGUI>();
            label.transform.SetParent(transform, false);
            label.fontSize = 12;
            var labelR = label.rectTransform;
            labelR.anchorMin = new Vector2(0, 0.85f); labelR.anchorMax = new Vector2(1, 1f);
            labelR.offsetMin = new Vector2(4, 0); labelR.offsetMax = new Vector2(-4, -2);
            nameLabel = label;
        }

        public void Bind(CombatUnit u, bool isCurrent)
        {
            unit = u;
            if (nameLabel) nameLabel.text = u.displayName + " Lv." + u.level;
            if (hpFill) hpFill.fillAmount = u.HpPercent;
            if (spFill) spFill.fillAmount = u.SpPercent;
            if (highlight) highlight.enabled = isCurrent;
        }

        private void LateUpdate()
        {
            if (unit != null)
            {
                if (hpFill) hpFill.fillAmount = unit.HpPercent;
                if (spFill) spFill.fillAmount = unit.SpPercent;
            }
        }
    }
}

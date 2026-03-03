using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillButtonUI : MonoBehaviour
{
    public Skill skill;
    public Button button;
    public TextMeshProUGUI text;

    void Start()
    {
        button.onClick.AddListener(OnClick);
        SkillTreeManager.Instance.OnSkillChanged += Refresh;
        Refresh();
    }

    void OnClick()
    {
        SkillTreeManager.Instance.UnlockSkill(skill);
    }

    void Refresh()
    {
        bool canUnlock = SkillTreeManager.Instance.CanUnlock(skill);

        button.interactable = canUnlock;

        if (SkillTreeManager.Instance.unlockedSkills.Contains(skill))
        {
            text.text = skill.skillName + " (Unlocked)";
        }
        else
        {
            text.text = skill.skillName + " (" + skill.cost + " pkt)";
        }
    }

    void OnDestroy()
    {
        SkillTreeManager.Instance.OnSkillChanged -= Refresh;
    }
}
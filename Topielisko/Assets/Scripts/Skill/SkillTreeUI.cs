using UnityEngine;
using TMPro;

public class SkillTreeUI : MonoBehaviour
{
    public TextMeshProUGUI pointsText;

    void Start()
    {
        SkillTreeManager.Instance.OnSkillChanged += Refresh;
        Refresh();
    }

    void Refresh()
    {
        pointsText.text = "Skill Points: " + SkillTreeManager.Instance.skillPoints;
    }

    void OnDestroy()
    {
        SkillTreeManager.Instance.OnSkillChanged -= Refresh;
    }
}
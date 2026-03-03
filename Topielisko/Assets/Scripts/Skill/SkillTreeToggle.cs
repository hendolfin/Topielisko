using UnityEngine;

public class SkillTreeToggle : MonoBehaviour
{
    public GameObject skillTreePanel;

    public void ToggleSkillTree()
    {
        if (skillTreePanel == null) return;

        bool isActive = skillTreePanel.activeSelf;
        skillTreePanel.SetActive(!isActive);
    }
}
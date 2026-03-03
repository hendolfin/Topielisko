using System;
using System.Collections.Generic;
using UnityEngine;

public class SkillTreeManager : MonoBehaviour
{
    public static SkillTreeManager Instance;

    public int skillPoints = 3;

    public List<Skill> unlockedSkills = new List<Skill>();

    public event Action OnSkillChanged;

    private playerMovement player;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = FindFirstObjectByType<playerMovement>();
    }

    public bool CanUnlock(Skill skill)
    {
        if (unlockedSkills.Contains(skill))
            return false;

        if (skillPoints < skill.cost)
            return false;

        foreach (var req in skill.requiredSkills)
        {
            if (!unlockedSkills.Contains(req))
                return false;
        }

        return true;
    }

    public void UnlockSkill(Skill skill)
    {
        if (!CanUnlock(skill))
            return;

        skillPoints -= skill.cost;
        unlockedSkills.Add(skill);

        ApplySkill(skill);

        OnSkillChanged?.Invoke();
    }

    void ApplySkill(Skill skill)
    {
        player.speed += skill.speedBonus;
        //player.jumpForce += skill.damageBonus;
        player.dashForce += skill.dashBonus;
    }
}
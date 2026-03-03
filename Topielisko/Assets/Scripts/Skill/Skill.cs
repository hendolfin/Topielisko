using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill", menuName = "Skill Tree/Skill")]
public class Skill : ScriptableObject
{
    public string skillName;
    public int cost;
    public Skill[] requiredSkills;

    [Header("Stat Boost")]
    public float speedBonus;
    public float damageBonus;
    public float dashBonus;
}
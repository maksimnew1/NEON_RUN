using UnityEngine;

[CreateAssetMenu(menuName = "Neon Run/Level Data")]
public class LevelData : ScriptableObject
{
    public string district, briefing;
    public int targetSeconds, modules, checkpoints, seed;
    public Color accent;
    public static readonly string[] Names = { "Учебный двор", "Крыши квартала", "Промышленный каньон", "Башня связи" };
    public static readonly string[] Scenes = { "01_Yard", "02_Rooftops", "03_Canyon", "04_Tower" };
    public static LevelData Get(int index)
    {
        var saved = Resources.Load<LevelData>("Level" + (index + 1));
        if (saved != null) return saved;
        var d = CreateInstance<LevelData>();
        d.district = Names[index];
        d.targetSeconds = new[] {210,300,330,360}[index];
        d.modules = new[] {36,49,53,57}[index];
        d.checkpoints = new[] {2,3,4,4}[index];
        d.seed = 713 + index * 91;
        d.accent = new[] {new Color(.05f,.95f,.85f),new Color(.1f,.65f,1),new Color(1,.62f,.12f),new Color(.75f,.25f,1)}[index];
        d.briefing = new[] {
            "Освой бег, прыжок, скольжение и рывок. Следуй за светящимися стрелками.",
            "Прыгай между крышами. Беги вдоль отмеченных стен и используй тросы.",
            "Следи за лазерами, движущимися платформами и маятниками.",
            "Поднимись по техническим ярусам и включи резервный маяк."
        }[index];
        return d;
    }
}

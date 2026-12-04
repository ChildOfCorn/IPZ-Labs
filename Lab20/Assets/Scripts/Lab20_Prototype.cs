using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Лабораторна робота № 20. Патерн Prototype

// ---------- Вкладений об'єкт: показує різницю між поверхневою та глибокою копією ----------
public class EnemyStats
{
    public int Armor;
    public EnemyStats Copy() { return new EnemyStats { Armor = Armor }; }
}

// ---------- Prototype ----------
public abstract class EnemyPrototype
{
    public string Name;
    public int Health;
    public int Damage;
    public EnemyStats Stats = new EnemyStats();

    public abstract EnemyPrototype Clone();

    // MemberwiseClone копіює поля; вкладений об'єкт Stats копіюємо окремо (глибока копія)
    protected EnemyPrototype CopyBase()
    {
        EnemyPrototype copy = (EnemyPrototype)MemberwiseClone();
        copy.Stats = Stats.Copy();
        return copy;
    }

    // Лише MemberwiseClone: Stats залишається спільним для оригіналу й копії
    public EnemyPrototype ShallowClone() { return (EnemyPrototype)MemberwiseClone(); }

    public override string ToString()
    {
        return Name + " HP=" + Health + " DMG=" + Damage + " Armor=" + Stats.Armor;
    }
}

public class Goblin : EnemyPrototype
{
    public Goblin() { Name = "Goblin"; Health = 100; Damage = 10; Stats.Armor = 2; }
    public override EnemyPrototype Clone() { return CopyBase(); }
}

public class Troll : EnemyPrototype
{
    public Troll() { Name = "Troll"; Health = 250; Damage = 30; Stats.Armor = 8; }
    public override EnemyPrototype Clone() { return CopyBase(); }
}

public class Orc : EnemyPrototype
{
    public Orc() { Name = "Orc"; Health = 160; Damage = 20; Stats.Armor = 4; }
    public override EnemyPrototype Clone() { return CopyBase(); }
}

// =================== Самостійна робота: артефакти ===================
public class Artifact
{
    public string Name;
    public string Kind;
    public int Power;
    public int Weight;
    public List<string> Tags = new List<string>();

    public Artifact Clone()
    {
        Artifact copy = (Artifact)MemberwiseClone();
        copy.Tags = new List<string>(Tags);   // окремий список тегів для копії
        return copy;
    }

    public override string ToString()
    {
        string tags = Tags.Count == 0 ? "-" : string.Join(", ", Tags.ToArray());
        return Name + " (" + Kind + "): power " + Power + ", weight " + Weight + ", tags: " + tags;
    }
}

// =================== Демонстрація ===================
public class Lab20_Prototype : MonoBehaviour
{
    private List<EnemyPrototype> prototypes = new List<EnemyPrototype>();
    private List<EnemyPrototype> army = new List<EnemyPrototype>();
    private Dictionary<string, GameObject> templates = new Dictionary<string, GameObject>();
    private Dictionary<string, int> counts = new Dictionary<string, int>();
    private Dictionary<string, float> rows = new Dictionary<string, float>();
    private Dictionary<string, float> halfHeight = new Dictionary<string, float>();
    private Dictionary<string, Artifact> artifactTemplates = new Dictionary<string, Artifact>();
    private List<GameObject> clones = new List<GameObject>();
    private int artifactCount;
    private string status = "";

    private IEnumerator Start()
    {
        Camera.main.transform.position = new Vector3(0f, 9f, -6f);
        Camera.main.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

        // 1. Прототипи на C# і клонування через Clone()
        Debug.Log("--- Prototypes (plain C#) ---");
        prototypes.Add(new Goblin());
        prototypes.Add(new Troll());
        prototypes.Add(new Orc());
        foreach (EnemyPrototype p in prototypes) Debug.Log("Prototype: " + p);

        Debug.Log("--- Army from clones ---");
        int[] amount = { 4, 2, 3 };
        for (int i = 0; i < prototypes.Count; i++)
        {
            for (int n = 1; n <= amount[i]; n++)
            {
                EnemyPrototype clone = prototypes[i].Clone();
                clone.Name = prototypes[i].Name + " #" + n;
                if (n % 3 == 0) clone.Health += 20;   // клон можна змінити після створення
                army.Add(clone);
                Debug.Log("Created clone: " + clone.Name + " HP=" + clone.Health);
            }
        }
        Debug.Log("Army size: " + army.Count + ", prototype Goblin is unchanged: HP=" + prototypes[0].Health);

        // 2. Поверхнева та глибока копія
        Debug.Log("--- Shallow copy and deep copy ---");
        Goblin shallowSource = new Goblin();
        EnemyPrototype shallow = shallowSource.ShallowClone();
        shallow.Stats.Armor = 50;
        Debug.Log("MemberwiseClone only: clone Armor=50, original Armor=" + shallowSource.Stats.Armor);
        Goblin deepSource = new Goblin();
        EnemyPrototype deep = deepSource.Clone();
        deep.Stats.Armor = 50;
        Debug.Log("Clone() with Stats copy: clone Armor=50, original Armor=" + deepSource.Stats.Armor);

        // 3. Артефакти
        Debug.Log("--- Artifacts cloned from templates ---");
        artifactTemplates["Sword"] = new Artifact { Name = "Sword", Kind = "Sword", Power = 15, Weight = 5 };
        artifactTemplates["Shield"] = new Artifact { Name = "Shield", Kind = "Shield", Power = 8, Weight = 7 };
        artifactTemplates["Potion"] = new Artifact { Name = "Potion", Kind = "Potion", Power = 50, Weight = 1 };
        Artifact fireSword = artifactTemplates["Sword"].Clone();
        fireSword.Name = "Fire Sword"; fireSword.Power += 5; fireSword.Tags.Add("fire");
        Artifact heavyShield = artifactTemplates["Shield"].Clone();
        heavyShield.Name = "Heavy Shield"; heavyShield.Weight += 3; heavyShield.Tags.Add("heavy");
        Artifact bigPotion = artifactTemplates["Potion"].Clone();
        bigPotion.Name = "Big Potion"; bigPotion.Power *= 2;
        Debug.Log("Clone: " + fireSword);
        Debug.Log("Clone: " + heavyShield);
        Debug.Log("Clone: " + bigPotion);
        Debug.Log("Template: " + artifactTemplates["Sword"]);

        // 4. ScriptableObject як прототип
        Debug.Log("--- ScriptableObject prototype ---");
        EnemyData data = ScriptableObject.CreateInstance<EnemyData>();
        EnemyData dataCopy = Instantiate(data);
        dataCopy.title = "Goblin elite";
        dataCopy.health = 150;
        dataCopy.color = new Color(0.9f, 0.8f, 0.1f);
        Debug.Log("Original asset: " + data.title + ", health " + data.health);
        Debug.Log("Instantiate() copy: " + dataCopy.title + ", health " + dataCopy.health + ", same object: " + ReferenceEquals(data, dataCopy));

        // 5. Порівняння Clone() та Instantiate()
        BuildTemplates();
        Debug.Log("--- Clone() and Instantiate() ---");
        const int N = 2000;
        System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < N; i++) prototypes[0].Clone();
        sw.Stop();
        Debug.Log("Clone(): " + N + " objects in " + sw.ElapsedMilliseconds + " ms");
        sw = System.Diagnostics.Stopwatch.StartNew();
        List<GameObject> temp = new List<GameObject>();
        for (int i = 0; i < N; i++) temp.Add(Instantiate(templates["Goblin"]));
        sw.Stop();
        Debug.Log("Instantiate(): " + N + " GameObjects in " + sw.ElapsedMilliseconds + " ms");
        foreach (GameObject g in temp) Destroy(g);
        yield return new WaitForSeconds(0.5f);

        // 6. Клони у сцені через Instantiate() із різними параметрами
        Debug.Log("--- Clones in the scene (Instantiate) ---");
        string[] order = { "Goblin", "Goblin", "Goblin", "Goblin", "Troll", "Troll", "Orc", "Orc", "Orc" };
        foreach (string type in order)
        {
            Spawn(type);
            yield return new WaitForSeconds(0.2f);
        }
        Debug.Log("--- use the buttons ---");
    }

    private void BuildTemplates()
    {
        MakeTemplate("Goblin", PrimitiveType.Sphere, new Color(0.2f, 0.7f, 0.3f), 0.8f, 0.5f, -1.5f);
        MakeTemplate("Troll", PrimitiveType.Cube, new Color(0.55f, 0.35f, 0.2f), 1.3f, 0.5f, 0.2f);
        MakeTemplate("Orc", PrimitiveType.Capsule, new Color(0.8f, 0.25f, 0.25f), 0.9f, 1.0f, 1.9f);
    }

    // «Prefab»: вимкнений об'єкт-шаблон у сцені
    private void MakeTemplate(string type, PrimitiveType shape, Color color, float size, float half, float row)
    {
        GameObject t = GameObject.CreatePrimitive(shape);
        t.name = type + " template";
        t.transform.localScale = new Vector3(size, size, size);
        t.transform.position = new Vector3(0f, -50f, 0f);
        t.GetComponent<Renderer>().material.color = color;
        t.SetActive(false);
        templates[type] = t;
        counts[type] = 0;
        rows[type] = row;
        halfHeight[type] = half;
    }

    private void Spawn(string type)
    {
        GameObject template = templates[type];
        int index = counts[type]++;
        float k = 0.85f + (index * 37 % 5) * 0.08f;   // розмір клона відрізняється від шаблону
        Vector3 scale = template.transform.localScale * k;
        Vector3 pos = new Vector3(-5.6f + index * 1.9f, scale.y * halfHeight[type], rows[type]);
        GameObject clone = Instantiate(template, pos, Quaternion.identity);
        clone.SetActive(true);
        clone.name = type + " clone " + (index + 1);
        clone.transform.localScale = scale;
        Color baseColor = template.GetComponent<Renderer>().material.color;
        clone.GetComponent<Renderer>().material.color = Color.Lerp(baseColor, new Color(1f, 1f, 1f), (index % 3) * 0.2f);
        clones.Add(clone);
        Debug.Log("Instantiate: " + clone.name + ", scale " + k.ToString("0.00", CultureInfo.InvariantCulture));
    }

    private void CloneArtifact()
    {
        string[] kinds = { "Sword", "Shield", "Potion" };
        string kind = kinds[artifactCount % 3];
        Artifact a = artifactTemplates[kind].Clone();
        artifactCount++;
        a.Name = kind + " copy " + artifactCount;
        a.Power += artifactCount;
        status = a.ToString();
        Debug.Log("Clone: " + status);
    }

    private void ClearClones()
    {
        foreach (GameObject g in clones) Destroy(g);
        clones.Clear();
        foreach (string type in new List<string>(counts.Keys)) counts[type] = 0;
        Debug.Log("All scene clones removed; templates are kept");
    }

    private void OnGUI()
    {
        if (templates.Count == 0) return;
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 26;
        GUI.Label(new Rect(20, 8, 1200, 40), "Clones in scene: " + clones.Count + "    C# army: " + army.Count);
        if (GUI.Button(new Rect(20, 52, 220, 46), "Clone Goblin")) Spawn("Goblin");
        if (GUI.Button(new Rect(250, 52, 220, 46), "Clone Troll")) Spawn("Troll");
        if (GUI.Button(new Rect(480, 52, 220, 46), "Clone Orc")) Spawn("Orc");
        if (GUI.Button(new Rect(710, 52, 240, 46), "Clone artifact")) CloneArtifact();
        if (GUI.Button(new Rect(960, 52, 240, 46), "Clear clones")) ClearClones();
        GUI.Label(new Rect(20, 104, 1240, 40), status);
    }
}

using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Лабораторна робота № 18. Патерн Composite

// ---------- Component: спільний інтерфейс для листків і груп ----------
public interface IGameComponent
{
    string Name { get; }
    Transform Root { get; }
    void Render();
    void Move(Vector3 delta);
    void SetActive(bool active);
    int Count();
}

// ---------- Leaf: об'єкт сцени без вкладених елементів ----------
public abstract class SceneObject : IGameComponent
{
    protected GameObject go;
    public string Name { get; private set; }
    public Transform Root { get { return go.transform; } }
    protected abstract string Kind { get; }

    protected SceneObject(string name, PrimitiveType shape, Vector3 position, Vector3 scale, Color color)
    {
        Name = name;
        go = GameObject.CreatePrimitive(shape);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
    }

    public void Render() { Debug.Log(Group.Pad() + "Render " + Kind + ": " + Name); }
    public void Move(Vector3 delta) { go.transform.position += delta; }
    public void SetActive(bool active) { go.SetActive(active); }
    public int Count() { return 1; }
}

public class Enemy : SceneObject
{
    protected override string Kind { get { return "Enemy"; } }
    public Enemy(string name, float x, float z)
        : base(name, PrimitiveType.Sphere, new Vector3(x, 0.45f, z), new Vector3(0.9f, 0.9f, 0.9f), new Color(0.85f, 0.2f, 0.2f)) { }
}

public class Tree : SceneObject
{
    protected override string Kind { get { return "Tree"; } }
    public Tree(string name, float x, float z)
        : base(name, PrimitiveType.Capsule, new Vector3(x, 0.9f, z), new Vector3(0.6f, 0.9f, 0.6f), new Color(0.15f, 0.6f, 0.2f)) { }
}

public class Building : SceneObject
{
    protected override string Kind { get { return "Building"; } }
    public Building(string name, float x, float z)
        : base(name, PrimitiveType.Cube, new Vector3(x, 0.6f, z), new Vector3(1.4f, 1.2f, 1.4f), new Color(0.65f, 0.6f, 0.5f)) { }
}

// ---------- Composite: група, яка містить будь-які IGameComponent ----------
public class Group : IGameComponent
{
    private static int depth;
    public static string Pad() { return new string(' ', depth * 3); }

    private List<IGameComponent> children = new List<IGameComponent>();
    private GameObject node;   // порожній об'єкт: у вікні Hierarchy група містить своїх дітей
    public string Name { get; private set; }
    public Transform Root { get { return node.transform; } }

    public Group(string name)
    {
        Name = name;
        node = new GameObject(name);
    }

    public void Add(IGameComponent component)
    {
        children.Add(component);
        component.Root.SetParent(node.transform);
    }

    public void Remove(IGameComponent component)
    {
        children.Remove(component);
        component.Root.SetParent(null);
    }

    public void Render()
    {
        Debug.Log(Pad() + "Render Group: " + Name + " (" + Count() + " objects)");
        depth++;
        foreach (IGameComponent child in children) child.Render();   // рекурсія для вкладених груп
        depth--;
    }

    public void Move(Vector3 delta) { foreach (IGameComponent child in children) child.Move(delta); }
    public void SetActive(bool active) { foreach (IGameComponent child in children) child.SetActive(active); }

    public int Count()
    {
        int total = 0;
        foreach (IGameComponent child in children) total += child.Count();
        return total;
    }
}

// =================== Самостійна робота: дерево UI ===================
public interface IUIElement
{
    string Name { get; }
    bool Visible { get; set; }
    void Show();
    float Height();
    void Draw(float x, ref float y, float width);
}

public class UIText : IUIElement
{
    public string Name { get; private set; }
    public bool Visible { get; set; }
    public UIText(string text) { Name = text; Visible = true; }

    public void Show() { if (Visible) Debug.Log(UIPanel.Pad() + "Show Text: " + Name); }
    public float Height() { return Visible ? 32f : 0f; }

    public void Draw(float x, ref float y, float width)
    {
        if (!Visible) return;
        GUI.Label(new Rect(x + 6f, y, width - 12f, 30f), Name);
        y += 32f;
    }
}

public class UIButton : IUIElement
{
    public string Name { get; set; }
    public bool Visible { get; set; }
    private System.Action onClick;
    public UIButton(string label, System.Action onClick) { Name = label; Visible = true; this.onClick = onClick; }

    public void Show() { if (Visible) Debug.Log(UIPanel.Pad() + "Show Button: " + Name); }
    public float Height() { return Visible ? 48f : 0f; }

    public void Draw(float x, ref float y, float width)
    {
        if (!Visible) return;
        if (GUI.Button(new Rect(x, y, width, 42f), Name) && onClick != null) onClick();
        y += 48f;
    }
}

public class UIPanel : IUIElement
{
    private static int depth;
    public static string Pad() { return new string(' ', depth * 3); }

    private List<IUIElement> children = new List<IUIElement>();
    public string Name { get; private set; }
    public bool Visible { get; set; }
    public UIPanel(string name) { Name = name; Visible = true; }

    public void Add(IUIElement element) { children.Add(element); }

    public void Show()
    {
        if (!Visible) { Debug.Log(Pad() + "Hidden branch: " + Name + " (skipped)"); return; }
        Debug.Log(Pad() + "Show Panel: " + Name);
        depth++;
        foreach (IUIElement child in children) child.Show();
        depth--;
    }

    public float Height()
    {
        if (!Visible) return 0f;
        float h = 42f;
        foreach (IUIElement child in children) h += child.Height();
        return h + 6f;
    }

    public void Draw(float x, ref float y, float width)
    {
        if (!Visible) return;
        float h = Height();
        GUI.Box(new Rect(x, y, width, h), Name);
        float cy = y + 38f;
        foreach (IUIElement child in children) child.Draw(x + 10f, ref cy, width - 20f);
        y += h + 8f;
    }
}

// =================== Демонстрація ===================
public class Lab18_Composite : MonoBehaviour
{
    private Group world, village, guards;
    private UIPanel menu, settings;
    private bool musicOn = true;
    private bool guardsVisible = true;
    private UIButton musicButton;

    private IEnumerator Start()
    {
        Camera.main.transform.position = new Vector3(0f, 9f, -6f);
        Camera.main.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

        Debug.Log("--- Group with different objects ---");
        village = new Group("Village");
        village.Add(new Building("House A", 0.5f, 2.5f));
        village.Add(new Building("House B", 2.2f, 1.0f));
        village.Add(new Tree("Tree 2", 1.4f, -0.8f));
        village.Render();
        yield return new WaitForSeconds(1f);

        Debug.Log("--- Nested group: Composite works recursively ---");
        guards = new Group("Guards");
        guards.Add(new Enemy("Guard 1", -0.6f, 0.2f));
        guards.Add(new Enemy("Guard 2", -1.4f, 1.6f));
        village.Add(guards);
        world = new Group("World");
        world.Add(new Enemy("Wolf", -4.2f, 2.8f));
        world.Add(new Tree("Oak", -3.0f, 0.4f));
        world.Add(village);
        world.Render();
        Debug.Log("Objects in World: " + world.Count());
        yield return new WaitForSeconds(1.2f);

        MoveVillage();
        yield return new WaitForSeconds(1.2f);

        ToggleGuards();
        yield return new WaitForSeconds(1.2f);
        ToggleGuards();
        yield return new WaitForSeconds(0.6f);

        Debug.Log("--- UI tree ---");
        BuildMenu();
        menu.Show();
        yield return new WaitForSeconds(0.6f);
        Debug.Log("--- one branch is hidden ---");
        settings.Visible = false;
        menu.Show();
        yield return new WaitForSeconds(0.6f);
        settings.Visible = true;
        Debug.Log("--- use the buttons ---");
    }

    private void MoveVillage()
    {
        village.Move(new Vector3(1.0f, 0f, 0f));
        Debug.Log("Village moved by (1.0, 0.0, 0.0): " + village.Count() + " objects moved together");
    }

    private void ToggleGuards()
    {
        guardsVisible = !guardsVisible;
        guards.SetActive(guardsVisible);
        Debug.Log("Branch Guards is " + (guardsVisible ? "visible" : "hidden") + " (" + guards.Count() + " objects)");
    }

    private void BuildMenu()
    {
        menu = new UIPanel("Main menu");
        menu.Add(new UIText("Lab 18: Composite"));
        menu.Add(new UIButton("Play", () => Debug.Log("Button Play pressed")));
        settings = new UIPanel("Settings");
        settings.Add(new UIText("Sound options"));
        musicButton = new UIButton("Music: ON", ToggleMusic);
        settings.Add(musicButton);
        settings.Add(new UIButton("Back", () => { settings.Visible = false; Debug.Log("Branch Settings hidden"); }));
        menu.Add(settings);
        UIPanel info = new UIPanel("Info");
        info.Add(new UIText("Version 1.0"));
        menu.Add(info);
    }

    private void ToggleMusic()
    {
        musicOn = !musicOn;
        musicButton.Name = "Music: " + (musicOn ? "ON" : "OFF");
        Debug.Log("Music is " + (musicOn ? "ON" : "OFF"));
    }

    private void OnGUI()
    {
        if (world == null || menu == null) return;
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 22;
        GUI.skin.label.fontSize = 22;
        GUI.skin.box.fontSize = 22;
        GUI.Label(new Rect(20, 8, 500, 36), "Objects in World: " + world.Count());
        if (GUI.Button(new Rect(20, 50, 300, 46), "Move Village (+1)")) MoveVillage();
        if (GUI.Button(new Rect(20, 104, 300, 46), "Toggle branch Guards")) ToggleGuards();
        if (GUI.Button(new Rect(20, 158, 300, 46), "Render World")) world.Render();
        if (GUI.Button(new Rect(20, 212, 300, 46), "Show UI tree")) menu.Show();
        if (GUI.Button(new Rect(20, 266, 300, 46), "Toggle Settings branch")) settings.Visible = !settings.Visible;
        float y = 20f;
        menu.Draw(920f, ref y, 340f);
    }
}

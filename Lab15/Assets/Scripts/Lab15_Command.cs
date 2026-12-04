using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Лабораторна робота № 15. Патерн Command

// ---------- Інтерфейс команди ----------
public interface ICommand
{
    string Name { get; }
    void Execute();
    void Undo();
}

// ---------- Команда руху ----------
public class MoveCommand : ICommand
{
    private Transform player;
    private Vector3 direction;
    private string label;

    public MoveCommand(string label, Transform player, Vector3 direction)
    {
        this.label = label;
        this.player = player;
        this.direction = direction;
    }

    public string Name { get { return label; } }
    public void Execute() { player.position += direction; }
    public void Undo() { player.position -= direction; }
}

// ---------- Самостійна робота: видалення з відновленням ----------
public class DeleteCommand : ICommand
{
    private GameObject target;

    public DeleteCommand(GameObject target) { this.target = target; }

    public string Name { get { return "Delete " + target.name; } }
    public void Execute() { target.SetActive(false); }   // об'єкт не знищується, тому його можна відновити
    public void Undo() { target.SetActive(true); }
}

// ---------- Самостійна робота: штрихи на полотні ----------
public class DrawStrokeCommand : ICommand
{
    private GameObject stroke;

    public DrawStrokeCommand(GameObject stroke) { this.stroke = stroke; }

    public string Name { get { return "Draw " + stroke.name; } }
    public void Execute() { stroke.SetActive(true); }
    public void Undo() { stroke.SetActive(false); }
}

// ---------- Invoker: історія, Undo і Redo ----------
public class CommandInvoker
{
    private Stack<ICommand> undoStack = new Stack<ICommand>();
    private Stack<ICommand> redoStack = new Stack<ICommand>();

    public int UndoCount { get { return undoStack.Count; } }
    public int RedoCount { get { return redoStack.Count; } }

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        undoStack.Push(command);
        redoStack.Clear();            // нова дія робить Redo неможливим
        Debug.Log("Execute: " + command.Name);
    }

    public bool UndoLast()
    {
        if (undoStack.Count == 0)
        {
            Debug.Log("Undo: history is empty");
            return false;
        }
        ICommand command = undoStack.Pop();
        command.Undo();
        redoStack.Push(command);
        Debug.Log("Undo: " + command.Name);
        return true;
    }

    public bool RedoLast()
    {
        if (redoStack.Count == 0)
        {
            Debug.Log("Redo: nothing to redo");
            return false;
        }
        ICommand command = redoStack.Pop();
        command.Execute();
        undoStack.Push(command);
        Debug.Log("Redo: " + command.Name);
        return true;
    }

    public void Clear()
    {
        Debug.Log("History cleared (" + undoStack.Count + " commands)");
        undoStack.Clear();
        redoStack.Clear();
    }

    // Назви виконаних команд від найстарішої до найновішої
    public List<string> Names()
    {
        List<string> names = new List<string>();
        foreach (ICommand c in undoStack) names.Add(c.Name);
        names.Reverse();
        return names;
    }
}

// ---------- Демонстрація ----------
public class Lab15_Command : MonoBehaviour
{
    private CommandInvoker invoker = new CommandInvoker();
    private Transform player;
    private List<GameObject> crates = new List<GameObject>();
    private int strokeCount = 0;

    private static string Pos(Vector3 v)
    {
        return "(" + v.x.ToString("0.#", CultureInfo.InvariantCulture) + ", " + v.z.ToString("0.#", CultureInfo.InvariantCulture) + ")";
    }

    private void Start()
    {
        // Вигляд зверху, щоб рух по осях X і Z було видно
        Camera.main.transform.position = new Vector3(0f, 9f, -6f);
        Camera.main.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

        GameObject pg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pg.name = "Player";
        pg.transform.position = new Vector3(0f, 0.5f, 0f);
        pg.GetComponent<Renderer>().material.color = new Color(0.2f, 0.5f, 0.95f);
        player = pg.transform;

        for (int i = 0; i < 3; i++)
        {
            GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = "Crate " + (i + 1);
            c.transform.position = new Vector3(-4f + i * 4f, 0.5f, 3f);
            c.GetComponent<Renderer>().material.color = new Color(0.85f, 0.45f, 0.15f);
            crates.Add(c);
        }

        Debug.Log("--- Move commands ---");
        Do(Vector3.forward, "Move Forward");
        Do(Vector3.forward, "Move Forward");
        Do(Vector3.right, "Move Right");
        Debug.Log("Player position " + Pos(player.position));

        Debug.Log("--- Undo / Redo ---");
        invoker.UndoLast();
        Debug.Log("Player position " + Pos(player.position));
        invoker.RedoLast();
        Debug.Log("Player position " + Pos(player.position));

        Debug.Log("--- DeleteCommand ---");
        DeleteCrate();
        invoker.UndoLast();      // відновлення об'єкта

        Debug.Log("--- DrawStrokeCommand ---");
        DrawStroke();
        DrawStroke();
        invoker.UndoLast();      // скасування останнього штриху

        Debug.Log("--- Action history ---");
        List<string> names = invoker.Names();
        for (int i = 0; i < names.Count; i++) Debug.Log((i + 1) + ". " + names[i]);
    }

    private void Do(Vector3 dir, string label)
    {
        invoker.ExecuteCommand(new MoveCommand(label, player, dir));
    }

    private void DeleteCrate()
    {
        foreach (GameObject c in crates)
        {
            if (c.activeSelf)
            {
                invoker.ExecuteCommand(new DeleteCommand(c));
                return;
            }
        }
        Debug.Log("No crates left");
    }

    private void DrawStroke()
    {
        strokeCount++;
        GameObject s = new GameObject("Stroke " + strokeCount);
        LineRenderer lr = s.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startWidth = 0.15f;
        lr.endWidth = 0.15f;
        Color col = Color.HSVToRGB((strokeCount * 0.17f) % 1f, 0.8f, 0.95f);
        lr.startColor = col;
        lr.endColor = col;
        int n = 17;
        lr.positionCount = n;
        float z = -3.8f + (strokeCount % 3) * 0.8f;
        for (int i = 0; i < n; i++)
        {
            float x = -4f + i * 0.5f;
            lr.SetPosition(i, new Vector3(x, 0.05f, z + 0.35f * Mathf.Sin(i * 0.9f + strokeCount)));
        }
        s.SetActive(false);               // команда сама вмикає штрих
        invoker.ExecuteCommand(new DrawStrokeCommand(s));
    }

    // Кнопки та клавіші (IMGUI): W A S D, Z (Undo), Y (Redo)
    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 22;
        GUI.skin.label.fontSize = 26;
        GUI.skin.box.fontSize = 22;
        Event ev = Event.current;
        if (ev != null && ev.type == EventType.KeyDown)
        {
            if (ev.keyCode == KeyCode.W) Do(Vector3.forward, "Move Forward");
            if (ev.keyCode == KeyCode.S) Do(Vector3.back, "Move Back");
            if (ev.keyCode == KeyCode.A) Do(Vector3.left, "Move Left");
            if (ev.keyCode == KeyCode.D) Do(Vector3.right, "Move Right");
            if (ev.keyCode == KeyCode.Z) invoker.UndoLast();
            if (ev.keyCode == KeyCode.Y) invoker.RedoLast();
        }
        if (player == null) return;
        GUI.Label(new Rect(20, 8, 900, 40), "Position " + Pos(player.position) + "   Undo: " + invoker.UndoCount + "   Redo: " + invoker.RedoCount);
        if (GUI.Button(new Rect(20, 55, 150, 50), "Forward (W)")) Do(Vector3.forward, "Move Forward");
        if (GUI.Button(new Rect(180, 55, 150, 50), "Back (S)")) Do(Vector3.back, "Move Back");
        if (GUI.Button(new Rect(340, 55, 150, 50), "Left (A)")) Do(Vector3.left, "Move Left");
        if (GUI.Button(new Rect(500, 55, 150, 50), "Right (D)")) Do(Vector3.right, "Move Right");
        if (GUI.Button(new Rect(20, 115, 150, 50), "Undo (Z)")) invoker.UndoLast();
        if (GUI.Button(new Rect(180, 115, 150, 50), "Redo (Y)")) invoker.RedoLast();
        if (GUI.Button(new Rect(340, 115, 150, 50), "Delete crate")) DeleteCrate();
        if (GUI.Button(new Rect(500, 115, 150, 50), "Draw stroke")) DrawStroke();
        if (GUI.Button(new Rect(20, 175, 310, 50), "Clear history")) invoker.Clear();

        // Меню «Історія дій»
        List<string> names = invoker.Names();
        string text = "Action history (" + names.Count + ")";
        int from = Mathf.Max(0, names.Count - 8);
        for (int i = from; i < names.Count; i++) text += "\n" + (i + 1) + ". " + names[i];
        GUI.Box(new Rect(1000, 8, 270, 40 + 28 * Mathf.Min(names.Count, 8)), text);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

public enum LevelStatus { NotLoaded, Playing, Won, Lost }
public enum LoseReason { OutOfUndo, GateClosed }

// =====================================================================
// BAGIAN 2: UndoManager
// Hanya logika permainan. UI/visual cukup berlangganan event.
// =====================================================================
public class UndoManager : MonoBehaviour
{
    private LevelData level;

    // Puncak stack = tujuan Undo berikutnya
    private readonly Stack<GameStateSnapshot> history = new Stack<GameStateSnapshot>();

    public event Action<GameStateSnapshot> LevelLoaded;
    public event Action<GameStateSnapshot, GameStateSnapshot> UndoPerformed; // (sebelum, sesudah)
    public event Action LevelWon;
    public event Action<LoseReason> LevelLost;

    public LevelData Level => level;
    public GameStateSnapshot Current { get; private set; }
    public LevelStatus Status { get; private set; } = LevelStatus.NotLoaded;

    public void Restart() => LoadLevel(level);

    public void LoadLevel(LevelData data)
    {
        level = data;
        history.Clear();
        Current = null;
        Status = LevelStatus.NotLoaded;
        if (!IsLevelValid()) return;

        BuildHistory();
        Status = LevelStatus.Playing;
        LevelLoaded?.Invoke(Current);
    }

    public bool TryUndo()
    {
        if (Status != LevelStatus.Playing) return false;

        if (Current.UndoRemaining <= 0 || history.Count == 0)
            return Lose(LoseReason.OutOfUndo);

        GameStateSnapshot next = history.Peek();
        if (IsBlocked(next.Position, Current))
            return Lose(LoseReason.GateClosed);

        GameStateSnapshot previous = Current;
        Current = history.Pop();
        bool won = Current.Position == level.solutionPath[0];

        // Status diperbarui dulu agar listener membaca nilai yang benar
        if (won) Status = LevelStatus.Won;
        UndoPerformed?.Invoke(previous, Current);

        if (won) LevelWon?.Invoke();
        else if (Current.UndoRemaining <= 0) Lose(LoseReason.OutOfUndo);

        return true;
    }

    // Hitung semua state dari Finish ke Start, lalu isi stack
    private void BuildHistory()
    {
        List<Vector2Int> path = level.solutionPath;

        var gates = new bool[level.toggles.Count];
        for (int i = 0; i < gates.Length; i++) gates[i] = level.toggles[i].startsActive;

        Current = new GameStateSnapshot(path[path.Count - 1], level.maxUndo, gates);

        var steps = new List<GameStateSnapshot>();
        GameStateSnapshot state = Current;
        for (int i = path.Count - 2; i >= 0; i--)
        {
            state = CreateNextState(state, path[i]);
            steps.Add(state);
        }

        for (int i = steps.Count - 1; i >= 0; i--) history.Push(steps[i]);
    }

    // Aturan efek samping saat mundur. Tambahkan mekanik tile baru di sini.
    private GameStateSnapshot CreateNextState(GameStateSnapshot from, Vector2Int target)
    {
        bool[] gates = from.CopyGateStates();
        for (int i = 0; i < gates.Length; i++)
            if (level.toggles[i].switchCell == target) gates[i] = !gates[i];

        return new GameStateSnapshot(target, from.UndoRemaining - 1, gates);
    }

    private bool IsBlocked(Vector2Int cell, GameStateSnapshot state)
    {
        for (int i = 0; i < level.toggles.Count; i++)
            if (level.toggles[i].cell == cell && !state.GateStates[i]) return true;
        return false;
    }

    private bool IsLevelValid()
    {
        if (level == null || level.solutionPath.Count < 2)
        {
            Debug.LogError("LevelData kosong atau jalur kurang dari 2 tile.", this);
            return false;
        }

        for (int i = 1; i < level.solutionPath.Count; i++)
        {
            Vector2Int d = level.solutionPath[i] - level.solutionPath[i - 1];
            if (Mathf.Abs(d.x) + Mathf.Abs(d.y) != 1)
            {
                Debug.LogError($"Jalur tidak bersebelahan pada indeks {i}.", this);
                return false;
            }
        }
        foreach (Vector2Int cell in level.solutionPath)
        {
            if (!level.IsInside(cell) || level.walls.Contains(cell))
            {
                Debug.LogError($"Jalur keluar grid atau menabrak Wall di {cell}.", this);
                return false;
            }
        }
        return true;
    }

    // Selalu mengembalikan false agar bisa dipakai langsung di TryUndo
    private bool Lose(LoseReason reason)
    {
        Status = LevelStatus.Lost;
        LevelLost?.Invoke(reason);
        return false;
    }
}

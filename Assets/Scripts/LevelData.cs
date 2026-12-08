using System;
using System.Collections.Generic;
using UnityEngine;

public enum TileType { Floor, Wall, Start, Finish, ToggleTile }

[Serializable]
public struct ToggleData
{
    public Vector2Int cell;         // posisi ToggleTile
    public Vector2Int switchCell;   // mundur ke sini membalik status ToggleTile
    public bool startsActive;       // aktif = bisa dilewati
}

[CreateAssetMenu(menuName = "Undo Puzzle/Level Data", fileName = "Level_01")]
public class LevelData : ScriptableObject
{
    [Min(1)] public int width = 5;
    [Min(1)] public int height = 5;
    [Min(1)] public int maxUndo = 6;

    [Tooltip("Urut dari Start ke Finish. Start/Finish diambil dari ujung jalur.")]
    public List<Vector2Int> solutionPath = new List<Vector2Int>
    {
        new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0),
        new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(3, 2),
        new Vector2Int(4, 2)
    };

    public List<Vector2Int> walls = new List<Vector2Int> { new Vector2Int(1, 1), new Vector2Int(3, 1) };

    public List<ToggleData> toggles = new List<ToggleData>
    {
        new ToggleData { cell = new Vector2Int(2, 0), switchCell = new Vector2Int(2, 2), startsActive = false }
    };

    public bool IsInside(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < width && c.y < height;

    // Panggil hanya jika solutionPath tidak kosong
    public TileType GetTileType(Vector2Int c)
    {
        if (c == solutionPath[0]) return TileType.Start;
        if (c == solutionPath[solutionPath.Count - 1]) return TileType.Finish;
        if (walls.Contains(c)) return TileType.Wall;
        return toggles.Exists(t => t.cell == c) ? TileType.ToggleTile : TileType.Floor;
    }
}

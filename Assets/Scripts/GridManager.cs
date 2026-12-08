using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Referensi")]
    [SerializeField] private LevelData level;
    [SerializeField] private UndoManager undoManager;
    [SerializeField] private Camera cam;

    [Header("Prefab")]
    [SerializeField] private SpriteRenderer floorPrefab;
    [SerializeField] private SpriteRenderer wallPrefab;
    [SerializeField] private SpriteRenderer startPrefab;
    [SerializeField] private SpriteRenderer finishPrefab;
    [SerializeField] private SpriteRenderer togglePrefab;
    [SerializeField] private Transform playerPrefab;

    [Header("Visual")]
    [SerializeField] private float moveDuration = 0.15f;
    [SerializeField] private Color toggleOn = Color.white;
    [SerializeField] private Color toggleOff = Color.red;
    [SerializeField] private Color switchColor = Color.magenta;

    private readonly Dictionary<Vector2Int, SpriteRenderer> tiles = new Dictionary<Vector2Int, SpriteRenderer>();
    private Transform player;
    private Coroutine moving;

    private void OnEnable()
    {
        undoManager.LevelLoaded += Build;
        undoManager.UndoPerformed += OnUndo;
    }

    private void OnDisable()
    {
        undoManager.LevelLoaded -= Build;
        undoManager.UndoPerformed -= OnUndo;
    }

    private void Start() => undoManager.LoadLevel(level);

    // Grid dipusatkan pada posisi kamera
    private Vector3 CellToWorld(Vector2Int cell)
    {
        Vector2 center = cam.transform.position;
        Vector2 half = new Vector2(level.width - 1, level.height - 1) * 0.5f;
        return center + (Vector2)cell - half;
    }

    private void Build(GameStateSnapshot state)
    {
        Clear();
        for (int x = 0; x < level.width; x++)
        for (int y = 0; y < level.height; y++)
        {
            var cell = new Vector2Int(x, y);
            TileType type = level.GetTileType(cell);
            SpriteRenderer tile = Instantiate(PrefabFor(type), CellToWorld(cell), Quaternion.identity, transform);
            if (level.toggles.Exists(t => t.switchCell == cell) && type == TileType.Floor)
                tile.color = switchColor;
            tiles[cell] = tile;
        }

        player = Instantiate(playerPrefab, CellToWorld(state.Position), Quaternion.identity, transform);
        RefreshToggles(state);
    }

    private void Clear()
    {
        if (moving != null) StopCoroutine(moving);
        foreach (SpriteRenderer tile in tiles.Values) Destroy(tile.gameObject);
        tiles.Clear();
        if (player != null) Destroy(player.gameObject);
    }

    private SpriteRenderer PrefabFor(TileType type)
    {
        switch (type)
        {
            case TileType.Wall: return wallPrefab;
            case TileType.Start: return startPrefab;
            case TileType.Finish: return finishPrefab;
            case TileType.ToggleTile: return togglePrefab;
            default: return floorPrefab;
        }
    }

    private void OnUndo(GameStateSnapshot before, GameStateSnapshot after)
    {
        if (moving != null) StopCoroutine(moving);
        moving = StartCoroutine(MoveTo(CellToWorld(after.Position)));
        RefreshToggles(after);
    }

    private void RefreshToggles(GameStateSnapshot state)
    {
        for (int i = 0; i < level.toggles.Count; i++)
        {
            Vector2Int cell = level.toggles[i].cell;
            // Start/Finish tidak diwarnai ulang
            if (level.GetTileType(cell) == TileType.ToggleTile && tiles.TryGetValue(cell, out var tile))
                tile.color = state.GateStates[i] ? toggleOn : toggleOff;
        }
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        Vector3 from = player.position;
        for (float t = 0f; t < moveDuration; t += Time.deltaTime)
        {
            player.position = Vector3.Lerp(from, target, Mathf.SmoothStep(0f, 1f, t / moveDuration));
            yield return null;
        }
        player.position = target;
    }
}

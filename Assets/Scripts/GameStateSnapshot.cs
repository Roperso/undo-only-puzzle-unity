using System.Collections.Generic;
using UnityEngine;

// =====================================================================
// BAGIAN 1: GameStateSnapshot
// Data murni (bukan MonoBehaviour) dan immutable.
// =====================================================================
public sealed class GameStateSnapshot
{
    private readonly bool[] gateStates;

    public Vector2Int Position { get; }
    public int UndoRemaining { get; }

    // true = gate aktif (bisa dilewati). Urutannya sama dengan LevelData.gates.
    public IReadOnlyList<bool> GateStates { get; }

    public GameStateSnapshot(Vector2Int position, int undoRemaining, bool[] gates)
    {
        Position = position;
        UndoRemaining = undoRemaining;
        gateStates = (bool[])gates.Clone();            // salinan, agar riwayat tidak ikut berubah
        GateStates = System.Array.AsReadOnly(gateStates);
    }

    public bool[] CopyGateStates() => (bool[])gateStates.Clone();
}

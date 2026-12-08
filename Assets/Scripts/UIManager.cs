using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class UIManager : MonoBehaviour
{
    [SerializeField] private UndoManager undoManager;
    [SerializeField] private TMP_Text undoText;
    [SerializeField] private Button undoButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TMP_Text loseText;
    [SerializeField] private float panelDelay = 0.25f;

    private void OnEnable()
    {
        undoManager.LevelLoaded += OnLoaded;
        undoManager.UndoPerformed += OnUndo;
        undoManager.LevelWon += OnWon;
        undoManager.LevelLost += OnLost;
        undoButton.onClick.AddListener(Undo);
        restartButton.onClick.AddListener(Restart);
    }

    private void OnDisable()
    {
        undoManager.LevelLoaded -= OnLoaded;
        undoManager.UndoPerformed -= OnUndo;
        undoManager.LevelWon -= OnWon;
        undoManager.LevelLost -= OnLost;
        undoButton.onClick.RemoveListener(Undo);
        restartButton.onClick.RemoveListener(Restart);
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb == null) return;
        if (kb.zKey.wasPressedThisFrame) Undo();
        if (kb.rKey.wasPressedThisFrame) Restart();
#else
        if (Input.GetKeyDown(KeyCode.Z)) Undo();
        if (Input.GetKeyDown(KeyCode.R)) Restart();
#endif
    }

    private void Undo() => undoManager.TryUndo();
    private void Restart() => undoManager.Restart();

    private void OnLoaded(GameStateSnapshot state)
    {
        CancelInvoke();
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        undoButton.interactable = true;
        SetUndoText(state);
    }

    private void OnUndo(GameStateSnapshot before, GameStateSnapshot after) => SetUndoText(after);
    private void SetUndoText(GameStateSnapshot state) => undoText.text = $"Sisa Undo: {state.UndoRemaining}";

    private void OnWon()
    {
        undoButton.interactable = false;
        Invoke(nameof(ShowWin), panelDelay);
    }

    private void OnLost(LoseReason reason)
    {
        undoButton.interactable = false;
        loseText.text = reason == LoseReason.GateClosed ? "Kalah: jalan tertutup" : "Kalah: Undo habis";
        Invoke(nameof(ShowLose), panelDelay);
    }

    private void ShowWin() => winPanel.SetActive(true);
    private void ShowLose() => losePanel.SetActive(true);
}

using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField] private BoardRaycaster raycaster;
    [SerializeField] private RegionManager regionManager;
    [SerializeField] private RegionController controller;
    [SerializeField] private TutorialManager tutorialManager;
    private GameInput input;

    private void Awake() => input = new GameInput();
    private void OnEnable() => input.Enable();
    private void OnDisable() => input.Disable();
    private void OnDestroy() => input.Dispose();

    private void Update()
    {
        var press = input.Gameplay.Press;
        if (!GameManager.Instance.IsGameCompleted)
        {
            if (press.WasPressedThisFrame())
                BeginInput();

            if (controller.HasActiveRegion && (press.IsPressed() || press.WasReleasedThisFrame()))
                ContinueInput();
        }

        if (press.WasReleasedThisFrame() && controller.HasActiveRegion)
        {
            bool completed = controller.ActiveRegion.IsComplete;
            controller.EndRegion();
            tutorialManager?.OnPlayerReleased(completed);
        }
    }

    private BoardCell PointerCell() =>
        raycaster.GetCellUnderPointer(input.Gameplay.Point.ReadValue<Vector2>());

    private void BeginInput()
    {
        if (PointerCell()?.Tile is not NumberTile numberTile)
            return;

        var region = regionManager.GetRegion(numberTile);
        if (region == null)
            return;

        OnboardingLog.Once("first_input");
        controller.BeginRegion(region);
        tutorialManager?.OnNumberTilePressed();
    }

    private void ContinueInput()
    {
        var cell = PointerCell();
        if (cell == null)
            return;

        controller.TryAddTile(cell.Tile);
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

// Converts touch or pointer dragging into horizontal player input.
public class JoystickController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Joystick UI")]
    // UI elements for the joystick's background and movable handle.
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;
    public float handleLimit = 80f;

    [Header("Player Reference")]
    // Player that receives the joystick's horizontal input.
    public PlayerController player;

    // Normalized joystick direction, where each axis ranges from -1 to 1.
    private Vector2 inputVector = Vector2.zero;

    // Find the joystick background and player when they were not assigned manually.
    void Start()
    {
        if (joystickBackground == null)
        {
            joystickBackground = GetComponent<RectTransform>();
        }

        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
        }
    }

    // Begin updating the joystick position as soon as the user presses it.
    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    // Convert the pointer position into joystick input and update the UI handle.
    public void OnDrag(PointerEventData eventData)
    {
        if (joystickBackground == null || joystickHandle == null) return;

        Vector2 localPoint;
        // Convert screen coordinates into coordinates relative to the joystick background.
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                joystickBackground, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            // Normalize the pointer offset using the size of the joystick background.
            Vector2 radius = joystickBackground.sizeDelta * 0.5f;
            inputVector = new Vector2(localPoint.x / radius.x, localPoint.y / radius.y);

            // Clamp the input to the joystick's circular movement range.
            if (inputVector.magnitude > 1f)
            {
                inputVector = inputVector.normalized;
            }

            // Move the handle to visually reflect the current input.
            joystickHandle.anchoredPosition = new Vector2(
                inputVector.x * handleLimit,
                inputVector.y * handleLimit);

            // Send horizontal movement input to the player controller.
            if (player != null)
            {
                player.SetJoystickInput(inputVector.x);

                // Allow jumping by flicking the joystick up
                // if (inputVector.y > 0.65f && !upwardJumpTriggered)
                // {
                //     upwardJumpTriggered = true;
                //     player.OnJumpButton();
                // }
                // else if (inputVector.y < 0.3f)
                // {
                //     upwardJumpTriggered = false;
                // }
            }
        }
    }

    // Reset the handle and stop sending movement when the pointer is released.
    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;

        // Return the joystick handle to the center.
        if (joystickHandle != null)
        {
            joystickHandle.anchoredPosition = Vector2.zero;
        }

        // Clear horizontal movement input on the player.
        if (player != null)
        {
            player.SetJoystickInput(0f);
        }
    }
}

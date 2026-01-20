using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
public class TeleportationActivator : MonoBehaviour
{
    public XRRayInteractor teleportRay;
    public InputActionProperty teleportActivationInput;

    private void Start()
    {
        teleportRay.gameObject.SetActive(false);

        teleportActivationInput.action.performed += Action_performed;
    }

    private void Action_performed(InputAction.CallbackContext obj)
    {
        teleportRay.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (teleportActivationInput.action.WasReleasedThisFrame())
        {
            teleportRay.gameObject.SetActive(false);
        }
    }
}

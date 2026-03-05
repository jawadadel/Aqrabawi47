using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public Camera playerCamera;
    public KeyCode interactKey = KeyCode.E;

    void Update()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("PlayerInteract: playerCamera is NOT assigned!");
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        bool hitSomething = Physics.Raycast(ray, out hit, interactDistance);
        Debug.DrawRay(ray.origin, ray.direction * interactDistance, hitSomething ? Color.green : Color.red);

        if (hitSomething)
        {
            // Log what you're looking at
            Debug.Log("Looking at: " + hit.collider.name);

            PickupItem item = hit.collider.GetComponent<PickupItem>();
            if (item != null)
            {
                InteractionPromptUI.Instance?.Show($"Press {interactKey} to pick up {item.itemId}");

                if (Input.GetKeyDown(interactKey))
                {
                    Debug.Log("E pressed -> calling PickUp()");
                    item.PickUp();
                }
                return;
            }
        }

        InteractionPromptUI.Instance?.Hide();
    }
}
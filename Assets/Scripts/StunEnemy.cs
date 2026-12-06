using UnityEngine;
using UnityEngine.InputSystem;

public class StunEnemy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference stunAction;
    [SerializeField] private Camera playerCamera;

    [Header("Settings")]
    [SerializeField] private float stunRange = 10f;

    private void OnEnable()
    {
        if (stunAction != null)
        {
            stunAction.action.performed += OnToggle;
        }
        
    }

    private void OnDisable()
    {
        if (stunAction != null)
        {
            stunAction.action.performed -= OnToggle;
        }
        
    }

    private void OnToggle(InputAction.CallbackContext context)
    {
        // TODO: remember to implement stunning
        Debug.Log("Taser Activated!");

        if (playerCamera == null) return;

        Ray ray = new Ray(playerCamera.transform.position,playerCamera.transform.forward);

        Debug.DrawRay(ray.origin, ray.direction * stunRange, Color.yellow, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit, stunRange))
        {
            Debug.Log("Hit: " + hit.collider.name);

            EnemyController enemy = hit.collider.GetComponentInParent<EnemyController>();

            if (enemy != null)
            {
                enemy.GetStunned();

                Debug.Log("Enemy Stunned");
            }
        }
    }
}

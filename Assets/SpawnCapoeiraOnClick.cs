using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class SpawnCapoeiraOnClick : MonoBehaviour
{
    public GameObject capoeiraPrefab;
    public float groundY = 0f;
    public float extraYRotation = 180f;

    void Update()
    {
        bool clickedMouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        if (!clickedMouse || capoeiraPrefab == null) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, groundY, 0f));

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Quaternion targetRot = capoeiraPrefab.transform.rotation * Quaternion.Euler(0f, extraYRotation, 0f);
            Instantiate(capoeiraPrefab, hitPoint, targetRot);
        }
    }
}
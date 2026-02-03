using UnityEngine;

public class CanvasFollowCamera : MonoBehaviour
{
    public Camera mainCamera;
    public Vector3 offset = new Vector3(0,0,10);

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCamera != null)
        {
            transform.position = mainCamera.transform.position + offset;
            transform.rotation = mainCamera.transform.rotation;
        }
    }
}

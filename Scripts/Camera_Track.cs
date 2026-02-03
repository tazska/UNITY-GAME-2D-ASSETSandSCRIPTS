using UnityEngine;
public class Camera_Track : MonoBehaviour
{
// Start is called once before the first execution of Update after the MonoBehaviour is created
public GameObject Laura;
void Update()
    {
Vector3 position = transform.position;
position.x = Laura.transform.position.x;
position.y = Laura.transform.position.y;
transform.position = position;
    }
}
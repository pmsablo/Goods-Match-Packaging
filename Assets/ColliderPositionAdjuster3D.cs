using UnityEngine;

public class ColliderPositionAdjuster3D : MonoBehaviour
{
    public Transform leftCollider;  // Reference to the left collider
    public Transform rightCollider; // Reference to the right collider
    public Transform downCollider; // Reference to the right collider
    public Camera mainCamera;
    public float addPosL;
    public float addPosR;
    public float addPosD;
    void Start()
    {
        AdjustColliderPositions();
    }

    // void Update()
    // {
    //     AdjustColliderPositions();
    // }

    void AdjustColliderPositions()
    {
        // Calculate the screen width in world units
        float screenAspect = (float)Screen.width / Screen.height;
        float cameraHeight = mainCamera.orthographicSize * 2;
        float cameraWidth = cameraHeight * screenAspect;

        // Adjust the left collider position
        Vector3 leftPosition = mainCamera.transform.position - new Vector3(0, 0, cameraWidth / 2);
        leftCollider.localPosition = new Vector3(leftCollider.localPosition.x, leftCollider.localPosition.y, leftPosition.z+addPosL);

        // Adjust the right collider position
        Vector3 rightPosition = mainCamera.transform.position + new Vector3(0, 0, cameraWidth / 2);
        rightCollider.localPosition = new Vector3(rightCollider.localPosition.x, rightCollider.localPosition.y, rightPosition.z+addPosR);
      
        Vector3 downPosition = mainCamera.transform.position + new Vector3(0, 0, cameraHeight / 2);
        downCollider.localPosition = new Vector3(downPosition.z+addPosD, downCollider.localPosition.y,downCollider.localPosition.z );
        
    }
}
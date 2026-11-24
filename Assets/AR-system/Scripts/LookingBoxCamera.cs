using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookingBoxCamera : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    [Header("Movement")]
    [SerializeField]
    private float cameraSpeed = 100.0f;

    [SerializeField]
    private float cameraSpeedBosted = 200.0f;

    [SerializeField]
    bool invertMoveHorizontal = false;

    [SerializeField]
    bool invertMoveVertical = false;
   
    [Header("Zoom")]
    [SerializeField]
    float zoom = 10.0f;

    [SerializeField]
    private float zoomSpeed = 100.0f;

    [SerializeField]
    private AnimationCurve zoomSpeedRate;

     [SerializeField]
    private float minZoomDistance = 1.0f;

    [SerializeField]
    private float maxZoomDistance = 100.0f;

    [Header("Stiffness")]
    [Tooltip("Higher values creates a stiffer movement")]
    [SerializeField]
    float moveStiffness = 10f;

    [SerializeField]
    [Tooltip("Higher values creates a stiffer rotation")]
    float zoomStiffness = 5f;

    
    float seekZoom = 0f;
    Vector3 angles = Vector3.zero;
    float currentDistance = 0f;

    // Start is called before the first frame update
    void Start()
    {
        seekZoom = zoom;
    }
     
    // Update is called once per frame
    void Update()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Mouse ScrollWheel");
        float mh = Input.GetAxis("Mouse X");
        float mv = Input.GetAxis("Mouse Y");
        bool useMouse = Input.GetMouseButton(1);
        bool useSpeedBoost = Input.GetButton("Fire3");
        float currentSpeed = cameraSpeed;

        if(useSpeedBoost)
            currentSpeed = cameraSpeedBosted;

        angles.y += h * (invertMoveHorizontal?-1f:1f) * currentSpeed * Time.deltaTime;
        angles.x += v * (invertMoveVertical?-1f:1f) * currentSpeed * Time.deltaTime;

        if(useMouse)
        {
            angles.y += mh * (invertMoveHorizontal?-1f:1f) * currentSpeed * Time.deltaTime;
            angles.x += mv * (invertMoveVertical?-1f:1f) * currentSpeed * Time.deltaTime;
        }

        seekZoom += z * zoomSpeedRate.Evaluate(1f - seekZoom) * zoomSpeed * Time.deltaTime;
        seekZoom = Mathf.Clamp01(seekZoom);
        zoom = Mathf.Lerp(zoom, seekZoom, Time.deltaTime * zoomStiffness);

        currentDistance = Mathf.Lerp(minZoomDistance, maxZoomDistance, 1f - zoom);
        Quaternion seekRotation = Quaternion.Euler(0, angles.y, 0) * Quaternion.Euler(-angles.x, 0, 0);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, seekRotation, Time.deltaTime * moveStiffness);

        Vector3 seekPosition = target.transform.position - transform.forward * currentDistance;
        transform.position = seekPosition;
    }

   

    
}

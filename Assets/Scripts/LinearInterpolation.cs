using UnityEngine;

public class LinearInterpolation : MonoBehaviour
{
    public enum RotationMode { Linear, Slerp, Euler };

    [SerializeField] private Transform      start;
    [SerializeField] private Transform      end;
    [SerializeField] private RotationMode   rotationMode;
    [SerializeField] private float          duration = 5.0f;

    float elapsed = 0.0f;

    void Start()
    {
        transform.position = start.position;
        transform.rotation = start.rotation;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        if (elapsed > duration) elapsed -= duration;

        float t = elapsed / duration;

        transform.position = Vector3.Lerp(start.position, end.position, t);

        switch (rotationMode)
        {
            case RotationMode.Linear:
                transform.rotation = Quaternion.Lerp(start.rotation, end.rotation, t);
                break;
            case RotationMode.Slerp:
                transform.rotation = Quaternion.Slerp(start.rotation, end.rotation, t);
                break;
            case RotationMode.Euler:
                transform.rotation = Quaternion.Euler(Vector3.Lerp(start.rotation.eulerAngles, end.rotation.eulerAngles, t));
                break;
            default:
                break;
        }
    }
}

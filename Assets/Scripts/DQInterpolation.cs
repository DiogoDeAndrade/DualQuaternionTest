using UnityEngine;
using UC;

public class DQInterpolation: MonoBehaviour
{

    [SerializeField] private Transform      start;
    [SerializeField] private Transform      end;
    [SerializeField] private float          duration = 5.0f;

    float elapsed = 0.0f;

    DualQuaternion dqStart;
    DualQuaternion dqEnd;

    void Start()
    {
        transform.position = start.position;
        transform.rotation = start.rotation;

        dqStart = new DualQuaternion(start.position, start.rotation);
        dqEnd = new DualQuaternion(end.position, end.rotation);

        var dqA = new DualQuaternion(Vector3.zero, Quaternion.identity);
        var dqB = new DualQuaternion(new Vector3(10, 0, 0), Quaternion.identity);

        var dqMid = DualQuaternion.Lerp(dqA, dqB, 0.5f);
        dqMid.GetRotationTranslation(out var r, out var p);

        Debug.Log($"p = {p}, r = {r.eulerAngles}");
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        if (elapsed > duration) elapsed -= duration;

        float t = elapsed / duration;

        Evaluate(t, out var pos, out var rot);

        transform.position = pos;
        transform.rotation = rot;
    }

    void Evaluate(float t, out Vector3 pos, out Quaternion rot)
    { 
        var dq = DualQuaternion.Lerp(dqStart, dqEnd, t);

        dq.GetRotationTranslation(out rot, out pos);
    }

    private void OnDrawGizmos()
    {
        if ((!start) || (!end)) return;

        dqStart = new DualQuaternion(start.position, start.rotation);
        dqEnd = new DualQuaternion(end.position, end.rotation);

        float t = 0.0f;
        float tInc = 0.02f;

        Gizmos.color = Color.yellow;

        while (t < 1.0f)
        {
            Evaluate(t, out var p1, out var rot);
            Evaluate(t + tInc, out var p2, out rot);

            Gizmos.DrawLine(p1, p2);

            t += tInc;
        }
    }
}

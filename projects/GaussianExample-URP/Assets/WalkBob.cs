using UnityEngine;

public class WalkBob : MonoBehaviour
{
    public float bobSpeed = 9f;
    public float bobHeight = 0.07f;
    public float swayAngle = 8f;
    public float rockAngle = 6f;

    Vector3 startPos;
    Quaternion startRot;
    float timer = 0f;

    void Start()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool moving = Mathf.Abs(h) + Mathf.Abs(v) > 0.1f;

        if (moving)
        {
            timer += Time.deltaTime * bobSpeed;
            float y = Mathf.Abs(Mathf.Sin(timer)) * bobHeight;
            float sway = Mathf.Sin(timer) * swayAngle;
            float rock = Mathf.Sin(timer * 2f) * rockAngle;

            transform.localPosition = startPos + new Vector3(0f, y, 0f);
            transform.localRotation = startRot * Quaternion.Euler(rock, 0f, sway);
        }
        else
        {
            timer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, startPos, Time.deltaTime * 10f);
            transform.localRotation = Quaternion.Lerp(transform.localRotation, startRot, Time.deltaTime * 10f);
        }
    }
}
using UnityEngine;

public class Background : MonoBehaviour
{
    public float parallaxStrength = 0.2f;

    private Transform cam;
    private Vector3 lastCamPos;
    private float spriteWidth;

    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        spriteWidth = sr.bounds.size.x;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - lastCamPos;
        transform.position += new Vector3(delta.x * parallaxStrength, delta.y * parallaxStrength, 0);
        lastCamPos = cam.position;

        // Reposition when off-screen
        if (cam.position.x - transform.position.x >= spriteWidth)
        {
            transform.position += Vector3.right * spriteWidth * 2f;
        }
        else if (transform.position.x - cam.position.x >= spriteWidth)
        {
            transform.position -= Vector3.right * spriteWidth * 2f;
        }
    }
}

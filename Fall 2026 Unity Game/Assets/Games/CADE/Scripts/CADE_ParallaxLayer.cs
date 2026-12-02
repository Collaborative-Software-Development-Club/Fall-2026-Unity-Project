using UnityEngine;

// FOUND ONLINE. MADE BY MAXHACKER11 SHOUT OUT THAT GUY

[ExecuteInEditMode]
public class CADE_ParallaxLayer : MonoBehaviour
{
    public float parallaxFactor;

    public void Move(float delta)
    {
        Vector3 newPos = transform.localPosition;
        newPos.x -= delta * parallaxFactor;

        transform.localPosition = newPos;
    }

}
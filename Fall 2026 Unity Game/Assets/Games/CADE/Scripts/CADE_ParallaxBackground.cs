using System.Collections.Generic;
using UnityEngine;

// FOUND ONLINE. MADE BY MAXHACKER11 SHOUT OUT THAT GUY

[ExecuteInEditMode]
public class CADE_ParallaxBackground : MonoBehaviour
{
    public CADE_ParallaxCamera parallaxCamera;
    List<CADE_ParallaxLayer> parallaxLayers = new List<CADE_ParallaxLayer>();

    void Start()
    {
        if (parallaxCamera == null)
            parallaxCamera = Camera.main.GetComponent<CADE_ParallaxCamera>();

        if (parallaxCamera != null)
            parallaxCamera.onCameraTranslate += Move;

        SetLayers();
    }

    void SetLayers()
    {
        parallaxLayers.Clear();

        for (int i = 0; i < transform.childCount; i++)
        {
            CADE_ParallaxLayer layer = transform.GetChild(i).GetComponent<CADE_ParallaxLayer>();

            if (layer != null)
            {
                layer.name = "Layer-" + i;
                parallaxLayers.Add(layer);
            }
        }
    }

    void Move(float delta)
    {
        foreach (CADE_ParallaxLayer layer in parallaxLayers)
        {
            layer.Move(delta);
        }
    }
}
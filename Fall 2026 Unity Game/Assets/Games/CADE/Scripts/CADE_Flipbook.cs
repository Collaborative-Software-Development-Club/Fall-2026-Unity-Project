using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CADE_Flipbook : MonoBehaviour
{
    public int previous = 0;
    public int current = 0;

    public List<GameObject> Slides = new List<GameObject>();

    public Button previousButton;
    public Button nextButton;

    private void OnEnable()
    {
        current = 0;

        foreach (GameObject slide in Slides)
        {
            slide.SetActive(false);
        }

        Slides[current].SetActive(true);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void AdvanceSlide()
    {

        if (current < Slides.Count - 1)
        {
            Slides[current].SetActive(false);
            Slides[current + 1].SetActive(true);

            previousButton.interactable = true;

            current++;

            if (current == Slides.Count - 1)
            {
                nextButton.interactable = false;
            }
        }
    }

    // Update is called once per frame
    public void DecrementSlide()
    {
        if (current > 0)
        {
            Slides[current].SetActive(false);
            Slides[current - 1].SetActive(true);

            nextButton.interactable = true;

            current--;

            if (current == 0)
            {
                previousButton.interactable= false;
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
public class TypeTest : MonoBehaviour
{
    public Typewriter Typewriter;
    private void Start()
    {
        Typewriter.Play(
            new List<string>
            {
                "Searching my way out of confusion","In this cold night cold as my heart","Trying to find a resolution","Assurance and strength to just go on"
            }, () => Debug.LogWarning("Okay"));
    }
}

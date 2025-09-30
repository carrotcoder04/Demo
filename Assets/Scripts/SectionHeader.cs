using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SectionHeader : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI title;
    public void SetTitle(string title)
    {
        this.title.text = title;
    }
}

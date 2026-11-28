using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MadCat.MadAttributes;

namespace MadCat
{
    public class SlimArrayDemo : MonoBehaviour
    {
        [Header("--- Int Arrays ---")]
        [SlimArray] public int [] emptyArray = new int[0];
        [SlimArray] public int [] singleItemArray = new int[] { 1 };
        [SlimArray] public int [] multipleItemsArray = new int[] { 1, 2, 3, 4, 5 };

        [Header("--- Color Arrays ---")]
        [SlimArray] public Color [] emptyColors = new Color[0];
        [SlimArray] public Color [] singleColorArray = new Color[] { Color.red };
        [SlimArray] public Color [] multipleColorsArray = new Color[] { Color.red, Color.green, Color.blue };

        [Header("--- String Arrays (no label) ---")]
        [SlimArray(label: false)] public string [] emptyStringArray = new string[0];
        [SlimArray(false)] public string [] singleItemStringArray = new string[] { "Hello" };
        [SlimArray(false)] public string [] multipleItemsStringArray = new string[] { "Hello", "World", "This", "Is", "A", "Test" };
    }
}

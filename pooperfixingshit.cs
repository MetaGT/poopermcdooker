using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using GorillaNetworking;

public static class pooperfixingshit
{
    [MenuItem("poopermcdooker/fix compooper keyz")]
    private static void AddAllKeyboardStuff()
    {
        var pooperstink = new Dictionary<string, (string popperstiner, bool fartshit)>
        {
            {"a",("A",false)}, {"b",("B",false)}, {"c",("C",false)}, {"d",("D",false)},
            {"e",("E",false)}, {"f",("F",false)}, {"g",("G",false)}, {"h",("H",false)},
            {"i",("I",false)}, {"j",("J",false)}, {"k",("K",false)}, {"l",("L",false)},
            {"m",("M",false)}, {"n",("N",false)}, {"o",("O",false)}, {"p",("P",false)},
            {"q",("Q",false)}, {"r",("R",false)}, {"s",("S",false)}, {"t",("T",false)},
            {"u",("U",false)}, {"v",("V",false)}, {"w",("W",false)}, {"x",("X",false)},
            {"y",("Y",false)}, {"z",("Z",false)},
            {"1",("1",false)}, {"2",("2",false)}, {"3",("3",false)}, {"4",("4",false)},
            {"5",("5",false)}, {"6",("6",false)}, {"7",("7",false)}, {"8",("8",false)},
            {"9",("9",false)}, {"0",("0",false)},
            {"enter",("enter",true)}, {"delete",("delete",true)},
            {"up",("up",true)},     {"down",("down",true)},
            {"option 1",("option1",true)}, {"option 2",("option2",true)}, {"option 3",("option3",true)},
        };

        GorillaKeyboardButton[] allButtons = GameObject.FindObjectsOfType<GorillaKeyboardButton>();
        foreach (GorillaKeyboardButton button in allButtons)
        {
            string objName = button.gameObject.name.ToLower();
            if (pooperstink.TryGetValue(objName, out var mapping))
            {
                button.characterString = mapping.popperstiner;
                button.functionKey = mapping.fartshit;
            }
        }

        EditorUtility.DisplayDialog(
            "fix computer keyz",
            "script by metacs and yeah",
            "OK!!"
        );
    }

    [MenuItem("poopermcdooker/fix text and add components")]
    private static void RestoreAllTexts()
    {
        CanvasRenderer[] renderers = UnityEngine.Object.FindObjectsOfType<CanvasRenderer>();

        foreach (CanvasRenderer cr in renderers)
        {
            if (cr.GetComponent<Text>() == null)
            {
                Text text = cr.gameObject.AddComponent<Text>();
                text.text = cr.gameObject.name;
                text.color = Color.black;
                text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                text.alignment = TextAnchor.MiddleCenter;
            }
        }
    }
}
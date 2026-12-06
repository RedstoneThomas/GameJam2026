using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ChangeDEa : MonoBehaviour
{
    public TMP_Text text;
    void Start()
    {
        System.Random rand = new System.Random();
        if (VariableRememberer.deathMethod == "waterground")
        {
            text.text = "work";
            switch (rand.Next(3)) 
            {
                case 0: text.text = "CharName has turned to mud.Earth and Water don't mix!";break;
                case 1: text.text = "CharName has melted into sludge.Earth and Water don’t mix!";break;
                case 2: text.text = "CharName has been washed away. Earth and Water don’t mix!"; break;
               }
        }
        else if (VariableRememberer.deathMethod == "waterfire")
        {
            text.text = "work";
            switch (rand.Next(3))
            {
                case 0: text.text = "CharName has been drenched. Fire and Water don’t mix!"; break;
                case 1: text.text = "CharName has been extinguished. Fire and Water don’t mix!"; break;
                case 2: text.text = "CharName’s spark has been put out. Fire and Water don’t mix!"; break;
            }
        }
        else if (VariableRememberer.deathMethod == "airfire")
        {
            text.text = "work";
            switch (rand.Next(3))
            {
                case 0: text.text = "CharName has been blown away. Fire and Air don’t mix!"; break;
                case 1: text.text = "CharName has been extinguished. Fire and Air don’t mix!"; break;
                case 2: text.text = "CharName’s spark has been put out. Fire and Air don’t mix!"; break;
            }
        }
        else if (VariableRememberer.deathMethod == "fall")
        {
            text.text = "work";
            switch (rand.Next(3))
            {
                case 0: text.text = "CharName found a deep, dark hole. Watch your step!"; break;
                case 1: text.text = "CharName forgot to jump.Watch your step!"; break;
                case 2: text.text = "CharName succumbed to gravity. Watch your step!"; break;
            }
        }
        else
        {
            text.text = "test";
        }
    }
}

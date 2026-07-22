using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dialogue_Scene_IntroYard : MonoBehaviour
{
    private Dialogue dialogue;
    private int index = 0;

    void Start()
    {
        dialogue = Dialogue.instance;
    }

    public string[] s = new string[]
    {
        "…: ",
        "uwA! After 15 years of losing at Scioloy nats, I’m finally at Harvard!:y/n",
        "All of the buildings are so fancy here! I can’t wait to see my room! I bet it’ll be huugeee!:y/n"
    };

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // if dialogue is not currently printing OR it's waiting for user input
            if (!dialogue.isSpeaking || dialogue.isWaitingForUserInput)
            {
                // end if we're out of lines
                if (index >= s.Length)
                {
                    return;
                }

                // SAY THE NEXT LINE
                Say(s[index]);

                // move forward
                index++;
            }
        }
    }

    void Say(string s)
    {
        string[] parts = s.Split(':');
        string speech = parts[0];
        string speaker = (parts.Length >= 2) ? parts[1] : "";

        dialogue.Say(speech, false, speaker);
    }
}

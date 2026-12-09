using UnityEngine;
using extOSC;

public class OscProcess : MonoBehaviour
{
    public OSCReceiver oscReceiver;
    public PuzzleVault puzzle;
    public int photoMin = 610;
    public int photoMax = 648;
    public bool inverserPhoto;

    private bool photoRecue;
    private float positionLissee;

    void Start()
    {
        oscReceiver.Bind("/roll", TraiterPhoto);
        oscReceiver.Bind("/verify", TraiterBouton);
    }

    void TraiterPhoto(OSCMessage message)
    {
        if (photoMax <= photoMin) {
            return;
        }

        int valeur = message.Values[0].IntValue;
        float position = ((float)valeur - photoMin) / (photoMax - photoMin);
        position = Mathf.Clamp01(position);
        if (inverserPhoto) {
            position = 1f - position;
        }
        if (photoRecue) {
            positionLissee = Mathf.Lerp(positionLissee, position, 0.25f);
        } else {
            positionLissee = position;
            photoRecue = true;
        }
        puzzle.ReglerPhoto(positionLissee);
    }

    void TraiterBouton(OSCMessage message)
    {
        if (message.Values[0].IntValue == 1) {
            puzzle.Valider();
        }
    }
}

using UnityEngine;
using extOSC;

public class OscCadenas : MonoBehaviour
{
    public OSCReceiver oscReceiver;
    public OSCTransmitter oscTransmitter;
    public CadenasVault cadenas;

    private int derniereValeur = -1;
    private float tempsDepuisEnvoi;
    private int cransAccumules;

    void Start()
    {
        oscReceiver.Bind("/enc/rot", TraiterRotation);
        oscReceiver.Bind("/verify", TraiterBouton);
    }

    void Update()
    {
        int valeur = 0;
        if (cadenas.EstOuvert()) {
            valeur = 1;
        }

        tempsDepuisEnvoi += Time.deltaTime;
        if (valeur != derniereValeur || tempsDepuisEnvoi >= 0.25f) {
            OSCMessage message = new OSCMessage("/lumiere");
            message.AddValue(OSCValue.Int(valeur));
            oscTransmitter.Send(message);
            derniereValeur = valeur;
            tempsDepuisEnvoi = 0f;
        }
    }

    void TraiterBouton(OSCMessage message)
    {
        if (message.Values[0].IntValue == 1) {
            cadenas.Valider();
        }
    }

    void TraiterRotation(OSCMessage message)
    {
        int crans = message.Values[0].IntValue;
        cransAccumules = cransAccumules + crans;
        int deplacement = cransAccumules / 4;
        cransAccumules = cransAccumules % 4;
        cadenas.Tourner(deplacement);
    }
}

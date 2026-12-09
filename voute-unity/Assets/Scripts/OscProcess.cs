using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using extOSC;


public class OscProcess : MonoBehaviour

{
    public extOSC.OSCReceiver oscReceiver;
    public extOSC.OSCTransmitter oscTransmitter;
    public Game game;

    public float encoderDeltaMultiplier = 2.0f;
    public float encoderBoost = 0.1f;

    private bool prevWithinZone = false;

    void Start()
    {
        oscReceiver.Bind("/pot", PotRotateMessage);
        oscReceiver.Bind("/enc/rot", EncoderRotateMessage);
        oscReceiver.Bind("/enc/btn", EncoderButtonMessage);
        oscReceiver.Bind("/btn", ArcadeButtonMessage);
    }

    void Update()
    {
        var withinZone = game.IsWithinWinZone();

        if(withinZone != prevWithinZone){
            UnityEngine.Debug.Log(withinZone);
            if (withinZone) {
                var oscMessage = new OSCMessage("/btn/light"); 
                oscMessage.AddValue(OSCValue.Int(1));
                oscTransmitter.Send(oscMessage);
            } else {
                var oscMessage = new OSCMessage("/btn/light"); 
                oscMessage.AddValue(OSCValue.Int(0));
                oscTransmitter.Send(oscMessage);
            }
        }

        prevWithinZone = withinZone;
    }

    private bool ValidateMessage(OSCMessage message)
    {
        if (message.Values.Count != 1)
        {
            Debug.Log("Le message " + message.Address  + " n’a pas le bon nombre d’arguments");
            return false; // Quitte la fonction sans exécuter la suite
        }

        // Vérifiez que l’argument est du type attendu (`int` dans l’exemple) :
        if (message.Values[0].Type != OSCValueType.Int)
        {
            Debug.Log("Le premier argument du message " + message.Address  + "n’est pas un entier");
            return false; // Quitte la fonction sans exécuter la suite
        }

        return true;
    }

    void PotRotateMessage(OSCMessage message)
    {
        if(!ValidateMessage(message)) return;

        float angle = 360f * (message.Values[0].IntValue / 1023f);

        game.SetDial1Position(angle);
    }

    void EncoderRotateMessage(OSCMessage message)
    {
        if(!ValidateMessage(message)) return;

        float delta = message.Values[0].IntValue;

        game.SetDial2Position((game.GetDial2Position() + delta * encoderDeltaMultiplier) % 360f);
    }

    void EncoderButtonMessage(OSCMessage message)
    {
        if(!ValidateMessage(message)) return;

        int pressed = message.Values[0].IntValue;

        if(pressed == 1) {
            game.Boost(encoderBoost);
        };
    }

    void ArcadeButtonMessage(OSCMessage message)
    {
        if(!ValidateMessage(message)) return;

        game.WinCheck();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using extOSC;


public class OscProcess : MonoBehaviour

{
    public extOSC.OSCReceiver oscReceiver;
    public extOSC.OSCTransmitter oscTransmitter;
    public Game game;

    void Start()
    {
        oscReceiver.Bind("/but0", TraiterMessagebutton0);
        oscReceiver.Bind("/pot", TraiterPot);
    }

    // Update is called once per frame

    void TraiterMessagebutton0(OSCMessage message)
{
    // Validez qu’il y a bien le nombre attendu d’arguments (1 dans l’exemple) :
    if (message.Values.Count != 1)
    {
        Debug.Log("Le message " + message.Address  + " n'a pas le bon nombre d’arguments");
        return; // Quitte la fonction sans exécuter la suite
    }

    // Vérifiez que l’argument est du type attendu (`int` dans l’exemple) :
    if (message.Values[0].Type != OSCValueType.Int)
    {
        Debug.Log("Le premier argument du message " + message.Address  + "n'est pas un entier");
        return; // Quitte la fonction sans exécuter la suite
    }

    // Récupérer la valeur de l’argument :
    int valeur = message.Values[0].IntValue;

    // Deboguer
    Debug.Log("Reçu : " + message.Address + " " + valeur);

    // FAIRE DE QUOI AVEC LA VARIABLE VALEUR ICI !
    if ( valeur == 1 ) {

    } else {

    }

}

    void TraiterPot(OSCMessage message){
        float valeur = ((float)message.Values[0].IntValue) / 1024;


        Debug.Log(valeur);
    }

    void Update(){
        if ( game ) {
        var oscMessage = new OSCMessage("/lumiere"); 
        oscMessage.AddValue( OSCValue.Int(1) ); // Ajoute l’entier 1
        oscTransmitter.Send( oscMessage ); // Envoyer le message 
    } else {
        var oscMessage = new OSCMessage("/lumiere"); 
        oscMessage.AddValue( OSCValue.Int(0) ); // Ajoute l’entier 0
        oscTransmitter.Send( oscMessage ); // Envoyer le message 
    }
    }


}

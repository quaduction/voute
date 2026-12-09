#include <Arduino.h>
#include <Bounce2.h>
#include <Chrono.h>
#include <MicroOscSlip.h>
#include <M5_Encoder.h>

#define BUTTON PIN_A0
#define BUTTON_LED PIN_A1
#define POT PIN_A3

MicroOscSlip<128> osc(&Serial);

Bounce2::Button button;

Chrono potChrono;

M5_Encoder m5Encoder;

void setup()
{
    Serial.begin(115200);

    // button setup
    button.attach(BUTTON, INPUT_PULLUP);
    button.setPressedState(LOW);

    // LED setup (for button)
    pinMode(BUTTON_LED, OUTPUT);

    // pot setup
    pinMode(POT, INPUT);

    Wire.begin();
    m5Encoder.begin();
}

void loop() {
    osc.onOscMessageReceived(onOsc);
    button.update();
    m5Encoder.update();

    //
    // bouton
    //
    if (button.pressed()) osc.sendInt("/btn", 1);
    if (button.released()) osc.sendInt("/btn", 0);


    //
    // potentiomètre
    //
    if (potChrono.hasPassed(20)) {
        potChrono.restart();

        int valeur = analogRead(POT); // 1024 values

        osc.sendInt("/pot", valeur);
    }

    //
    // encodeur
    //
    int delta = m5Encoder.getEncoderChange();
    if (delta != 0) {
        osc.sendInt("/enc/rot", delta);
    }

    if(m5Encoder.wasPressed() || m5Encoder.wasReleased()) {
        osc.sendInt("/enc/btn", m5Encoder.getButtonState());
    }
}

void onOsc(MicroOscMessage & message) {
    if (!message.checkOscAddressAndTypeTags("/btn/light", "i")) return;

    int value = message.nextAsInt();

    digitalWrite(BUTTON_LED, value);
}

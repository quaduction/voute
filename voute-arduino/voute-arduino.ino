#include <Arduino.h>
#include <Bounce2.h>
#include <Chrono.h>
#include <MicroOscSlip.h>
#include <M5_Encoder.h>

MicroOscSlip<128> osc(&Serial);

M5_Encoder m5Encoder;

void setup()
{
    Serial.begin(115200);

    Wire.begin();
    m5Encoder.begin();
}

void loop() {
    m5Encoder.update();

    int delta = m5Encoder.getEncoderChange();
    if (delta != 0) {
        osc.sendInt("/enc/rot", delta);
    }

    if(m5Encoder.wasPressed() || m5Encoder.wasReleased()) {
        osc.sendInt("/enc/btn", m5Encoder.getButtonState());
    }
}

void onOsc(MicroOscMessage & message) {
    if (!message.checkOscAddressAndTypeTags("/lumiere", "i")) return;

    int value = message.nextAsInt();

    digitalWrite(3, value);
}

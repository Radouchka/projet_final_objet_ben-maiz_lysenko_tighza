#include <Arduino.h>
#include <M5_Encoder.h>
#include <MicroOscSlip.h>
#include <Bounce2.h>
#include <Chrono.h>

const int BROCHE_BOUTON  = 2;
const int BROCHE_DEL = 3;
const int BROCHE_DEL_VERTE = 9;
const int BROCHE_PHOTO = A3;
M5_Encoder monEncodeur;

MicroOscSlip<128> monOsc(&Serial);

Bounce2::Button bouton;

Chrono chronoPhoto;
Chrono chronoDelVerte;

void traiterMessageOsc(MicroOscMessage &message)
{
    if (message.checkOscAddressAndTypeTags( "/ready", "i")) {
        int valeur = message.nextAsInt();
        digitalWrite(BROCHE_PHOTO, valeur);
    }

    if (message.checkOscAddressAndTypeTags("/lumiere", "i")) {
        int valeur = message.nextAsInt();
        digitalWrite(BROCHE_DEL_VERTE, valeur == 1);
        chronoDelVerte.restart();
    }
}


void setup() {
    Wire.begin();
    monEncodeur.begin();
    pinMode(BROCHE_DEL, OUTPUT);
    pinMode(BROCHE_DEL_VERTE, OUTPUT);
    digitalWrite(BROCHE_DEL_VERTE, LOW);

    Serial.begin(115200);

    bouton.attach(BROCHE_BOUTON, INPUT_PULLUP);
    bouton.setPressedState(LOW);
}

void loop() {
    monOsc.onOscMessageReceived(traiterMessageOsc);
    bouton.update();
    digitalWrite(BROCHE_DEL, bouton.isPressed());
    monEncodeur.update();
    int changementEncodeur = monEncodeur.getEncoderChange();

    if (changementEncodeur != 0) {
        monOsc.sendInt("/enc/rot", changementEncodeur);
    }

    if (bouton.pressed()) {
        monOsc.sendInt("/verify", 1);
    }
    if (chronoPhoto.hasPassed(25)) {
        chronoPhoto.restart();
        int valeur = analogRead(BROCHE_PHOTO);
        monOsc.sendInt("/roll", valeur);
    }

    if (chronoDelVerte.hasPassed(1000)) {
        digitalWrite(BROCHE_DEL_VERTE, LOW);
    }
}

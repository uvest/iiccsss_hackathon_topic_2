int motorPin = -1; //variable to store the pin index that motor is connected to

// setup is called when you first launch the code
void setup() {
  Serial.begin(9600);
}

// <summary>
/// The loop function runs over and over again forever.
/// It listens for incoming serial data and controls the motor based on received commands.
/// </summary>
void loop() {
  // Check if data is available to read from the serial port
  if (Serial.available() > 0) {

    // read the data from serial port. Serial.read() read 1 Byte of information
    int command = Serial.read();

    // if command is a number means it is a pin index
    if (isdigit(command)){
        // converts char into int
        motorPin = command - '0';

        // Set the motor pin as an output
        pinMode(motorPin, OUTPUT);
    }

    // 's' turns motor on
    if (command == 's'){
      digitalWrite(motorPin, HIGH);
    }

    // 'e' turns motor off
    if (command == 'e'){
      digitalWrite(motorPin, LOW);
    }
    
  }
}
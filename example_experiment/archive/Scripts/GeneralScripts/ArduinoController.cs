using System;
using System.IO.Ports;
using UnityEngine;
/// <summary>
/// Class for working with Arduino boards. This class is designed to send commands, received from user input in Unity, via Serial Port
/// that is connected to the Arduino board. The Arduino board handles the command logic based on the sketch uploaded to the board. 
/// (The sketch can be found in the same repository)
/// 
/// This particular implementation is for controlling the motor that is connected to the board. It allows you to send commands to
/// start or stop the motor using key presses ('S' to start, 'E' to stop). The pin number to which the motor is connected can be defined
/// in Unity, and this value is passed to the Arduino.
/// </summary>
public class ArduinoController : MonoBehaviour
{
    SerialPort serialPort;

    /// <summary>
    /// The digital pin number on the Arduino to which the motor is connected. Works only on the pins from 2 to 9
    /// </summary>
    const int pinNumber = 3;

    /// <summary>
    /// This method is called when the script instance is being loaded.
    /// It initializes the serial connection to the Arduino and sends the pin number.
    /// </summary>
    private void Start()
    {
        string portName = "COM4"; // Specify the correct COM port
        int baudRate = 9600; // Set the baud rate (if changed, change in Arduino sketch accodringly)

        // Create and open the serial port connection
        serialPort = new SerialPort(portName, baudRate);
        serialPort.Open();

        //send the pin number to Arduino
        serialPort.WriteLine(pinNumber.ToString());
    }

    /// <summary>
    /// Update is called once per frame.
    /// Press 's' to activate the motor, press 'e' to turn it off.
    /// </summary>
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            serialPort.WriteLine("s");
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            serialPort.WriteLine("e");
        }
    }

}
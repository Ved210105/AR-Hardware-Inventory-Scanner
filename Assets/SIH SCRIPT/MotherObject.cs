using UnityEngine;
using TMPro; // Importing TextMeshPro namespace

public class MotherObject : MonoBehaviour
{
    // Quantities for each category
    public static int communicationDevices = 0;
    public static int weapons = 0;
    public static int vehicles = 0;

    // TMP Text elements for displaying the quantities
    public TMP_Text communicationText;
    public TMP_Text weaponText;
    public TMP_Text vehicleText;

    void Start()
    {
        // Initialize the GUI
        UpdateGUI();
    }

    // Method to update the UI with the current quantities
    public void UpdateGUI()
    {
        communicationText.text = "Communication Devices: " + communicationDevices;
        weaponText.text = "Weapons: " + weapons;
        vehicleText.text = "Vehicles: " + vehicles;
    }

    // Increment function for communication devices
    public void IncrementCommunicationDevices(int amount)
    {
        communicationDevices += amount;
        UpdateGUI();
    }

    // Increment function for weapons
    public void IncrementWeapons(int amount)
    {
        weapons += amount;
        UpdateGUI();
    }

    // Increment function for vehicles
    public void IncrementVehicles(int amount)
    {
        vehicles += amount;
        UpdateGUI();
    }
}

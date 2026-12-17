using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO; // Include this for file handling

public class LoginManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField loginField;
    [SerializeField] private TMP_InputField passwordField;
    [SerializeField] private Button submitLoginButton;

    [SerializeField] private TMP_InputField newLoginField;
    [SerializeField] private TMP_InputField newPasswordField;
    [SerializeField] private Button newSubmitLoginButton;

    [SerializeField] private Button registerButton;

    [SerializeField] private TextAsset filetoread;

    public GameObject newLoginPanel;
    public GameObject justLoginPanel;

    private string loginFilePath;

    private void Start()
    {
        // Set the file path for storing login details
        loginFilePath = Path.Combine(Application.persistentDataPath, "loginDetails.txt");

        // Add listeners to buttons
        submitLoginButton.onClick.AddListener(HandleLogin);
        newSubmitLoginButton.onClick.AddListener(HandleNewLogin);
        registerButton.onClick.AddListener(OpenRegisterPanel);

        // Initialize UI
        newLoginPanel.SetActive(false);
        justLoginPanel.SetActive(true);

        // Initialize the login file if it doesn't exist
        if (!File.Exists(loginFilePath))
        {
            File.WriteAllText(loginFilePath, filetoread.text);
        }
    }

    private void HandleLogin()
    {
        string login = loginField.text;
        string password = passwordField.text;

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            Debug.Log("Please enter both username and password.");
            return;
        }

        if (VerifyLoginDetails(login, password))
        {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); 
        }
        else
        {
            Debug.Log("Login failed. Incorrect username or password.");
        }
    }

    private void HandleNewLogin()
    {
        string newLogin = newLoginField.text;
        string newPassword = newPasswordField.text;

        if (string.IsNullOrEmpty(newLogin) || string.IsNullOrEmpty(newPassword))
        {
            Debug.Log("Please enter valid username and password.");
            return;
        }

        SaveNewLoginDetails(newLogin, newPassword);
        justLoginPanel.SetActive(true);
        newLoginPanel.SetActive(false);
    }

    private void OpenRegisterPanel()
    {
        newLoginPanel.SetActive(true);
        justLoginPanel.SetActive(false);
    }

    private bool VerifyLoginDetails(string login, string password)
    {
        if (File.Exists(loginFilePath))
        {
            string[] loginDetails = File.ReadAllLines(loginFilePath);
            foreach (string detail in loginDetails)
            {
                string[] parts = detail.Split(',');
                if (parts.Length == 2)
                {
                    if (parts[0].Trim() == login && parts[1].Trim() == password)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void SaveNewLoginDetails(string login, string password)
    {
        using (StreamWriter sw = new StreamWriter(loginFilePath, true))
        {
            sw.WriteLine($"{login},{password}");
        }
    }
}

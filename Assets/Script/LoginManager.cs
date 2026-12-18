using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.IO; // Include this for file handling
using System.Security.Cryptography;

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

        // Initialize the login file if it doesn't exist (no accounts are shipped with the app)
        if (!File.Exists(loginFilePath))
        {
            File.WriteAllText(loginFilePath, filetoread != null ? filetoread.text : string.Empty);
        }

        MigratePlainTextEntries();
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

    // Stored format, one account per line: login,base64(salt),base64(PBKDF2-SHA256 hash)
    private const int SaltBytes = 16;
    private const int HashBytes = 32;
    private const int Iterations = 100000;

    private bool VerifyLoginDetails(string login, string password)
    {
        if (!File.Exists(loginFilePath)) return false;

        foreach (string detail in File.ReadAllLines(loginFilePath))
        {
            string[] parts = detail.Split(',');
            if (parts.Length != 3 || parts[0].Trim() != login) continue;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[1].Trim());
                byte[] expected = Convert.FromBase64String(parts[2].Trim());
                return FixedTimeEquals(Hash(password, salt), expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }
        return false;
    }

    private void SaveNewLoginDetails(string login, string password)
    {
        if (login.Contains(","))
        {
            Debug.Log("Usernames cannot contain commas.");
            return;
        }
        if (UserExists(login))
        {
            Debug.Log("That username is already registered.");
            return;
        }

        File.AppendAllText(loginFilePath, Entry(login, password) + Environment.NewLine);
    }

    private bool UserExists(string login)
    {
        if (!File.Exists(loginFilePath)) return false;
        foreach (string detail in File.ReadAllLines(loginFilePath))
        {
            if (detail.Split(',')[0].Trim() == login) return true;
        }
        return false;
    }

    // Older installs stored "login,password" in plain text: rewrite those lines as salted hashes.
    private void MigratePlainTextEntries()
    {
        string[] lines = File.ReadAllLines(loginFilePath);
        bool changed = false;
        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(',');
            if (parts.Length == 2)
            {
                lines[i] = Entry(parts[0].Trim(), parts[1].Trim());
                changed = true;
            }
        }
        if (changed) File.WriteAllLines(loginFilePath, lines);
    }

    private static string Entry(string login, string password)
    {
        byte[] salt = new byte[SaltBytes];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
        return $"{login},{Convert.ToBase64String(salt)},{Convert.ToBase64String(Hash(password, salt))}";
    }

    private static byte[] Hash(string password, byte[] salt)
    {
        using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
        {
            return kdf.GetBytes(HashBytes);
        }
    }

    private static bool FixedTimeEquals(byte[] a, byte[] b)
    {
        if (a.Length != b.Length) return false;
        int diff = 0;
        for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
        return diff == 0;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;

public class FirebaseImageUpdater : MonoBehaviour
{
    private DatabaseReference databaseReference;

    [SerializeField] private string trackedImageName; // Name of the tracked image (set from Inspector)
    [SerializeField] private int quantity;           // Quantity to set for the tracked image (set from Inspector)

    void Start()
    {
        // Initialize Firebase Database reference
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
                Debug.Log("Firebase initialized successfully.");
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + task.Result);
            }
        });
    }

    public void UpdateTrackedImageName()
    {
        if (string.IsNullOrEmpty(trackedImageName))
        {
            Debug.LogError("Tracked image name is null or empty.");
            return;
        }

        databaseReference.Child("TrackedImages").Child("categories").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError("Error reading data: " + task.Exception);
                return;
            }

            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                List<object> categories = new List<object>();
                bool nameFound = false;

                // Parse existing data
                if (snapshot.Exists)
                {
                    foreach (DataSnapshot child in snapshot.Children)
                    {
                        var category = child.Value as Dictionary<string, object>;
                        if (category != null)
                        {
                            if (category.ContainsKey("name") && category["name"].ToString() == trackedImageName)
                            {
                                // Update quantity if name matches
                                nameFound = true;
                                int currentQty = int.Parse(category["qty"].ToString());
                                category["qty"] = currentQty + quantity;
                            }
                            categories.Add(category);
                        }
                    }
                }

                // Add new entry if name not found
                if (!nameFound)
                {
                    categories.Add(new Dictionary<string, object>
                    {
                        { "name", trackedImageName },
                        { "qty", quantity }
                    });
                }

                // Write back updated data
                var jsonData = new Dictionary<string, object> { { "categories", categories } };
                databaseReference.Child("TrackedImages").SetValueAsync(jsonData).ContinueWithOnMainThread(writeTask =>
                {
                    if (writeTask.IsCompleted)
                    {
                        Debug.Log("Tracked image name and quantity updated successfully in Firebase.");
                    }
                    else
                    {
                        Debug.LogError("Failed to update tracked image data: " + writeTask.Exception);
                    }
                });
            }
        });
    }
}

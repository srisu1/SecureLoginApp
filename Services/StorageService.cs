using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SecureLoginApp.Models;

namespace SecureLoginApp.Services {
  public class StorageService {
    private const string filepath = "users.json";

    // Load users from file
    public List<User> LoadUsers() {
      if (!File.Exists(filepath)) {
        return new List<User>(); // Return empty list if file doesn't exist
      }

      try {
        string json = File.ReadAllText(filepath);


        // Deserialize the list of users

        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
      } catch (Exception ex) {
        Console.WriteLine($"Error loading users: {ex.Message}");
        return new List<User>();
      }
    }

    // Save users to file
    public void SaveUsers(List<User> users) {
      try {

        // Serialize the list of users to JSON
        string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filepath, json);
      } catch (Exception ex) {
        Console.WriteLine($"Error saving users: {ex.Message}");
      }
    }
  }
}

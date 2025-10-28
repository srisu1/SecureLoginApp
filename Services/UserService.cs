using System;
using System.Collections.Generic;
using SecureLoginApp.Models;

namespace SecureLoginApp.Services {

  public class UserService {

    private List<User> users;
    private StorageService storage;

    public UserService() {
      storage = new StorageService();
      users = storage.LoadUsers(); // Load users from file
    }

    public List<User> GetAllUsers() {
      return users;
    }

    public void AddUser(User user) {
      users.Add(user);
      SaveUsers(); // Save immediately
    }

    public void SaveUsers() {
      storage.SaveUsers(users); // Save current list to JSON
    }

    public User? GetUserByUsername(string username) {
      foreach (var user in users) {
        if (user.username.Equals(username, StringComparison.OrdinalIgnoreCase)) {
          return user;
        }
      }
      return null;
    }

    public void UpdateUsers() {
      storage.SaveUsers(users); // Saves list from here to JSON
    }
  }
}

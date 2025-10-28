using System;

namespace SecureLoginApp.Models{
   public class AdminUser: User{

    public AdminUser(string userName, string Password):base (username, password){


    }

    public override void ShowDashboard(){

      Console.WriteLine($"Welcome Admin, {username}");
    }
   }
}
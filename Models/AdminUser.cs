using System;
using System.Collections.Generic;


namespace SecureLoginApp.Models{
   public class AdminUser: User{

    public AdminUser(string userName, string Password):base (userName, Password){


    }

    public void ShowDashboard(List <User> allUsers){

      Console.WriteLine($"Welcome Admin, {username}");
      Console.WriteLine($"You can view the users.");
      Console.WriteLine("------------USER LIST----------");

      foreach(var user in allUsers){

        string type;

        if(user is AdminUser){
          type="Admin";
        }else{
          type="Regular";
        }

        Console.WriteLine($"- {user.username} ({type}) Locked: {user.islocked}");

      }
    }

    public override void ShowDashboard(){

      Console.WriteLine($"Welcome Admin, {username}");

    }
   }
}
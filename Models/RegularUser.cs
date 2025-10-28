using System;

namespace SecureLoginApp.Models{

  public class RegularUser: User{

    public RegularUser(string userName, string Password): base(userName,Password){


    }
    public override void ShowDashboard(){

      Console.WriteLine($"Welcome {username}");
      Console.WriteLine("You can view your profile");
      Console.WriteLine($"- Username: {username}");
      Console.WriteLine($"- Account Locked: {islocked}");
      Console.WriteLine($"- Failed Login Attempts: {failedattempts}");
    }

  
  }
}
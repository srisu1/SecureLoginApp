using System;

namespace SecureLoginApp.Models{

  public abstract class User{

    public string username{get;set;}
    public string password{get;set;}
    public bool islocked{get;set;}
    public int failedattempts{get;set;}


    public User(string userName, string Password){

      username=userName;
      password=Password;
      islocked=false;
      failedattempts=0;



    }

    public abstract void ShowDashboard();


  }
}
namespace OOP_Assignment_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01

            #region Q1
            // What is the main role of an interface in C#?
            // Chosen Answer → b) It provides a blueprint for classes
            #endregion

            #region Q2
            // Which option is NOT a valid access modifier for interface members?
            // Chosen Answer → a) private
            #endregion

            #region Q3
            // Can an interface include fields in C#?
            // Chosen Answer → b) No, fields aren't allowed
            #endregion

            #region Q4
            // Is interface inheritance allowed in C#?
            // Chosen Answer → b) Yes, and multiple inheritance is supported
            #endregion

            #region Q5
            // Which symbol/keyword is used by a class to implement an interface?
            // Chosen Answer → d) implements  (Correct one is ':')
            #endregion

            #region Q6
            // Can interfaces contain static methods in C#?
            // Chosen Answer → a) Yes
            #endregion

            #region Q7
            // Are access modifiers allowed for interface members?
            // Chosen Answer → b) No, members are automatically public
            #endregion

            #region Q8
            // What is the purpose of explicit interface implementation?
            // Chosen Answer → b) It helps separate class members from interface ones
            #endregion

            #region Q9
            // Can an interface have a constructor?
            // Chosen Answer → b) No, constructors aren't allowed
            #endregion

            #region Q10
            // How does a class implement more than one interface?
            // Chosen Answer → c) Separate interfaces with commas
            #endregion

            #endregion  // End Part 01


            #region Part02

            #region Q1
            // Example Usage:
            // var circleObj = new Circle(5);
            // circleObj.DisplayShapeInfo();
            //
            // var rectObj = new Rectangle(6, 3);
            // rectObj.DisplayShapeInfo();
            #endregion


            #region Q2
            // Example Authentication Check:
            // IAuthenticationService auth = new BasicAuthenticationService();
            //
            // Console.WriteLine(auth.AuthenticateUser("reem", "123456")
            //     ? "Login Successful!" 
            //     : "Login Failed");
            //
            // Console.WriteLine(auth.AuthorizeUser("reem", Role.Admin)
            //     ? "Access Granted" 
            //     : "Access Denied");
            #endregion


            #region Q3

            var emailService = new EmailNotificationService();
            emailService.SendNotification("Salma@gmail.com", "Hello, salma!");

            var smsService = new SmsNotificationService();
            smsService.SendNotification("0102486555", "Please call me.");

            var pushService = new PushNotificationService();
            pushService.SendNotification("salma", "You have a new Instagram alert");

            #endregion

            #endregion

        }
    }
}

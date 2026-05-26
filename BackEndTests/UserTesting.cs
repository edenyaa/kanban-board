using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace BackEndTests
{
    internal class UserTesting
    {
        
        private string email = "tttt@walla.co.il";
        private string email_Second = "TTTT@walla.co.il";
        private string wrongEmail = "2222";
        private string password = "Aa12352";
        private string passwordWrong = "A12352";
        private UserService us;
        public UserTesting(ServiceFactory sv)
        {
           us = sv.US;
        }
        public void DeleteAll()
        {
            us.DeleteData();
        }
        public void  Register()
        {
            string res = us.Register(email, password);
            us.Logout(email);
        }
        public void TestRegister()
        {
            string res = us.Register(email, password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "Register_SU: Passed" : "Register_SU: Failed");
        }
        public void TestRegister_failUserEmpty()
        {
            string res = us.Register("", password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failUserEmpty: Passed" : "TestRegister_failUserEmpty: Failed");
        }
        public void TestRegister_failPasswordEmpty()
        {
            string res = us.Register(email, "");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failPasswordEmpty: Passed" : "TestRegister_failPasswordEmpty: Failed");
        }
        public void TestRegister_failPasswordLength()
        {
            string res = us.Register(email, "Aa123");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failPasswordLength: Passed" : "TestRegister_failPasswordLength: Failed");
        }
        public void TestRegister_failPasswordNoCapital()
        {
            string res = us.Register(email, "a1234567");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failPasswordNoCapital: Passed" : "TestRegister_failPasswordNoCapital: Failed");
        }
        public void TestRegister_failPasswordNoSmall()
        {
            string res = us.Register(email, "A1234567");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failPasswordNoSmall: Passed" : "TestRegister_failPasswordNoSmall: Failed");
        }
        public void TestRegister_failPasswordNoDigit()
        {
            string res = us.Register(email, "AaAaAaAa");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failPasswordNoDigit: Passed" : "TestRegister_failPasswordNoDigit: Failed");
        }
        public void TestRegister_failNotEmail()
        {
            string res = us.Register(wrongEmail, password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failNotEmail: Passed" : "TestRegister_failNotEmail: Failed");
        }
        public void TestRegister_failNotEmail2()
        {
            string res = us.Register(wrongEmail+".", password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failNotEmail2: Passed" : "TestRegister_failNotEmail2: Failed");
        }
        public void TestRegister_failNotEmail3()
        {
            string res = us.Register(wrongEmail + "@", password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_failNotEmail3: Passed" : "TestRegister_failNotEmail3: Failed");
        }
        public void TestRegister_fail_SameEmailDifferentCaps()
        {
            Register();
            string res = us.Register(email_Second, password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister_fail_SameEmailDifferentCaps: Passed" : "TestRegister_fail_SameEmailDifferentCaps: Failed");
        }
            public void TestRegister2()
        {
            string res = us.Register(email, password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestRegister2: Passed" : "TestRegister2: Failed");
        }
        public void TestLogin()
        {
            Register();
            string res = us.Login(email, password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "Login_SU: Passed" : "Login_SU: Failed");
        }
        public void TestLogin_failEmail()
        {
            Register();
            string res = us.Login(wrongEmail, password);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestLogin_failEmail: Passed" : "TestLogin_failEmail: Failed");
        }
        public void TestLogin_failPassword()
        {
            Register();
            string res = us.Login(email, passwordWrong);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestLogin_failPassword: Passed" : "TestLogin_failPassword: Failed");
        }

        public void TestLogin_failAllReadyLogged()
        {
            Register();
            us.Logout(email);
            string res = us.Logout(email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "TestLogin_failAllReadyLogged: Passed" : "TestLogin_failAllReadyLogged: Failed");

        }
        public void TestLogout()
        {
            Register();
            us.Login(email, password);
            string res = us.Logout(email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "Logout_SU: Passed" : "Logout_SU: Failed");
        }

        public void RunAllTests()
        {
            Console.WriteLine("--------------------------User Testing:--------------------------------");
            DeleteAll();
            TestRegister();
            TestRegister_failUserEmpty();
            TestRegister_failPasswordEmpty();
            TestRegister_failPasswordLength();
            TestRegister_failPasswordNoCapital();
            TestRegister_failPasswordNoSmall();
            TestRegister_failPasswordNoDigit();
            TestRegister_failNotEmail();
            TestRegister_failNotEmail2();
            TestRegister_failNotEmail3();
            TestRegister_fail_SameEmailDifferentCaps();
            TestRegister2();
            TestLogin();
            TestLogin_failEmail();
            TestLogin_failPassword();
            TestLogin_failAllReadyLogged();
            TestLogout();



        }
        
        
       
    }
}

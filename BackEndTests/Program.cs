// See https://aka.ms/new-console-template for more information

using BackEndTests;
using IntroSE.Kanban.Backend.ServiceLayer;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.DataLayer.Controllers;



namespace BackEndTests
{
    class Program
    {
        static void Main(string[] args)

        {
            GradingService gs = new GradingService();
            gs.DeleteData();


        }
    }
}





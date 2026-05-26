using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.ServiceLayer
{

    public class Response
    {
        public object ReturnValue { get; set; }
        public string ErrorMessage { get; set; }


        //Fields
        //private readonly string _message;
        //private readonly object _value;

        //Constructor
        public Response(string message)
        {
            ErrorMessage = message;
        }

        public Response(object value)
        {
            this.ReturnValue = value;
        }

        public Response(string message, object value)
        {
            ErrorMessage = message;
            this.ReturnValue = value;
        }

        // make empty response
        public Response()
        {
        }
    }
}



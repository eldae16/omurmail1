using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mail.UsersClasses
{
    internal class InfoGmail : InfoEmail
    {
        public InfoGmail(StringPair emailAdressTo, string subject, string body) : base(emailAdressTo, subject, body) 
        {
            SmtpClientAdress = "smtp.gmail.com";
            EmailAdressFrom = new StringPair("eomuraliev06@gmail.com", "Омуралиев Э.Б");
            EmailPassword = "password";
            Port = 587;
        }
    }
}

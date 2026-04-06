using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mail.UsersClasses
{
    public class InfoMailRu : InfoEmail
    {
        public InfoMailRu(StringPair emailAdressTo, string subject, string body) : base(emailAdressTo, subject, body) 
        {
            SmtpClientAdress = "smtp.mail.ru";
            EmailAdressFrom = new StringPair("eomuraliev06@mail.ru", "Омуралиев Э.Б.");
            EmailPassword = "djskf232uheaoifushoias";
            Port = -1;
        }
    }
}

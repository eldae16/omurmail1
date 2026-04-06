using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mail.UsersClasses
{
    public abstract class InfoEmail
    {
        private string _smtpClientAdress;
        private StringPair _emailAdressFrom;
        private string _emailPassword;
        private StringPair _emailAdressTo;
        private string _subject;
        private string _body;
        private int _port;

        public string SmtpClientAdress
        {
            get { return _smtpClientAdress; }
            set { _smtpClientAdress = string.IsNullOrWhiteSpace(value) ? throw new ArgumentNullException(nameof(_smtpClientAdress)) : value; }
        }

        public StringPair EmailAdressFrom
        {
            get { return _emailAdressFrom; }
            set { _emailAdressFrom = value ?? throw new ArgumentNullException(nameof(_emailAdressFrom)); }
        }

        public string EmailPassword
        {
            get { return _emailPassword; }
            set { _emailPassword = string.IsNullOrWhiteSpace(value) ? throw new ArgumentNullException(nameof(_emailPassword)) : value; }
        }

        public StringPair EmailAdressTo
        {
            get { return _emailAdressTo; }
            set { _emailAdressFrom = value ?? throw new ArgumentNullException(nameof(_emailAdressTo)); }
        }

        public string Subject
        {
            get { return _subject; }
            set { _subject = string.IsNullOrWhiteSpace(value) ? throw new ArgumentNullException(nameof(_subject)) : value; }
        }

        public string Body
        {
            get { return _body; }
            set { _body = string.IsNullOrWhiteSpace(value) ? throw new ArgumentNullException(nameof(_body)) : value; }
        }

        public int Port
        {
            get { return _port; }
            set { _port = value; }
        }

        protected InfoEmail (StringPair emailAdressTo, string subject, string body)
        {
            EmailAdressTo = emailAdressTo;
            Subject = subject;
            Body = body;
        }
    }
}

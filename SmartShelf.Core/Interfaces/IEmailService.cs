using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Interfaces
{
    public interface IEmailService
    {
        Task SendMail(string to, string subject, string body);
    }
}

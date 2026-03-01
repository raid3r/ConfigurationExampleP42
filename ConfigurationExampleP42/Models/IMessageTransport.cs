using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationExampleP42.Models;

public interface IMessageTransport
{
    void SendMessage(string message);
}

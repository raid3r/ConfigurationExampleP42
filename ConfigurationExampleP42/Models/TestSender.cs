using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationExampleP42.Models;

public class TestSender
{

    private readonly IMessageTransport _transport;

    public TestSender(IMessageTransport transport)
    {
        _transport = transport;
    }

    public void SendMessage(string message)
    {
        _transport.SendMessage(message);
    }

}

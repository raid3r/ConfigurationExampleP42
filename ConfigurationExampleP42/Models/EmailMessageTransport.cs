using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationExampleP42.Models;

public class EmailMessageTransport: IMessageTransport
{
    public EmailMessageTransport(IOptions<EmailMessageTransportSettings> options)
    {
        Server = options.Value.Server;
        Port = options.Value.Port;
    }

    public string Server { get; set; }
    public string Port { get; set; }


    public void SendMessage(string message)
    {
        Console.WriteLine($"By Email: {message} with Server: {Server}, Port: {Port}");
    }
}

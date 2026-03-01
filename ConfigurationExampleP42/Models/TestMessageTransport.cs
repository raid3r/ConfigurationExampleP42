using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationExampleP42.Models;

public class TestMessageTransport: IMessageTransport
{
    public TestMessageTransport(IOptions<TestMessageTransportSettings> options)
    {
        ApiKey = options.Value.ApiKey;
        Login = options.Value.Login;
        Password = options.Value.Password;
    }

    public string ApiKey { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }


    public void SendMessage(string message)
    {
        Console.WriteLine($"Transporting message: {message} with API Key: {ApiKey}, Login: {Login}, Password: {Password}");
    }
}

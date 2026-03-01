using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationExampleP42.Models;

public class MyApp
{
    private readonly TestSender _sender;
    public MyApp(TestSender sender)
    {
        _sender = sender;
    }

    public void Run()
    {
        _sender.SendMessage("Hello, World!");
    }

}

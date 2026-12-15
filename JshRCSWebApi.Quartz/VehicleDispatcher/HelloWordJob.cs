using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Quartz.VehicleDispatcher
{
    public class HelloWordJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine("Hello World!");
            await Task.CompletedTask;
        }
    }
}

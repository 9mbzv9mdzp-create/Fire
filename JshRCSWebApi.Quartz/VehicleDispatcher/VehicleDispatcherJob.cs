using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Quartz.VehicleDispatcher
{
    //[DisallowConcurrentExecution]
    /*public class VehicleDispatcherJob : IJob
    {
       *//* private readonly IHubContext<ChatHub> _hubContext;

        public VehicleDispatcherJob(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine("开始....");
            await _hubContext.Clients.All.SendAsync("ReceiveMessage", "系统通知", $"最新消息{DateTime.Now}");
        }*//*
    }*/
}

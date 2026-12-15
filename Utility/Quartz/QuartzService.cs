using JshRCSWebApi.Quartz.VehicleDispatcher;

namespace JshRCSWebApi.API.Utility.Quartz
{
    public static class QuartzService
    {
        public static readonly string VehicleDispatcherJob = SysConfig.Params.Quartz.VehicleDispatcherJob;
        public static void AddServiceQuartz(this IServiceCollection services)
        {
            // Add the required Quartz.NET services
            services.AddQuartz(q =>
            {
                //表示载体
                // Use a Scoped container to create jobs. I'll touch on this later
                //UseMicrosoftDependencyInjectionScopedJobFactory 旧版本使用
                q.UseMicrosoftDependencyInjectionJobFactory();

                //AddJob表示新增作业
                // Create a "key" for the job
                // var jobKey = new JobKey("HelloWorldJob");
                // Register the job with the DI container
                //用于标识执行作业
              //  q.AddJob<VehicleDispatcherJob>(opts => opts.WithIdentity(new JobKey("VehicleDispatcherJob")));

               // q.AddJob<HelloWordJob>(opts => opts.WithIdentity(new JobKey("HelloWorld")));

                /*q.AddTrigger(opts => opts
                    .ForJob("VehicleDispatcherJob") // link to the HelloWorldJob
                    .WithPriority(1)
                    .WithIdentity("VehicleDispatcherJob-trigger") // 为触发器指定唯一名称
                    .WithCronSchedule(VehicleDispatcherJob));*/

                //q.AddTrigger(opts => opts
                //   .ForJob("HelloWorld") // link to the HelloWorldJob
                //   .WithPriority(1)
                //   .WithIdentity("HelloWorld-trigger") // 为触发器指定唯一名称
                //   .WithCronSchedule("*/1 * * * * ?"));
            });
            //添加托管服务 Quartz.NET
            // Add the Quartz.NET hosted service
            services.AddQuartzHostedService(
                q => q.WaitForJobsToComplete = true);

        }
    }
}

using JshRCSWebApi.Service;
using JshRCSWebApi.Service.DeviceInfo;
using JshRCSWebApi.ServiceImpl;
using JshRCSWebApi.ServiceImpl.DeviceInfoManage;

namespace JshRCSWebApi.API.Utility.SqlSugar
{
    public static class ConfigRepository
    {
        public static void AddConfigureServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(Repository<>));

            services.AddScoped<BaseService, BaseServiceImpl>();

            services.AddScoped<DeviceService, DeviceInfoImpl>();

        }
    }
}

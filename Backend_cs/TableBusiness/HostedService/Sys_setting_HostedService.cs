using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// Sys_setting启动执行过程
/// </summary>
internal sealed class Sys_setting_HostedService : IHostedService
{
    private readonly IServiceProvider _root;
    public Sys_setting_HostedService(IServiceProvider root)
    {
        _root = root;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            try
            {
                using var scope = _root.CreateScope();
                var biz = scope.ServiceProvider
                  .GetRequiredService<ISys_setting_Business>();

                var datas = biz.GetAll();
                SysSettingConfig.Refresh(datas);
            }
            catch (Exception ex)
            {
                FunConsole.Log(ex.ToString(), ConsoleColor.DarkRed);
            }
        });
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

}

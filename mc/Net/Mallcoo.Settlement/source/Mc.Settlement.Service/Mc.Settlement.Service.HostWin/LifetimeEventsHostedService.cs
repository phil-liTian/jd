using Mc.Settlement.Business;
using Mc.Settlement.Service.MQSubscribe;
using Mc.Settlement.Service.TaskService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Settlement.Service.HostWin
{
    internal class LifetimeEventsHostedService : IHostedService
    {
        private readonly ILogger _logger;
        private readonly IApplicationLifetime _appLifetime;
        private readonly IServiceCollection _service;
        //private readonly IHttpClientFactory _clientFactory;
        public LifetimeEventsHostedService(
            ILogger<LifetimeEventsHostedService> logger,
            IApplicationLifetime appLifetime, IServiceCollection service)
        {
            _logger = logger;
            _appLifetime = appLifetime;
            _service = service;
            //_clientFactory = clientFactory;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("start");
            _appLifetime.ApplicationStarted.Register(OnStarted);
            _appLifetime.ApplicationStopping.Register(OnStopping);
            _appLifetime.ApplicationStopped.Register(OnStopped);
            //初始化
            IServiceProvider serviceProvider = _service.BuildServiceProvider();
            //rabbitmq 消费者
            var businessUseSub = serviceProvider.GetService<BusinessUseSub>();
            businessUseSub.Sub();

            //ons 消费者
            //var onshlper = serviceProvider.GetService<ONSHelper>();
            //onshlper.IniteConsume();
            var onshlper = serviceProvider.GetService<CheckTransactionHandler>();
            onshlper.Run();

            //ons普通队列
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        private void OnStarted()
        {
            _logger.LogInformation("OnStarted has been called.");
            /*
            //开启对settlemetn.service站点的心跳
            System.Threading.Thread thread = new Thread(() =>
            {
                do
                {
                    try
                    {
                        var client = _clientFactory.CreateClient("setttlement.service");
                        var str = client.GetAsync("test/invoke").Result.Content.ReadAsStringAsync().Result;
                        _logger.LogInformation(str);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.Message);
                    }
                    System.Threading.Thread.Sleep(5000);
                } while (true);
            });
            thread.IsBackground = true;
            thread.Start();
            */
            // Perform post-startup activities here
        }

        private void OnStopping()
        {
            _logger.LogInformation("OnStopping has been called.");

            // Perform on-stopping activities here
        }

        private void OnStopped()
        {
            _logger.LogInformation("OnStopped has been called.");

            // Perform post-stopped activities here
        }
    }
}

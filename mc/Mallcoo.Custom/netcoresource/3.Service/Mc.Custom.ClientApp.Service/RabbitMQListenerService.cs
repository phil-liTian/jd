using Mc.Custom.ClientApp.Repository.Lease;
using Mc.Custom.Util;
using RabbitMQ.Client.Events;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.Hosting;

namespace Mc.Custom.API.Service
{
    public class RabbitMQListenerService : BackgroundService
    {
        private static IRabbitClient _rabbitClient => ServiceContainer.Resolve<IRabbitClient>();
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _rabbitClient.Subscribe("park.payParkFee.custom.midend", "payParkFee", "park.payParkFee", data =>
            {
                NoCarNotifyService.PayParkFeeNotify(data);
                return true;
            });
            return Task.CompletedTask;
        }
    }
}

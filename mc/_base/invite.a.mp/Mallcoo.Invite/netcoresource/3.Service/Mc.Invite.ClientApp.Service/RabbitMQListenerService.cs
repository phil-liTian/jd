using RabbitMQ.Client.Events;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.Hosting;
using Mc.Invite.Util;

namespace Mc.Invite.ClientApp.Service
{
    public class RabbitMQListenerService : BackgroundService
    {
        private static IRabbitClient _rabbitClient => ServiceContainer.Resolve<IRabbitClient>();
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _rabbitClient.Subscribe("user.mallcard.Invite.midend", "user", "user.mallcard", data =>
            {
                InviteService.MQOpenOrBindingMallCard(data);
                return true;
            });
            return Task.CompletedTask;
        }
    }
}

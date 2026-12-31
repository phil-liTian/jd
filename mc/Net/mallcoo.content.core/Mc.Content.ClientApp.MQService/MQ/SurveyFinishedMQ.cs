using Mc.Content.ClientApp.MQService.Client;
using Mc.Content.ClientApp.MQService.Model;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Content.ClientApp.MQService.MQ
{
    public class SurveyFinishedMQ
    {
        #region GetInstance

        private static Lazy<SurveyFinishedMQ> _instance = new Lazy<SurveyFinishedMQ>(() => new SurveyFinishedMQ());

        public static SurveyFinishedMQ GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private static string QUNEUE_NAME = "Content.Survey";
        private static string ROUTE_KEY = "Survey.RoteKey";
        private static string EXCHANGE = "Survey.Notify";
        private static IRabbitClient _clinet = RabbitMQClient.GetClient;
        public bool Publish(SurveyFinished detail)
        {
            return _clinet.Publish(detail, ROUTE_KEY, EXCHANGE);
        }
    }
}
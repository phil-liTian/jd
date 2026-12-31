using System;
using Mc.Gift.Entity;
using Newtonsoft.Json;
using NLog;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class GiftRiskReportService
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private readonly GiftRiskOptions options;
        public GiftRiskReportService(GiftRiskOptions options)
        {
            this.options = options;
        }

        public virtual void Publish(GiftRiskRecord record)
        {
            try
            {
                var message = RiskDispositionMessage.FromRecord(record);
                // IRabbitClient order: message, routeKey, exchange. This differs from the Java client.
                var published = GiftMangerService.mqclient.Publish<string>(JsonConvert.SerializeObject(message), options.ReportRoutingKey, options.ReportExchange);
                if (published)
                {
                    Log.Info("风控处置发布已获Broker确认 eventID={0} disposal={1} verifyResult={2} exchange={3} route={4}", record.ID, record.DisposalType, record.VerifyResult, options.ReportExchange, options.ReportRoutingKey);
                }
                else
                {
                    Log.Error("风控处置发布失败 eventID={0} disposal={1} verifyResult={2} exchange={3} route={4} publishResult=false", record.ID, record.DisposalType, record.VerifyResult, options.ReportExchange, options.ReportRoutingKey);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "风控处置发布失败 eventID={0} disposal={1} verifyResult={2} exchange={3} route={4}", record.ID, record.DisposalType, record.VerifyResult, options.ReportExchange, options.ReportRoutingKey);
            }
        }
    }
}

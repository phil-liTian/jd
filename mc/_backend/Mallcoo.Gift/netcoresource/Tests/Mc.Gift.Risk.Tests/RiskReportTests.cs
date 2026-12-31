using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.Service.Risk;
using Mc.Gift.Entity;
using NLog;
using NLog.Config;
using NLog.Targets;
using Xunit;

namespace Mc.Gift.Risk.Tests;

[Collection("Risk serial")]
public class RiskReportTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void PublishLogsActualOutcomeAndDoesNotThrow(bool published, bool throws)
    {
        var oldConfig = LogManager.Configuration;
        var target = new MemoryTarget { Layout = "${level}|${message}" };
        var config = new LoggingConfiguration();
        config.AddRule(LogLevel.Info, LogLevel.Fatal, target, typeof(GiftRiskReportService).FullName);
        var client = GiftMangerService.mqclient;
        try
        {
            LogManager.Configuration = config;
            client.PublishResult = published;
            client.Fail = throws;
            var service = new GiftRiskReportService(new GiftRiskOptions());
            var exception = Record.Exception(() => service.Publish(new GiftRiskRecord
            {
                ID = "gift-report-result",
                DisposalType = "BLOCKED",
                DisposalMethod = "拦截提交",
                DisposalTime = DateTime.Now,
                Count = 1
            }));
            Assert.Null(exception);
            var log = Assert.Single(target.Logs);
            Assert.Contains("eventID=gift-report-result", log);
            Assert.Contains("exchange=mbp.riskcenter.topic", log);
            Assert.Contains("route=mbp.riskcenter.RISK_DISPOSAL_RESULT", log);
            if (published)
                Assert.Contains("Info|风控处置发布已获Broker确认", log);
            else
            {
                Assert.Contains("Error|风控处置发布失败", log);
                Assert.DoesNotContain("已获Broker确认", log);
                if (!throws) Assert.Contains("publishResult=false", log);
            }
        }
        finally
        {
            client.Fail = false;
            client.PublishResult = true;
            LogManager.Configuration = oldConfig;
        }
    }
}

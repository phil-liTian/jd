using System.Net;
using System.Text;
using Mc.Gift.ClientApp.Service.Risk;
using Mc.Gift.Entity;
using NLog;
using NLog.Config;
using NLog.Targets;
using Xunit;

namespace Mc.Gift.Risk.Tests;
[Collection("Risk serial")]
public class RiskHttpTests
{
    [Theory]
    [InlineData(200, "{\"bizCode\":1,\"data\":{\"riskLevel\":5,\"queryId\":\"query-log\"}}", 5)]
    [InlineData(200, "{\"bizCode\":3,\"bizMsg\":\"query unavailable\",\"data\":{\"queryId\":\"query-log\",\"riskLevel\":3}}", 1)]
    [InlineData(500, "upstream failure", 1)]
    [InlineData(200, "not-json", 1)]
    public async Task QueryLogsRequestAndRawResponseWithoutRequestSecrets(int status, string body, int level)
    {
        var originalConfig = LogManager.Configuration;
        var target = new MemoryTarget { Layout = "${level}|${message}" };
        var config = new LoggingConfiguration();
        config.AddRule(LogLevel.Info, LogLevel.Fatal, target, typeof(RiskCenterClient).FullName);
        try
        {
            LogManager.Configuration = config;
            var factory = new Factory(() => Task.FromResult(new HttpResponseMessage((HttpStatusCode)status)
            {
                Content = new StringContent(body)
            }));
            var request = new RiskQueryRequest
            {
                Phone = "13812345678", BlackBox = "private-black-box", BehaviorToken = "private-behavior-token",
                ProjectID = "11358", BusinessID = "gift-log", IP = "192.0.2.1"
            };
            var record = new GiftRiskRecord { ID = "gift-log" };
            await new RiskCenterClient(factory, new GiftRiskOptions()).QueryAsync(request, record);
            var sent = Newtonsoft.Json.Linq.JObject.Parse(factory.RequestBody);
            Assert.Equal(request.BlackBox, (string)sent["blackBox"]);
            Assert.Null(sent["black_box"]);

            var requestLog = Assert.Single(target.Logs.Where(x => x.Contains("风控查询请求")));
            Assert.Contains("Info|", requestLog);
            Assert.Contains("eventID=gift-log", requestLog);
            Assert.Contains("api/risk/query", requestLog);
            Assert.Contains("11358", requestLog);
            Assert.Contains("192.0.2.1", requestLog);
            Assert.Contains("138****5678", requestLog);
            Assert.Contains("blackBoxPresent=True blackBoxLength=17", requestLog);
            Assert.Contains("behaviorTokenPresent=True behaviorTokenLength=22", requestLog);
            Assert.DoesNotContain(request.Phone, requestLog);
            Assert.DoesNotContain(request.BlackBox, requestLog);
            Assert.DoesNotContain(request.BehaviorToken, requestLog);
            Assert.Equal("13812345678", request.Phone);
            Assert.Equal("private-black-box", request.BlackBox);
            Assert.Equal("private-behavior-token", request.BehaviorToken);

            var responseLog = Assert.Single(target.Logs.Where(x => x.Contains("风控查询响应")));
            Assert.Contains("Info|", responseLog);
            Assert.Contains("eventID=gift-log", responseLog);
            Assert.Contains("status=" + status, responseLog);
            Assert.Contains("body=" + body, responseLog);
            Assert.Contains("elapsedMs=", responseLog);
            Assert.Equal(level == 5, record.HasResponse);
            Assert.Equal(level == 5, record.ResponseTime.HasValue);
            Assert.Equal(level, record.RiskLevel);
            if (body.Contains("query unavailable"))
            {
                Assert.Contains(target.Logs, x => x.Contains("bizCode=3 bizMsg=query unavailable queryID=query-log riskLevel=3"));
                Assert.Equal("query-log", record.QueryID);
            }
            if (body == "not-json")
                Assert.Contains(target.Logs, x => x.Contains("风控查询失败，使用等级1"));
        }
        finally
        {
            LogManager.Configuration = originalConfig;
        }
    }

    [Theory]
    [InlineData(200, "{\"bizCode\":1,\"data\":{\"riskLevel\":5,\"queryId\":\"query-1\"}}", 5, true)]
    [InlineData(200, "{\"bizCode\":1,\"data\":{\"riskLevel\":1}}", 1, true)]
    [InlineData(200, "{\"bizCode\":1,\"data\":{\"riskLevel\":9}}", 1, false)]
    [InlineData(200, "{\"bizCode\":1,\"data\":null}", 1, false)]
    [InlineData(200, "{\"bizCode\":2}", 1, false)]
    [InlineData(200, "{\"bizCode\":3,\"msg\":\"无效的businessType值: GIFT, 合法值: PARK(车场), MEMBER(用户), AI_TICKET(AI票据)\",\"data\":null}", 1, false)]
    [InlineData(200, "not-json", 1, false)]
    [InlineData(500, "failure", 1, false)]
    public async Task OnlyUsableRiskResultIsRecordedAsResponse(int status, string body, int level, bool hasResponse)
    {
        var client = new RiskCenterClient(new Factory(() => Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(body, Encoding.UTF8, "application/json") })), new GiftRiskOptions());
        var record = new GiftRiskRecord
        {
            ID = "gift-http"
        };
        await client.QueryAsync(new RiskQueryRequest { Phone = "test" }, record);
        Assert.Equal(hasResponse, record.HasResponse);
        Assert.Equal(hasResponse, record.ResponseTime.HasValue);
        Assert.Equal(level, record.RiskLevel);
    }

    [Fact]
    public async Task QueryIdFromResponseIsRetainedInRecord()
    {
        var factory = new Factory(() => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"bizCode\":1,\"data\":{\"riskLevel\":3,\"queryId\":\"query-123\"}}")
        }));
        var record = new GiftRiskRecord { ID = "gift-query-id" };
        await new RiskCenterClient(factory, new GiftRiskOptions()).QueryAsync(new RiskQueryRequest { Phone = "test" }, record);
        Assert.Equal("query-123", record.QueryID);
        Assert.Equal(3, record.RiskLevel);
        Assert.True(record.HasResponse);
    }

    [Fact]
    public async Task ConnectionFailureIsNoResponseLevelOne()
    {
        var client = new RiskCenterClient(new Factory(() => throw new HttpRequestException("offline")), new GiftRiskOptions());
        var record = new GiftRiskRecord
        {
            ID = "gift-offline"
        };
        await client.QueryAsync(new RiskQueryRequest { Phone = "test" }, record);
        Assert.False(record.HasResponse);
        Assert.Null(record.ResponseTime);
        Assert.Equal(1, record.RiskLevel);
    }

    [Fact]
    public async Task MissingPhoneDoesNotCallHttp()
    {
        var factory = new Factory(() => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        var client = new RiskCenterClient(factory, new GiftRiskOptions());
        var record = new GiftRiskRecord
        {
            ID = "gift-no-phone"
        };
        await client.QueryAsync(new RiskQueryRequest(), record);
        Assert.Equal(0, factory.Calls);
        Assert.False(record.HasResponse);
        Assert.Equal(1, record.RiskLevel);
    }

    [Fact]
    public async Task BodyTimeoutIsNoResponseAndFallsBackToLevelOne()
    {
        var factory = new Factory(() => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new BlockingReadStream()) }))
        {
            Timeout = TimeSpan.FromMilliseconds(100)
        };
        var client = new RiskCenterClient(factory, new GiftRiskOptions());
        var record = new GiftRiskRecord
        {
            ID = "gift-body-timeout"
        };
        await client.QueryAsync(new RiskQueryRequest { Phone = "test" }, record);
        Assert.False(record.HasResponse);
        Assert.Null(record.ResponseTime);
        Assert.Equal(1, record.RiskLevel);
    }

    private class BlockingReadStream : Stream
    {
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            await Task.Delay(System.Threading.Timeout.Infinite, cancellationToken);
            return 0;
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    private class Factory : IHttpClientFactory
    {
        public int Calls;
        public string RequestBody;
        public TimeSpan Timeout = TimeSpan.FromSeconds(10);
        private readonly Func<Task<HttpResponseMessage>> response;
        public Factory(Func<Task<HttpResponseMessage>> response)
        {
            this.response = response;
        }

        public HttpClient CreateClient(string name)
        {
            Calls++;
            return new HttpClient(new Handler(response, body => RequestBody = body))
            {
                Timeout = Timeout
            };
        }
    }

    private class Handler : HttpMessageHandler
    {
        private readonly Func<Task<HttpResponseMessage>> response;
        private readonly Action<string> capture;
        public Handler(Func<Task<HttpResponseMessage>> response, Action<string> capture)
        {
            this.response = response;
            this.capture = capture;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            capture(await request.Content.ReadAsStringAsync(cancellationToken));
            return await response();
        }
    }
}

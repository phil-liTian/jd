using System.Net;
using System.Text;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.ClientApp.Service.Risk;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Mc.Gift.Risk.Tests;

public class SlideCaptchaHttpTests
{
    [Theory]
    [InlineData(200, "{\"m\":1,\"d\":{\"code\":\"0000\",\"sessionId\":\"s\"},\"e\":\"成功\"}", "PASS")]
    [InlineData(200, "{\"m\":1,\"d\":{\"code\":\"0001\"}}", "FAIL")]
    [InlineData(200, "{\"m\":1,\"d\":{\"code\":\"0002\"}}", null)]
    [InlineData(200, "{\"m\":0,\"d\":{\"code\":\"0000\"}}", null)]
    [InlineData(200, "{\"m\":0,\"d\":{\"code\":\"0001\"}}", null)]
    [InlineData(200, "{\"m\":1,\"d\":null}", null)]
    [InlineData(200, "{\"m\":1,\"d\":{\"code\":\"unknown\"}}", null)]
    [InlineData(200, "null", null)]
    [InlineData(200, "invalid-json", null)]
    [InlineData(200, "", null)]
    [InlineData(500, "{\"m\":1,\"d\":{\"code\":\"0000\"}}", null)]
    public async Task OnlyExplicitServiceResultsProducePassOrFail(int status, string body, string expected)
    {
        var factory = new Factory((_, _) => Task.FromResult(new HttpResponseMessage((HttpStatusCode)status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        }));
        Assert.Equal(expected, await new SlideCaptchaClient(factory, new GiftRiskOptions())
            .VerifyAsync(new VerifySlideTokenCRequest(), "gift-test"));
        Assert.Equal(1, factory.Calls);
    }

    [Fact]
    public async Task SendsContractFieldsToConfiguredService()
    {
        var credential = JsonConvert.DeserializeObject<VerifySlideTokenCRequest>(
            "{\"appId\":123,\"sceneId\":456,\"sessionId\":\"session\",\"verifyToken\":\"token\",\"ip\":\"203.0.113.10\",\"userAgent\":\"agent\",\"clientType\":\"wxapp\",\"clientVersion\":\"1.0\"}");
        JObject sent = null;
        var factory = new Factory(async (request, _) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("http://captcha.test/vCode/verifySlideToken", request.RequestUri.AbsoluteUri);
            Assert.Equal("application/json", request.Content.Headers.ContentType.MediaType);
            sent = JObject.Parse(await request.Content.ReadAsStringAsync());
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"m\":1,\"d\":{\"code\":\"0000\"}}")
            };
        });
        var client = new SlideCaptchaClient(factory, new GiftRiskOptions { SlideCaptchaService = "http://captcha.test/" });
        Assert.Equal("PASS", await client.VerifyAsync(credential, "gift-test"));
        Assert.Equal(8, sent.Count);
        Assert.Equal(123L, sent["appId"].Value<long>());
        Assert.Equal(456L, sent["sceneId"].Value<long>());
        Assert.Equal("session", sent["sessionId"]);
        Assert.Equal("token", sent["verifyToken"]);
        Assert.Equal("203.0.113.10", sent["ip"]);
        Assert.Equal("agent", sent["userAgent"]);
        Assert.Equal("wxapp", sent["clientType"]);
        Assert.Equal("1.0", sent["clientVersion"]);
        credential.ClientVersion = null;
        Assert.Null(JObject.Parse(JsonConvert.SerializeObject(credential))["clientVersion"]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConnectionFailureOrTimeoutProducesNoResult(bool timeout)
    {
        var factory = new Factory(async (_, cancellation) =>
        {
            if (timeout)
                await Task.Delay(Timeout.Infinite, cancellation);
            throw new HttpRequestException("offline");
        });
        Assert.Null(await new SlideCaptchaClient(factory, new GiftRiskOptions())
            .VerifyAsync(new VerifySlideTokenCRequest(), "gift-test"));
        Assert.Equal(1, factory.Calls);
    }

    private class Factory : IHttpClientFactory
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send;
        public int Calls;
        public Factory(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) => this.send = send;
        public HttpClient CreateClient(string name) => new HttpClient(new Handler(async (request, cancellation) =>
        {
            Calls++;
            return await send(request, cancellation);
        })) { Timeout = TimeSpan.FromMilliseconds(500) };
    }

    private class Handler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send;
        public Handler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) => this.send = send;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => send(request, cancellationToken);
    }
}

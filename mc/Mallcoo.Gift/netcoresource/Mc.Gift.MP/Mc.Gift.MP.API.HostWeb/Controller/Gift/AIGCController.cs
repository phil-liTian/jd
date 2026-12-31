using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.AIGC;
using Mc.Gift.MP.Service.Gift;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Web;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    [Route("[controller]/[action]")]
    [ApiController]
    [EnableCors("MallCooCors")]
    public class AIGCController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private AIGCService aigcService;

        public AIGCController(IHttpClientFactory httpClientFactory, AIGCService _aigcService)
        {
            _httpClientFactory = httpClientFactory;
            aigcService = _aigcService;
        }
        private List<CopywritingStyleModel> CopywritingStyles = new List<CopywritingStyleModel>()
        {
            new CopywritingStyleModel(0,"正常"),
            new CopywritingStyleModel(1,"热情"),
            new CopywritingStyleModel(2,"幽默"),
        };

        private List<LabelModel> Labels = new List<LabelModel>()
        {
             new LabelModel(0,"正常"),
             new LabelModel(1,"促销"),
             new LabelModel(2,"新品"),
             new LabelModel(3,"爆款")
        };

        private List<PromptModel> PromptList = new List<PromptModel>()
        {
            new PromptModel("0,0","默认文案风格，默认标签","严谨、庄重"),
            new PromptModel("0,1","默认文案风格，促销标签","严谨、庄重，具备促销的特点"),
            new PromptModel("0,2","默认文案风格，新品标签","严谨、庄重，具备新品宣传的特点"),
            new PromptModel("0,3","默认文案风格，爆款标签","严谨、庄重，具备爆款宣传的特点"),
            new PromptModel("1,0","热情文案风格，默认标签","热情，具备热情豪放的特点"),
            new PromptModel("1,1","热情文案风格，促销标签","热情，具备促销的特点"),
            new PromptModel("1,2","热情文案风格，新品标签","热情，具备新品宣传的特点"),
            new PromptModel("1,3","热情文案风格，爆款标签","热情，具备爆款宣传的特点"),
            new PromptModel("2,0","幽默文案风格，默认标签","幽默，具备活泼幽默的特点"),
            new PromptModel("2,1","幽默文案风格，促销标签","幽默，具备促销的特点"),
            new PromptModel("2,2","幽默文案风格，新品标签","幽默，具备新品宣传的特点"),
            new PromptModel("2,3","幽默文案风格，爆款标签","幽默，具备爆款宣传的特点"),
        };

        [HttpPost]
        public ActionResult GetAIGCConfig(long MallId)
        {

            var result = new
            {
                m = 1,
                d = new
                {
                    CopywritingStyles = CopywritingStyles,
                    Labels = Labels
                }
            };
            return Ok(result); // 使用Ok方法返回结果
        }

        [HttpPost]
        public async Task GetCopywriting([FromForm] GetCopywritingRequest getCopywritingRequest)
        {
            // 保持连接打开
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["Connection"] = "keep-alive";
            using ( var streamWriter = new StreamWriter(Response.Body)){
                try
                {
                    using (HttpClient httpClient = _httpClientFactory.CreateClient())
                    {
                        #region 处理参数
                        string prompt = PromptList.FirstOrDefault(x => x.Id == $"{getCopywritingRequest.CopywritingStyle},{getCopywritingRequest.Label}")?.Prompt ?? "";
                        var req = new GetChatRequest()
                        {
                            scenarioIdNo = WebConfig.AIGC_ScenarioIdNo,
                            sessionID = Guid.NewGuid().ToString("n"),
                            mallId = getCopywritingRequest.MallId,
                            inputList = new List<ContentInfo>() { new ContentInfo
                        {
                            content = getCopywritingRequest.Keyword,
                            index = 0,
                        }
                        },
                            userId = 0304,
                            userPromptList = new List<ContentInfo>() {
                            new ContentInfo {content = prompt, index = 0 },
                            new ContentInfo {content = $"请直接生成{getCopywritingRequest.PageSize}条记录,每条记录最多{getCopywritingRequest.WordNumber}个字", index = 1 }
                        }
                        };
                        #endregion
                        var requestJson = JsonConvert.SerializeObject(req);
                        var request = new HttpRequestMessage(HttpMethod.Post, $"{WebConfig.AIGC_ServiceUrl}scenario/v2/chat");
                        request.Content = new StringContent(
                        requestJson,
                        Encoding.UTF8,
                        "application/json");
                        httpClient.Timeout = TimeSpan.FromSeconds(60);
                        using (HttpResponseMessage response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead))
                        {
                            using (Stream stream = await response.Content.ReadAsStreamAsync())
                            {
                                using (var reader = new StreamReader(stream))
                                {
                                    while (!reader.EndOfStream)
                                    {
                                        var line = await reader.ReadLineAsync();
                                        await aigcService.addLog(getCopywritingRequest.MallId, requestJson, line, "");
                                        object result = null;
                                        GetChatResponse getChatResponse = JsonConvert.DeserializeObject<GetChatResponse>(line);
                                        if (getChatResponse.m == 1 && getChatResponse.m != null && getChatResponse.d.bizCode == 1 && getChatResponse.d.data != null)
                                        {
                                            var data = getChatResponse.d.data;
                                            result = new
                                            {
                                                m = 1,
                                                d = new CopywritingModel()
                                                {
                                                    Finish = data.finish,
                                                    Id = data.id,
                                                    Message = data.msg,
                                                    Choices = data.choices?.Select(item => new CopywritingChoiceInfoModel()
                                                    {
                                                        Index = item.index,
                                                        Text = item.message?.content??"",
                                                        FinishReason = item.finishReason
                                                    })?.ToList() ?? new List<CopywritingChoiceInfoModel>()
                                                }
                                            };
                                        }
                                        else
                                        {
                                            result = new
                                            {
                                                m = 0,
                                                e = "网络异常，请重试"
                                            };
                                        }
                                        var resultEncode = HttpUtility.UrlEncode(JsonConvert.SerializeObject(result));
                                        resultEncode = resultEncode.Replace("+", "%20");
                                        // 将每一行数据写入到HTTP响应流
                                        await streamWriter.WriteAsync(resultEncode);
                                        await streamWriter.FlushAsync(); // 确保数据立即发送
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    await aigcService.addLog(getCopywritingRequest.MallId, "", "", ex.Message);
                }
            };
        }

        /// <summary>
        /// 测试流数据
        /// </summary>
        /// <param name="getCopywritingRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task StreamData(GetCopywritingRequest getCopywritingRequest)
        {

            // 保持连接打开
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["Connection"] = "keep-alive";
            try
            {
                using (var writer = new StreamWriter(Response.Body, Encoding.UTF8))
                {
                    int i = 10;
                    while (i > 0) // 假设我们有一个持续的数据流
                    {
                        // 模拟数据生成
                        var data = GenerateData();
                        var result = new
                        {
                            m = 0,
                            d = GenerateData()
                        };
                        var resultEncode = HttpUtility.UrlEncode(JsonConvert.SerializeObject(result));
                        resultEncode = resultEncode.Replace("+", "%20");
                        byte[] byteArray = Encoding.UTF8.GetBytes(resultEncode);
                        // 写入数据到响应体
                        await writer.WriteLineAsync(resultEncode);

                        // 刷新输出以确保数据发送
                        await writer.FlushAsync();

                        // 模拟数据生成间隔
                        await Task.Delay(1000);
                        i--;
                    }
                }
            }
            catch (Exception ex)
            {
                // 日志记录异常信息
            }
        }

        private string GenerateData()
        {
            // 这里是模拟生成数据的逻辑，实际应用中可能是从数据库或其他源获取数据
            return "文字" + Guid.NewGuid().ToString();
        }

    }
}

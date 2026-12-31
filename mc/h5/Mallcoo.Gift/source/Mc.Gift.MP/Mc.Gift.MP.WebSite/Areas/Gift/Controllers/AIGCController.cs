using Mc.Gift.MP.WebSite.Areas.Gift.Models;
using Mc.Gift.MP.WebSite.Controllers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using System.Net.Http.Headers;
using Mc.Gift.MP.WebSite.Areas.Gift.Models.AIGC;
using System.Threading;
using Mc.Gift.MP.WebSite.Filter;
using Mc.Gift.MP.Business;
using Mc.Gift.MP.WebSite.Filters;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{

    [Cors]
    public class AIGCController : Controller
    {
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

            return Json(new
            {
                m = 1,
                d = new
                {
                    CopywritingStyles = CopywritingStyles,
                    Labels = Labels
                }
            });
        }
        [HttpPost]
        public async Task<ActionResult> GetCopywriting(GetCopywritingRequest getCopywritingRequest)
        {
            //if (string.IsNullOrEmpty(formData))
            //{
            //    return Json( new {
            //        m = 0,
            //        e = "参数异常"
            //    });
            //}
            //GetCopywritingRequest getCopywritingRequest = JsonConvert.DeserializeObject<GetCopywritingRequest>(formData);
            if (string.IsNullOrEmpty(getCopywritingRequest.Keyword)) {
                return Json(new
                {
                    m = 0,
                    e = "参数异常"
                });
            }
            try
            {
                Response.BufferOutput = false;  // 关闭输出缓冲区
                Response.ContentType = "application/octet-stream";
                using (HttpClient httpClient = new HttpClient())
                {
                    #region 处理参数
                    string prompt = PromptList.FirstOrDefault(x => x.Id == $"{getCopywritingRequest.CopywritingStyle},{getCopywritingRequest.Label}")?.Prompt??"";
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
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    //证书问题
                    ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
                    var request = new HttpRequestMessage(HttpMethod.Post, $"{WebConfig.AIGC_ServiceUrl}scenario/chat");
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
                                    await AIGCLogBusiness.addLog(getCopywritingRequest.MallId, requestJson, line, "");
                                    object result =null;
                                    GetChatResponse getChatResponse = JsonConvert.DeserializeObject<GetChatResponse>(line);
                                    if (getChatResponse.code == 1 && getChatResponse.data != null && getChatResponse.data.bizCode == 1 && getChatResponse.data.data != null)
                                    {
                                        var data = getChatResponse.data.data;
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
                                                    Text = item.text,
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
                                    resultEncode= resultEncode.Replace("+", "%20");
                                    byte[] byteArray = Encoding.UTF8.GetBytes(resultEncode);
                                    MemoryStream newstream = new MemoryStream(byteArray);
                                    await newstream.CopyToAsync(Response.OutputStream);
                                    Response.OutputStream.Flush();
                                }
                             }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await AIGCLogBusiness.addLog(getCopywritingRequest.MallId, "", "", ex.Message);
            }
            return new EmptyResult();
        }
    }
}
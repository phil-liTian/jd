using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.XFZS;
using ShoppingMall.ThirdParty.Service.Impl;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TPAIGC = ShoppingMall.ThirdParty.Service.Impl.Aigc;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 消费助手demo service
    /// </summary>
    public class XfzsAigcChatService
    {
        #region GetInstance
        private static Lazy<XfzsAigcChatService> lazy = new Lazy<XfzsAigcChatService>(() => new XfzsAigcChatService());
        private XfzsAigcChatService() { }
        public static XfzsAigcChatService GetInstance => lazy.Value;
        #endregion

        #region Init

        #endregion

        /// <summary>
        /// 细分场景集合
        /// </summary>
        private readonly List<ScenarioInfo> scenarioList = new List<ScenarioInfo>()
        {
            new ScenarioInfo(){ ID = "XF_DTDH", Code = "XF_DTDH", Desc = "地图导航" },
            new ScenarioInfo(){ ID = "XF_YXTJ", Code = "XF_YXTJ", Desc = "营销推荐" },
            new ScenarioInfo(){ ID = "XF_JFFW", Code = "XF_JFFW", Desc = "积分服务" }
        };

        /// <summary>
        /// 消费助手主场景ID
        /// </summary>
        private const string XFZS_SCENARIO_ID = "XF_CJSB";

        /// <summary>
        /// 退出场景代码
        /// </summary>
        private const string XFZS_XF_FINISH = "XF_FINISH";

        /// <summary>
        /// 场景区分接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<ChatResponse<XFZSChatModel>> DivScenario(DivScenarioRequest request, long userID)
        {
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Content))
            {
                return new ChatResponse<XFZSChatModel>() { Code = CodeEnum.ParamsError.GetValue(), Message = "参数错误" };
            }
            if (string.IsNullOrWhiteSpace(request.SessionID))
            {
                request.SessionID = Guid.NewGuid().ToString("n");
            }
            //默认使用主场景ID
            if (string.IsNullOrWhiteSpace(request.ScenarioIdNo))
            {
                request.ScenarioIdNo = XFZS_SCENARIO_ID;
            }
            //场景ID校验
            if (request.ScenarioIdNo != XFZS_SCENARIO_ID && !scenarioList.Exists(x => request.ScenarioIdNo == x.Code))
            {
                return new ChatResponse<XFZSChatModel>() { Code = CodeEnum.ParamsError.GetValue(), Message = "请传入符合要求的场景ID" };
            }

            GetChatRequest chatRequest = new GetChatRequest()
            {
                MallID = request.MallID,
                ScenarioIdNo = request.ScenarioIdNo,
                SessionID = request.SessionID,
                UserID = userID,
                InputList = new List<PromptModel>()
            };
            chatRequest.InputList.Add(new PromptModel() { Index = 0, Content = request.Content });

            return await DivScenario(chatRequest);
        }

        /// <summary>
        /// 场景区分接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ChatResponse<XFZSChatModel>> DivScenario(GetChatRequest request)
        {
            //调用aigc能力
            Tuple<ChatResponse<XFZSChatModel>, bool> resTup = await PostChatNoStream(request);
            if (!resTup.Item2)
            {
                return resTup.Item1;
            }
            ChatResponse<XFZSChatModel> response = resTup.Item1;

            string text = response.Data.Choices[0].Text;

            //场景区分，判断用户想进入哪个场景
            ScenarioInfo scInfo = GetScenarioInfo(text);
            //没有匹配上对应场景（可能已经在细分场景了）
            if (scInfo == null)
            {
                return response;
            }

            //有匹配上，则从主场景切换到细分场景，并再次调用细分场景的ai
            request.ScenarioIdNo = scInfo.ID;
            request.SessionID = Guid.NewGuid().ToString("n");
            //调用aigc能力
            Tuple<ChatResponse<XFZSChatModel>, bool> resSubTup = await PostChatNoStream(request);
            if (resSubTup.Item1.Data != null)
            {
                resSubTup.Item1.Data.ScenarioIdNo = scInfo.ID;
            }
            return resSubTup.Item1;
        }

        /// <summary>
        /// 获取对应场景Info
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private ScenarioInfo GetScenarioInfo(string text)
        {
            ScenarioInfo scInfo = null;
            foreach (ScenarioInfo info in scenarioList)
            {
                if (text.Contains(info.Code))
                {
                    scInfo = info;
                    break;
                }
            }

            return scInfo;
        }

        /// <summary>
        /// 调用aigc非流式传输接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns>item1：接口返回结果，item2：是否要继续（true：继续，false：不继续）</returns>
        private async Task<Tuple<ChatResponse<XFZSChatModel>, bool>> PostChatNoStream(GetChatRequest request)
        {
            string requestJson = JsonConvert.SerializeObject(request);
            //非流式传输接口（普通方式调用）
            string responseJson = await HttpHelper.PostAsync(TPAIGC.AigcConfig.Base_Url + "scenario/chatNoStream", requestJson);
            ChatResponse<XFZSChatModel> response = GetResponseModel(responseJson, 0);
            if (response.Code != CodeEnum.Success.GetValue() || response.Data == null)
            {
                return new Tuple<ChatResponse<XFZSChatModel>, bool>(response, false);
            }
            if (response.Data.Choices == null || response.Data.Choices.Count == 0)
            {
                return new Tuple<ChatResponse<XFZSChatModel>, bool>(response, false);
            }
            string text = response.Data.Choices[0].Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                return new Tuple<ChatResponse<XFZSChatModel>, bool>(response, false);
            }

            //退出到主场景
            if (text.Contains(XFZS_XF_FINISH))
            {
                if (request.ScenarioIdNo != XFZS_SCENARIO_ID)
                {
                    response.Data.SwitchMain = true;
                }
                response.Data.ScenarioIdNo = XFZS_SCENARIO_ID;
                return new Tuple<ChatResponse<XFZSChatModel>, bool>(response, false);
            }

            return new Tuple<ChatResponse<XFZSChatModel>, bool>(response, true);
        }

        /// <summary>
        /// 获取成功响应内容
        /// </summary>
        /// <param name="jsonStr"></param>
        /// <returns></returns>
        private ChatResponse<XFZSChatModel> GetResponseModel(string jsonStr, long orderID)
        {
            var m = GetObjByStr<JavaBaseResponse<List<XFZSChatModel>>>(jsonStr);
            var model = new XFZSChatModel();

            if (m.Code != 1 || m.Data.BizCode != 1)
            {
                model.Finish = true;
                return ChatResponseUtil<XFZSChatModel>.Error(-1, m.Data.Msg, model);
            }
            else
            {
                model = m.Data.Data[0];
                return ChatResponseUtil<XFZSChatModel>.Success(model);
            }
        }

        /// <summary>
        ///  json 反序列化
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public T GetObjByStr<T>(string jsonStr)
        {
            return JsonConvert.DeserializeObject<T>(jsonStr, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            });
        }
    }

    /// <summary>
    /// 场景信息
    /// </summary>
    public class ScenarioInfo
    {
        /// <summary>
        /// 场景ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 场景标识代码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        
        /// <summary>
        /// 函数名称
        /// </summary>
        public string FunctionName { get; set; }
    }
}

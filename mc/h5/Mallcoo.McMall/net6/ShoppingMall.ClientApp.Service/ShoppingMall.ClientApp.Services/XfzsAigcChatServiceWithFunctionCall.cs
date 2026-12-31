using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.XFZS;
using ShoppingMall.ThirdParty.Service.Impl;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TPAIGC = ShoppingMall.ThirdParty.Service.Impl.Aigc;

namespace ShoppingMall.ClientApp.Service
{
	/// <summary>
	/// 消费助手demo service
	/// </summary>
	public class XfzsAigcChatServiceWithFunctionCall
	{
		#region GetInstance

		private static Lazy<XfzsAigcChatServiceWithFunctionCall> lazy = new Lazy<XfzsAigcChatServiceWithFunctionCall>(() => new XfzsAigcChatServiceWithFunctionCall());
		public static XfzsAigcChatServiceWithFunctionCall GetInstance => lazy.Value;
		private XfzsAigcChatServiceWithFunctionCall() { }

		#endregion

		// 场景集合
		private readonly IReadOnlyList<ScenarioInfo> _scenarioList = new List<ScenarioInfo>
		{
			new ScenarioInfo {Code = "XF_CJSB", ID = "XF_CJSB", Desc = "场景识别", FunctionName = "get_scenario_code"},
			new ScenarioInfo {Code = "XF_JFFW", ID = "XF_JFFW", Desc = "积分服务", FunctionName = "get_bonus_code"},
			new ScenarioInfo {Code = "XF_DTDH", ID = "XF_DTDH", Desc = "地图导航", FunctionName = "map_navigation"},
			new ScenarioInfo {Code = "XF_YXTJ", ID = "XF_YXTJ", Desc = "营销推荐", FunctionName = "marketing_consulting"},
		};
		private ScenarioInfo _mainScenario => _scenarioList.First(x => x.Code == "XF_CJSB");

		// 积分服务下的场景(XF_JFCX=积分查询, XF_JFLR=积分录入)
		private readonly IReadOnlyList<string> _bonusCodeList = new[] {"XF_JFCX", "XF_JFLR"};

		private const string HINT_WFZD = "XF_WFZD";     // 无法作答
		private const string HINT_YXZX = "XF_YXZX";     // 营销咨询
		private const string HINT_FINISH = "XF_FINISH"; // 退出场景代码（在细分场景下会话）
		private const string HINT_NOFUND = "XF_NOFUND"; // 无法明确商户（在细分场景下会话）

		/// <summary>
		/// 场景区分接口
		/// </summary>
		/// <param name="request">会话请求</param>
		/// <param name="userID">用户ID</param>
		/// <returns></returns>
		public async Task<ChatResponse<XFZSChatModel>> DivScenario(DivScenarioRequest request, long userID)
		{
			if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Content))
				return ChatResponseUtil<XFZSChatModel>.Error(CodeEnum.ParamsError.GetValue(), "参数错误");

			if (string.IsNullOrWhiteSpace(request.SessionID))
				request.SessionID = Guid.NewGuid().ToString("n");

			// 默认使用主场景ID
			if (string.IsNullOrWhiteSpace(request.ScenarioIdNo))
				request.ScenarioIdNo = _mainScenario.Code;

			// 场景ID校验
			if (_scenarioList.All(x => request.ScenarioIdNo != x.Code))
				return ChatResponseUtil<XFZSChatModel>.Error(CodeEnum.ParamsError.GetValue(), "请传入符合要求的场景ID");

			var chatRequest = new GetChatRequest
			{
				UserID = userID,
				MallID = request.MallID,
				SessionID = request.SessionID,
				InputList = new List<PromptModel> {new PromptModel {Index = 0, Content = request.Content}},
				ScenarioIdNo = request.ScenarioIdNo
			};
			var response = await chatAsync(chatRequest);

			var text = response.Code == CodeEnum.Success.GetValue() ? response.Data.Choices[0].Text : string.Empty;
			if (string.IsNullOrWhiteSpace(text))
				return response;

			// 保持当前场景
			if (!text.Contains(HINT_FINISH))
				return response;

			// 检测到退出代码，退出到主场景（在细分场景下会话）
			response.Data.SwitchMain = chatRequest.ScenarioIdNo != _mainScenario.ID;
			response.Data.ScenarioIdNo = _mainScenario.Code;
			return response;
		}

		/// <summary>
		/// 调用aigc非流式传输接口
		/// </summary>
		private async Task<ChatResponse<XFZSChatModel>> chatAsync(GetChatRequest request)
		{
			// 基于约定的场景CODE替换为实际的场景ID
			var scenario = _scenarioList.FirstOrDefault(info => request.ScenarioIdNo == info.Code);
			if (scenario != null)
			{
				request.ScenarioIdNo = scenario.ID;
				request.FunctionCall = "auto";
				request.FunctionsNameList = new[] {scenario.FunctionName};
			}

			// 非流式传输接口（普通方式调用）
			var requestJson = JsonConvert.SerializeObject(request);
			var responseJson = await HttpHelper.PostAsync(TPAIGC.AigcConfig.Base_Url + "scenario/chatNoStream", requestJson);

			var response = getResponseModel(responseJson);
			if (response.Code != CodeEnum.Success.GetValue() || response.Data == null)
				return ChatResponseUtil<XFZSChatModel>.Error(CodeEnum.Error.GetValue(), "服务异常");

			if (response.Data.Choices == null || response.Data.Choices.Count == 0)
				return ChatResponseUtil<XFZSChatModel>.Error(CodeEnum.Error.GetValue(), "服务异常");

			// 重新调整为约定的场景CODE
			response.Data.ScenarioIdNo = scenario?.Code ?? request.ScenarioIdNo;
			var functionCall = response.Data.Choices[0].FunctionCall;
			if (functionCall != null)
				return await onFunctionCall(request, response);

			return response;
		}
		
		/// <summary>
		/// 解析aigc响应内容
		/// </summary>
		/// <param name="jsonStr"></param>
		/// <returns></returns>
		private ChatResponse<XFZSChatModel> getResponseModel(string jsonStr)
		{
			var m = getObjByStr<JavaBaseResponse<List<XFZSChatModel>>>(jsonStr);
			var model = new XFZSChatModel();

			if (m.Code != 1 || m.Data.BizCode != 1)
			{
				model.Finish = true;
				return ChatResponseUtil<XFZSChatModel>.Error(-1, m.Data.Msg, model);
			}

			model = m.Data.Data[0];
			return ChatResponseUtil<XFZSChatModel>.Success(model);
		}

		/// <summary>
		///  json 反序列化
		/// </summary>
		/// <param name="jsonStr">JSON字符串</param>
		/// <returns></returns>
		private T getObjByStr<T>(string jsonStr)
		{
			return JsonConvert.DeserializeObject<T>(jsonStr, new JsonSerializerSettings
			{
				NullValueHandling = NullValueHandling.Ignore,
				MissingMemberHandling = MissingMemberHandling.Ignore
			});
		}

		/// <summary>
		/// AIGC返回触发函数调用入口
		/// </summary>
		/// <param name="request">会话请求</param>
		/// <param name="response">会话响应</param>
		/// <returns></returns>
		private async Task<ChatResponse<XFZSChatModel>> onFunctionCall(GetChatRequest request, ChatResponse<XFZSChatModel> response)
		{
			var functionCall = response.Data.Choices[0].FunctionCall;
			switch (functionCall.Name)
			{
				case "get_scenario_code":
					return await onGetScenarioCode(request, response);
				case "get_bonus_code":
					return onGetBonusCode(request, response);
				case "map_navigation":
					return onMapNavigation(request, response);
				case "marketing_consulting":
					return onMarketingConsulting(request, response);
				default:
				{
					// AIGC返回未知函数
					response.Data.Choices[0].Text = HINT_WFZD;
					return response;
				}
			}
		}

		/// <summary>
		/// AIGC返回触发函数调用（场景识别）
		/// </summary>
		/// <param name="request">会话请求</param>
		/// <param name="response">会话响应</param>
		/// <returns></returns>
		private async Task<ChatResponse<XFZSChatModel>> onGetScenarioCode(GetChatRequest request, ChatResponse<XFZSChatModel> response)
		{
			var functionCall = response.Data.Choices[0].FunctionCall;
			var argument = getObjByStr<ScenarioCodeArgument>(functionCall.Arguments);
			if (string.IsNullOrWhiteSpace(argument?.ScenarioCode))
			{
				// Function未按预期返回
				response.Data.Choices[0].Text = HINT_WFZD;
				return response;
			}

			// 有匹配上，则从主场景切换到细分场景，并再次调用细分场景的ai
			var scenario = _scenarioList.FirstOrDefault(info => argument.ScenarioCode == info.Code && argument.ScenarioCode != _mainScenario.Code);
			if (scenario != null)
			{
				request.SessionID = Guid.NewGuid().ToString("n");
			    request.ScenarioIdNo = scenario.Code;
				return await chatAsync(request);
			}

			// Function未按预期返回
			response.Data.Choices[0].Text = argument.ScenarioCode;
			return response;
		}

		/// <summary>
		/// AIGC返回触发函数调用（积分服务）
		/// </summary>
		/// <param name="request">会话请求</param>
		/// <param name="response">会话响应</param>
		/// <returns></returns>
		private ChatResponse<XFZSChatModel> onGetBonusCode(GetChatRequest request, ChatResponse<XFZSChatModel> response)
		{
			var functionCall = response.Data.Choices[0].FunctionCall;
			var argument = getObjByStr<BonusCodeArgument>(functionCall.Arguments);
			if (_bonusCodeList.Contains(argument?.BonusCode))
			{
				response.Data.Choices[0].Text = argument?.BonusCode;
				return response;
			}

			// Function未按预期返回
			response.Data.Choices[0].Text = HINT_WFZD;
			return response;
		}

		/// <summary>
		/// AIGC返回触发函数调用（地图导航）
		/// </summary>
		/// <param name="request">会话请求</param>
		/// <param name="response">会话响应</param>
		/// <returns></returns>
		private ChatResponse<XFZSChatModel> onMapNavigation(GetChatRequest request, ChatResponse<XFZSChatModel> response)
		{
			var functionCall = response.Data.Choices[0].FunctionCall;
			var argument = getObjByStr<MapNavigationArgument>(functionCall.Arguments);
			if (argument.ShopID > 0)
			{
				response.Data.Choices[0].Text = $"SHMC={argument.ShopName}，XF_SHID={argument.ShopID}";
				return response;
			}

			// Function未按预期返回
			response.Data.Choices[0].Text = HINT_NOFUND;
			return response;
		}

		/// <summary>
		/// AIGC返回触发函数调用（营销咨询）
		/// </summary>
		/// <param name="request">会话请求</param>
		/// <param name="response">会话响应</param>
		/// <returns></returns>
		private ChatResponse<XFZSChatModel> onMarketingConsulting(GetChatRequest request, ChatResponse<XFZSChatModel> response)
		{
			var functionCall = response.Data.Choices[0].FunctionCall;
			var argument = getObjByStr<MarketingConsultingArgument>(functionCall.Arguments);
			if (!string.IsNullOrWhiteSpace(argument.ShopCode))
			{
				response.Data.Choices[0].Text = argument.ShopCode;
				return response;
			}

			// Function未按预期返回
			response.Data.Choices[0].Text = HINT_YXZX;
			return response;
		}
	}

	/// <summary>
	/// 场景识别函数参数
	/// </summary>
	public class ScenarioCodeArgument
	{
		/// <summary>
		/// 场景代码
		/// </summary>
		[JsonProperty(PropertyName = "scenario_code")]
		public string ScenarioCode { get; set; }
	}

	/// <summary>
	/// 积分服务函数参数
	/// </summary>
	public class BonusCodeArgument
	{
		/// <summary>
		/// 积分代码
		/// </summary>
		[JsonProperty(PropertyName = "bonus_code")]
		public string BonusCode { get; set; }
	}

	/// <summary>
	/// 地图识别函数参数
	/// </summary>
	public class MapNavigationArgument
	{
		/// <summary>
		/// 商户ID
		/// </summary>
		[JsonProperty(PropertyName = "shop_id")]
		public int ShopID { get; set; }

		/// <summary>
		/// 商户名称
		/// </summary>
		[JsonProperty(PropertyName = "shop_name")]
		public string ShopName { get; set; }
	}

	/// <summary>
	/// 营销咨询函数参数
	/// </summary>
	public class MarketingConsultingArgument
	{
		/// <summary>
		/// 商户代码
		/// </summary>
		[JsonProperty(PropertyName = "shop_code")]
		public string ShopCode { get; set; }

		/// <summary>
		/// 商户名称
		/// </summary>
		[JsonProperty(PropertyName = "shop_name")]
		public string ShopName { get; set; }
	}
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Custom.ClientApp.Service.ContractModel.BJJRJ;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;

namespace Mc.Custom.ClientApp.Service
{
    public class BJJRJService
    {
        #region 消息订阅扩展配置相关
        /// <summary>
        /// 开绑卡送积分Key
        /// </summary>
        private static readonly string ExConfig_RewardBonus = "BJJRJ_OpenOrBindingMallCard_RewardBonus";
        /// <summary>
        /// 开绑卡送积分Value
        /// </summary>
        private static string ExConfig_RewardBonus_Value;
        /// <summary>
        /// 开绑卡送积分 - 解析后配置
        /// </summary>
        private static RewardBonusConfigModel ExConfig_RewardBonus_Data;
        #endregion

        public async static Task<BJJRJOpenOrBindingMallCardResponse> OpenOrBindingMallCard(BJJRJOpenOrBindingMallCardRequest request)
        {
            var result = new BJJRJOpenOrBindingMallCardResponse();
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "BJJRJ_OpenOrBindingMallCard_RewardBonus"
            });
            if (config.Code != 1)
            {
                result.Code = 0;
                result.Message = config.Message;
                return result;
            }
            var configData = JsonConvert.DeserializeAnonymousType(config.Data.ConfigValue, new { StartTime = new DateTime(), EndTime = new DateTime(), RuleID = "", OpenRule = 0d, BindingRule = new Dictionary<string, double>() });
            //var configData = JsonConvert.DeserializeObject<Dictionary<string, double>>(config.Data.ConfigValue);
            var now = DateTime.Now;
            if (now >= configData.StartTime && now < configData.EndTime)
            {
                var bonus = 0d;
                var msg = "{0}绑卡奖励{1}积分";
                //绑卡
                if (request.IsBindCard)
                {
                    if (configData.BindingRule.ContainsKey(request.CardTitle))
                    {
                        ////来源为app
                        //if (request.DataSource == Mall.Enum.DataSource.Android || request.DataSource == Mall.Enum.DataSource.IOS)
                        //{
                        bonus = configData.BindingRule[request.CardTitle];
                        //}
                        //else
                        //{
                        //    result.Code = 0;
                        //    result.Message = "非APP渠道，不奖励积分";
                        //}
                    }
                }
                //开卡
                else
                {
                    if (configData.OpenRule > 0)
                    {
                        bonus = configData.OpenRule;
                        msg = "{0}开卡奖励{1}积分";
                    }
                }
                if (bonus > 0)
                {
                    var modifyBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        //业务唯一单号
                        RefID = $"{request.MallID}{configData.RuleID}{request.UID}",
                        BonusTime = DateTime.Now,
                        BonusAction = ClientUser.Enum.BonusAction.Others,
                        Bonus = bonus,
                        Reason = string.Format(msg, request.CardTitle, bonus)
                    });
                    if (modifyBonusResult.Code != 0)
                    {
                        result.Code = modifyBonusResult.Code;
                        result.Message = modifyBonusResult.Message;
                    }
                }
                else
                {
                    result.Message = "不符合奖励条件";
                }
            }
            else
            {
                result.Code = 0;
                result.Message = "开绑卡奖励积分规则已过期";
            }
            return result;
        }
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request)
        {
            var res = await OpenOrBindingMallCard(new ContractModel.BJJRJ.BJJRJOpenOrBindingMallCardRequest()
            {
                MallID = request.MallID,
                UID = request.UID,
                CardTitle = request.CardTitle,
                RefID = request.RefID,
                IsBindCard = request.IsBindCard,
                DataSource = request.DataSource
            });
            return new MQOpenOrBindingMallCardResponse()
            {
                Code = res.Code,
                Message = res.Message,
            };
        }

    }


    public class RewardBonusConfigModel
    {
        /// <summary>
        /// 规则开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 规则结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 规则 - 用于更改送积分订单号
        /// </summary>
        public string RuleID { get; set; }
        /// <summary>
        /// 开卡积分
        /// </summary>
        public double OpenRule { get; set; }
        /// <summary>
        /// 绑卡积分 会员类型名:积分数
        /// </summary>
        public Dictionary<string, double> BindingRule { get; set; }
    }
}

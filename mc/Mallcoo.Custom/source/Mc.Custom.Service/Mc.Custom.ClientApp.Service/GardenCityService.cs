using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class GardenCityService
    {
        private static readonly Dictionary<long, string> _dicShopCode = new Dictionary<long, string>()
        {
            {10431,"M0000057" },
            {10724,"M0000058" },
            {11027,"M0000059" },
            {11026,"M0000060" },
            {11187,"M0000061" },
            {11113,"M0000062" },
            {11217,"M0000063" },
            {11240,"M0000065" },
            {10310,"M0000068" },//测试
        };
        /// <summary>
        /// 花园城开绑卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UID,
                });

                if (user.Code != 1)
                {
                    return new MQOpenOrBindingMallCardResponse()
                    {
                        Code = user.Code,
                        Message = user.Message,
                    };
                }

                string merchantcode = _dicShopCode.ContainsKey(request.Data.MallID) ? _dicShopCode[request.Data.MallID] : "", _sysId = "business_maoku", _buId = "business", _storeId = "business_maoku_000", _secretCode = "hSRurOYaxOjzoeICkvogsbdVaXSdjvZPghSCcxQi";
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = "GardenCity_ShopCode",
                });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    merchantcode = mallExtentionConfig.Data.ConfigValue;
                }
                var mallExtentionConfigList = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest { MallID = 11240 });
                if (mallExtentionConfigList.Code == 1 && mallExtentionConfigList.Data.Any())
                {
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SysId) != null)
                    {
                        _sysId = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SysId)?.ConfigValue;
                    }
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_BuId) != null)
                    {
                        _buId = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_BuId)?.ConfigValue;
                    }
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_StoreId) != null)
                    {
                        _storeId = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_StoreId)?.ConfigValue;
                    }
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SecretCode) != null)
                    {
                        _secretCode = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SecretCode)?.ConfigValue;
                    }
                }
                //var cardConfigResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.Data.MallID });

                var _timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                var data = new
                {
                    transactionUUID = Guid.NewGuid().ToString("N"),
                    sysId = _sysId,
                    buId = _buId,
                    timestamp = _timestamp,
                    sign = DesUtil.MD5EncryptTo32(_secretCode + _timestamp).ToLower(),
                    merchantId = merchantcode,
                    storeId = _storeId,
                    buMemberId = request.Data.CardNo,
                    mobile = request.Data.Mobile,
                    registChannel = "1",
                    nickName = request.Data.UserName,
                    name = request.Data.UserName,
                    gender = request.Data.Gender.GetValue().ToGenderMF("1", "0", "2"),
                    brithday = request.Data.Birthday.StringToDateTimeToStr("yyyy-MM-dd"),
                    credentialsType = "1",
                    credentialsNum = user.Data.IDNum,
                    realNameStatus = !string.IsNullOrEmpty(user.Data.IDNum) ? "1" : "2",
                    marriage = user.Data.Marital.GetValue().ToString().ToMarriageString("20", "10", "30"),
                    carrer = user.Data.Business,
                    address = user.Data.Address,
                    email = user.Data.Email,
                    education = user.Data.Education.HasValue ? ToEducationString(user.Data.Education.GetValue().ToString()) : "",
                    incomeLevel = user.Data.Income.HasValue ? ToIncomeLevel(user.Data.Income.GetValue().ToString()) : ""
                };
                var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ThirdMembersRegister",
                    Args = new List<string>()
                    {
                      data.ToJson()
                    }
                })).ConfigureAwait(false);
                return new MQOpenOrBindingMallCardResponse() { Code = response.Code, Message = response.Message };

            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = ex.Message };
            }
        }

        private static string GardenCity_SysId = "GardenCity_SysId";
        private static string GardenCity_BuId = "GardenCity_BuId";
        private static string GardenCity_SecretCode = "GardenCity_SecretCode";
        private static string GardenCity_StoreId = "GardenCity_StoreId";
        /// <summary>
        /// 花园城完善会员资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQPerfectUserInfo(MQPerfectUserInfoRequest request)
        {
            try
            {
                if (request.Data.IsFromOpenCard)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "来自开卡不同步" };
                }
                //获取用户信息
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID,
                });
                if (user.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = user.Code,
                        Message = user.Message,
                    };
                }
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });

                string merchantcode = _dicShopCode.ContainsKey(request.Data.MallID) ? _dicShopCode[request.Data.MallID] : "", _sysId = "business_maoku", _buId = "business", _storeId = "business_maoku_000", _secretCode = "hSRurOYaxOjzoeICkvogsbdVaXSdjvZPghSCcxQi";
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.Data.MallID, ConfigKey = GardenCity_SecretCode });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    merchantcode = mallExtentionConfig.Data.ConfigValue;
                }
                var mallExtentionConfigList = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest { MallID = 11240 });
                if (mallExtentionConfigList.Code == 1 && mallExtentionConfigList.Data.Any())
                {
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SysId) != null)
                    {
                        _sysId = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SysId)?.ConfigValue;
                    }
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_BuId) != null)
                    {
                        _buId = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_BuId)?.ConfigValue;
                    }
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_StoreId) != null)
                    {
                        _storeId = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_StoreId)?.ConfigValue;
                    }
                    if (mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SecretCode) != null)
                    {
                        _secretCode = mallExtentionConfigList.Data.FirstOrDefault(f => f.ConfigKey == GardenCity_SecretCode)?.ConfigValue;
                    }
                }
                //var cardConfigResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.Data.MallID });

                var _timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                var data = new
                {
                    transactionUUID = Guid.NewGuid().ToString("N"),
                    sysId = _sysId,
                    buId = _buId,
                    timestamp = _timestamp,
                    sign = DesUtil.MD5EncryptTo32(_secretCode + _timestamp).ToLower(),
                    merchantId = merchantcode,
                    storeId = _storeId,
                    buMemberId = mallCard.Data.CardNo,
                    mobile = mallCard.Data.Mobile,
                    registChannel = "1",
                    nickName = user.Data.NickName,
                    name = user.Data.UserName,
                    gender = user.Data.Gender_New.GetValue().ToGenderMF("1", "0", "2"),
                    brithday = user.Data.Birthday.DateTimeToString(),
                    credentialsType = "1",
                    credentialsNum = user.Data.IDNum,
                    realNameStatus = !string.IsNullOrEmpty(user.Data.IDNum) ? "1" : "2",
                    marriage = user.Data.Marital.GetValue().ToString().ToMarriageString("20", "10", "30"),
                    carrer = user.Data.Business,
                    address = user.Data.Address,
                    email = user.Data.Email,
                    education = user.Data.Education.HasValue ? ToEducationString(user.Data.Education.GetValue().ToString()) : "",
                    incomeLevel = user.Data.Income.HasValue ? ToIncomeLevel(user.Data.Income.GetValue().ToString()) : ""
                };
                var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ThirdMembersRegister",
                    Args = new List<string>()
                    {
                      data.ToJson()
                    }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = response.Code, Message = response.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }

        public static string ToEducationString(string education)
        {
            switch (education)
            {
                case "0":
                    return "2";
                case "1":
                    return "3";
                case "3":
                    return "4";
                case "2":
                    return "5";
                case "4":
                    return "6";
                case "5":
                    return "7";
                default:
                    return "8";
            }
        }
        public static string ToIncomeLevel(string income)
        {
            switch (income)
            {
                case "0":
                    return "1";
                case "1":
                    return "2";
                case "2":
                    return "3";
                case "3":
                    return "4";
                case "4":
                    return "5";
                case "5":
                    return "6";
                default:
                    return "";
            }
        }
    }

}

using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.QROpenMallCard;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HFWK;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using Mc.Mall.Code;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class HFWKService
    {
        /// <summary>
        /// 二维码开卡配置
        /// </summary>
        private string QROpenMallCard_CardTypeConfigKey = "QROpenMallCard_CardType";
        /// <summary>
        /// 业主认证
        /// </summary>
        private string OwnerCertification_ConfigKey = "OwnerCertification_Config";
        /// <summary>
        /// 业主认证卡等级配置
        /// </summary>
        private string OwnerCertification_CardTypeConfigKey = "OwnerCertification_CardType";
        private static QROpenMallCardInfoRepo qrOpenMallCardInfoRepo => RepositoryContainer.Resolve<QROpenMallCardInfoRepo>();
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendRegVCode(CheckCodeRequest request)
        {
            if (request == null)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            //检查手机号是否已注册
            var checkResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckUserByMobileForRegisterAsync(new CheckUserByMobileCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            });
            if (checkResult.Code == (int)CodeEnum.Success)
            {
                //
                if (checkResult.Data.IsMobileHas == true)
                {
                    //Code:314
                    return new ContractModel.ResponseModel() { Code = (int)CodeEnum.UserPhoneIsRegistered };
                }
            }
            var sendSMSCodeReq = new SendSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = ClientUser.Enum.SMSType.Register };
            var sendSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(sendSMSCodeReq);
            if (sendSMSCodeRes.Code != (int)CodeEnum.Success)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = sendSMSCodeRes.Message };

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyRegVCode(CheckCodeRequest request)
        {
            if (request == null)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            var verSMSCodeReq = new VerSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = ClientUser.Enum.SMSType.Register, VCode = request.Code };
            var verSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(verSMSCodeReq);
            if (verSMSCodeRes.Code != (int)CodeEnum.Success)
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = verSMSCodeRes.Message };

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> OpenMallCard(OpenMallCardRequest request)
        {
            var card = await MemberCardService.GetCardNoQROpenByCard(request.MallID, request.q);
            //验证有效性
            if (card == null || string.IsNullOrEmpty(card.CardNo))
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "参数验证失败" };
            }
            //验证是否过期
            if (card.IsUse == true)
            {
                return new ContractModel.ResponseModel() { Code = 2, Message = "已使用" };
            }
            //return new ContractModel.ResponseModel();
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1)
            {
                return new ContractModel.ResponseModel() { Code = user.Code, Message = user.Message };
            }

            //获取卡级配置
            var configResult = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = QROpenMallCard_CardTypeConfigKey
            });
            if (configResult.Code != 1)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "未配置扫码开卡" };
            }
            string[] configValues = configResult.Data.ConfigValue.Split(',');
            if (configValues.Length != 2)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "扫码开卡配置错误" };
            }
            long cardTypeID = 0;
            long.TryParse(configValues[0], out cardTypeID);
            if (cardTypeID == 0)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "扫码开卡配置错误" };
            }
            //备注1：子女生日
            //备注2：结婚纪念日
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new CreateMallCardForOpenRequest()
            {
                MallID = request.MallID,
                CardNo = card.CardNo,
                MemberCardConfigID = cardTypeID,
                DataSource = request.DataSource,
                Mobile = user.Data.Mobile,
                UserInfo = $"{{\"UserID\":{request.UID},\"UserName\":\"{request.UserName}\",\"Gender\":{request.Gender},\"Birthday\":\"{request.Birthday}\",\"HasChildren\":{request.HasChildren},\"Address\":\"{request.Address}\",\"CarNO\":\"{request.Plate}\",\"Remark1\":\"{request.ChildrenBirthday}\",\"Remark2\":\"{request.WeddingAnniversary}\"}}",
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData
            });
            if (res.Code == 1)
            {
                //更新二维码信息
                await qrOpenMallCardInfoRepo.UseOne(request.MallID, card.ID, request.UID, user.Data.Mobile);
            }
            return new ContractModel.ResponseModel() { Code = res.Code, Message = res.Message };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OwnerValidCheck(long mallId, long uid)
        {
            //获取用户的会员信息
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = mallId,
                UserID = uid
            });
            if (mallcard.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = mallcard.Code,
                    Data = false,
                    Message = mallcard.Message,
                };
            }

            //获取会员卡升级配置
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = OwnerCertification_CardTypeConfigKey
            });
            if (configRes.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = configRes.Code,
                    Message = "未配置业主认证功能"
                };
            }
            Dictionary<long, long> mallCardTypeConfigs = new Dictionary<long, long>();
            try
            {
                mallCardTypeConfigs = JsonConvert.DeserializeObject<Dictionary<long, long>>(configRes.Data.ConfigValue);
            }
            catch (Exception)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = 0,
                    Message = "业主认证功能配置错误"
                };
            }
            //if (!mallCardTypeConfigs.ContainsKey(mallcard.Data.CardTypeID.Value))
            //{
            //    return new ContractModel.ResponseModel<bool>()
            //    {
            //        Code = 0,
            //        Message = "业主认证功能配置错误"
            //    };
            //}

            //是否已为友邻卡
            if (mallCardTypeConfigs.Values.Contains(mallcard.Data.CardTypeID.Value))
            {
                return new ContractModel.ResponseModel<bool>() { Data = true };
            }

            return new ContractModel.ResponseModel<bool>() { Data = false };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OwnerValid(long mallId, long uid)
        {
            //获取用户的会员信息
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = mallId,
                UserID = uid
            });
            if (mallcard.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = mallcard.Code,
                    Data = false,
                    Message = mallcard.Message,
                };
            }

            //获取会员卡升级配置
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = OwnerCertification_CardTypeConfigKey
            });
            if (configRes.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = configRes.Code,
                    Message = "未配置业主认证功能"
                };
            }
            Dictionary<long, long> mallCardTypeConfigs = new Dictionary<long, long>();
            try
            {
                mallCardTypeConfigs = JsonConvert.DeserializeObject<Dictionary<long, long>>(configRes.Data.ConfigValue);
            }
            catch (Exception)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = 0,
                    Message = "业主认证功能配置错误"
                };
            }
            if (!mallCardTypeConfigs.ContainsKey(mallcard.Data.CardTypeID.Value))
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = 0,
                    Message = "业主认证功能配置错误"
                };
            }

            //认证接口

            var anyRes = await QuerySpecialTag(mallId, mallcard.Data.Mobile);

            //升级卡
            if (anyRes.Code == 1 && anyRes.Data == true)
            {
                //会员卡升级为对应友邻卡
                var updateRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest()
                {
                    MallID = mallId,
                    UID = uid,
                    UpdateDic = new Dictionary<string, string>() { { "MemberCardConfigID", mallCardTypeConfigs[mallcard.Data.CardTypeID.Value] + "" } }
                });

                if (updateRes.Code == 1)
                {
                    return new ContractModel.ResponseModel<bool>() { Code = 1, Data = true };
                }
                else
                {
                    return new ContractModel.ResponseModel<bool>() { Code = updateRes.Code, Message = updateRes.Message };
                }

            }

            return anyRes;
        }

        //业主认证
        private async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> QuerySpecialTag(long mallId, string mobile)
        {
            //获取业主认证配置
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = OwnerCertification_ConfigKey
            });
            if (configRes.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = configRes.Code,
                    Message = "未配置业主认证功能"
                };
            }
            string[] configs = new string[6];
            try
            {
                configs = configRes.Data.ConfigValue.Split(',');
            }
            catch (Exception)
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = 0,
                    Message = "业主认证功能配置错误"
                };
            }

            DateTime now = DateTime.Now;
            string appId = configs[0];// "fwj";
            string domain = configs[1];//"fwj";
            string userDomain = configs[2];// "fwjEngineer";
            //string appId = "hfwk";
            //string domain = "hfwk";
            //string userDomain = "hfwkBiz";
            string appSecret = configs[3];// "#dtyunxi-vanke#";
            string version = configs[4];// "2.0";
            string tenantId = configs[5];// "1";
            string signMethod = "md5";
            string timestamp = (long)(now - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalMilliseconds + "";
            string reqId = appId + timestamp;
            string timestampStr = now.ToString("yyyy-MM-dd HH:mm:ss");
            var requestJsonStr = $"{{\"phoneNumber\":\"{mobile}\",\"tags\":[\"vankeHouseOwner\"]}}";
            requestJsonStr = JsonConvert.SerializeObject(new { phoneNumber = mobile, tags = new[] { "vankeHouseOwner" } });
            var signData = new SortedDictionary<string, string>();
            signData.Add("appId", appId);
            signData.Add("v", version);
            signData.Add("reqId", reqId);
            signData.Add("bizParam", requestJsonStr);
            signData.Add("ticket", "");
            signData.Add("timestamp", timestampStr);
            signData.Add("signMethod", signMethod);
            signData.Add("domain", domain);
            signData.Add("userDomain", userDomain);
            signData.Add("tenantId", tenantId);
            //requestJsonStr = requestJsonStr.Replace("\"", "\\\"");
            requestJsonStr = System.Web.HttpUtility.UrlEncode(requestJsonStr);
            var sign = SignByMD5(signData, appSecret);
            var res = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any((mallId), "QuerySpecialTag", new List<string> {
                appId,
                version,
                reqId,
                "",
                timestampStr,
                sign,
                requestJsonStr,
                signMethod,
                domain,
                userDomain,
                tenantId
            })).ConfigureAwait(false);
            var anyResClass = new { code = "", msg = "", data = new { tagResultMap = new { vankeHouseOwner = false } } };
            var anyRes = JsonConvert.DeserializeAnonymousType(res.d.Response, anyResClass);
            if (res.m == 1)
            {
                if (anyRes.code == "000000")
                {
                    //var anyResultData = new { tagResultMap = new { vankeHouseOwner = false } };
                    //return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>() { Data = anyResultData.tagResultMap.vankeHouseOwner };
                    return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>() { Data = anyRes.data.tagResultMap.vankeHouseOwner };
                }
                else
                {
                    return new ContractModel.ResponseModel<bool>() { Code = 0, Message = anyRes.msg };
                }
            }
            return new ContractModel.ResponseModel<bool>() { Code = 0, Message = res._e };
        }

        private string SignByMD5(SortedDictionary<string, string> datas, string secret)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(secret);
            foreach (var item in datas)
            {
                if (string.IsNullOrEmpty(item.Value))
                {
                    continue;
                }
                sb.Append(item.Key).Append(item.Value);
            }
            sb.Append(secret);
            return Mc.Util.EncryptHelper.MD5EncryptTo32(sb.ToString()).ToUpper();
        }
    }
}

using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.GHHL;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.ClientApp.Service.ContractModel.Lease;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.Entity.HL;
using Mc.Custom.Entity.Point;
using Mc.Custom.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Senparc.NeuChar.NeuralSystems;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Bson.Serialization.Serializers.SerializerHelper;

namespace Mc.Custom.ClientApp.Service
{
    public class HLService : BaseBusiness
    {

        #region 恒隆会员信息
        //恒隆会员信息
        public async Task<GetMemberProfileResponse> GetMemberProfile(GetMemberProfileRequest request)
        {
            if (request.UID < 0)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
            };
            request.CheckMemberKey = user.Data.Mobile;


            var cardList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest
            {
                MallID = request.MallID
            });

            //获取线上会员卡相关信息，如果线上无卡，且，线下有卡，则静默绑卡 19.6.11
            //var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
            //var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (string.IsNullOrWhiteSpace(request.CheckMemberKey))
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = "获取用户信息异常" };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberProfile",
                Args = new List<string> { request.CheckMemberKey }
            })).ConfigureAwait(false);
            GetMemberProfileModel bindResObj = new GetMemberProfileModel();
            var mallcard = await GetMallCard(request);
            bindResObj.mallcard = mallcard;
            if (member.Code != (int)CodeEnum.Success || member.Data == null)
            {
                if (member.Code == 10050001)
                {
                    return new GetMemberProfileResponse { Code = member.Code, Message = member.Message, Data = bindResObj };
                }
                if (member.Code == -1 || member.Message.Contains("接口被禁用"))
                {
                    return new GetMemberProfileResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
                }
                return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
            }

            try
            {
                bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetMemberProfileModel>(member.Data);
                bindResObj.mallcard = mallcard;
                if (bindResObj.ReturnCode == 10050001)
                {
                    return new GetMemberProfileResponse { Code = bindResObj.ReturnCode, Message = bindResObj.ReturnMessage, Data = bindResObj };
                }
                if (bindResObj.MemberProfile == null)
                {
                    return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = bindResObj.ReturnMessage, Data = bindResObj };
                }
                if (cardList.Code == (int)CodeEnum.Success)
                {
                    bindResObj.MemberCardList = cardList.Data.Select(e =>
                    {
                        return new MemberCardLevelModel
                        {
                            CardLevel = Convert.ToInt32(e.CardLevel),
                            Code = e.Code,
                            ID = e.ID,
                            Photo = e.Photo,
                            Title = e.Title
                        };
                    }).ToList();
                }

                //如果线上无卡，且，线下有卡，则静默绑卡19.6.11
                //if (mallCardRes.Code != 1 && bindResObj.MemberType == 1)
                //{
                //    MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
                //    {
                //        UserInfo = "",
                //        MallCardPostCModel = new MallCardPostCModel()
                //        {
                //            MallID = request.MallID,
                //            Mobile = request.CheckMemberKey,
                //            UID = request.UID,
                //            DataSource = (Mall.Enum.DataSource)3,
                //            RefID = bindResObj.MemberProfile.DigitalCardNumber,
                //            OauthID = request.OpenID,
                //        }
                //    };

                //    var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);
                //    if (userResponse.Code == 407)//会员卡开卡中
                //    {
                //        await ReCreateMallcard(request);
                //    }
                //}
                return new GetMemberProfileResponse { Code = 1, Data = bindResObj, Message = member.Message };
            }
            catch (Exception)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
            }

        }

        //恒隆会员信息
        public async Task<GetMemberProfileResponse> GetMemberProfileV2(GetMemberProfileRequest request)
        {
            if (request.UID < 0)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
            };
            request.CheckMemberKey = user.Data.Mobile;


            if (string.IsNullOrWhiteSpace(request.CheckMemberKey))
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = "获取用户信息异常" };
            }

            GetMemberProfileModel bindResObj = new GetMemberProfileModel();
            var mallcard = await GetMallCard(request);
            bindResObj.mallcard = mallcard;
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberProfile",
                Args = new List<string> { request.CheckMemberKey }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success || member.Data == null)
            {
                if (member.Code == 10050001)
                {
                    return new GetMemberProfileResponse { Code = member.Code, Message = member.Message, Data = bindResObj };
                }
                if (member.Code == -1 || member.Message.Contains("接口被禁用"))
                {
                    return new GetMemberProfileResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
                }
                return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
            }

            try
            {
                bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetMemberProfileModel>(member.Data);
                bindResObj.mallcard = mallcard;

                if (bindResObj.ReturnCode == 10050001)
                {
                    return new GetMemberProfileResponse { Code = bindResObj.ReturnCode, Message = bindResObj.ReturnMessage, Data = bindResObj };
                }
                if (bindResObj.MemberProfile == null)
                {
                    return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = bindResObj.ReturnMessage, Data = bindResObj };
                }
                return new GetMemberProfileResponse { Code = 1, Data = bindResObj, Message = member.Message };
            }
            catch (Exception)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
            }
        }

        private async Task<MallcooMallCardInfo> GetMallCard(GetMemberProfileRequest request)
        {
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                Mobile = request.CheckMemberKey,
                MallID = request.MallID
            });
            if (mallcardRes.Code == 1)
            {
                var Data = Mc.Util.ModelConverter.ConvertObject<MallCardCModel, MallcooMallCardInfo>(mallcardRes.Data);
                return Data;
            }
            //if (mallcardRes.Data != null) {
            //    var Data = Mc.Util.ModelConverter.ConvertObject<MallCardCModel, MallcooMallCardInfo>(mallcardRes.Data);
            //    return Data;
            //}
            return null;
        }

        #region GetMemberProfileV3 => GetMemberProfile 接口升级，返回猫酷线上卡开卡状态
        /// <summary>
        ///         //恒隆会员信息V3
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberProfileResponse> GetMemberProfileV3(GetMemberProfileRequest request)
        {
            if (request.UID < 0)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
            };
            request.CheckMemberKey = user.Data.Mobile;


            if (string.IsNullOrWhiteSpace(request.CheckMemberKey))
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.ParamsError, Message = "获取用户信息异常" };
            }

            //商场卡级
            var cardList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest
            {
                MallID = request.MallID
            });
            //商场线上会员
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                Mobile = request.CheckMemberKey,
                MallID = request.MallID
            });
            //商场线下会员
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberProfile",
                Args = new List<string> { request.CheckMemberKey }
            })).ConfigureAwait(false);

            GetMemberProfileModel bindResObj = new GetMemberProfileModel();

            if (member.Code != (int)CodeEnum.Success || member.Data == null)
            {

                if (mallcardRes.Code == 1 && mallcardRes.Data != null)
                {
                    var Data = Mc.Util.ModelConverter.ConvertObject<MallCardCModel, MallcooMallCardInfo>(mallcardRes.Data);
                    bindResObj.mallcard = Data;
                }

                if (member.Code == 10050001)
                {
                    return new GetMemberProfileResponse { Code = member.Code, Message = member.Message, Data = bindResObj };
                }
                if (member.Code == -1 || member.Message.Contains("接口被禁用"))
                {
                    return new GetMemberProfileResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
                }
                return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
            }

            try
            {
                bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetMemberProfileModel>(member.Data);
                if (mallcardRes.Code == 1 && mallcardRes.Data != null)
                {
                    var Data = Mc.Util.ModelConverter.ConvertObject<MallCardCModel, MallcooMallCardInfo>(mallcardRes.Data);
                    bindResObj.mallcard = Data;
                }

                if (bindResObj.ReturnCode == 10050001)
                {
                    return new GetMemberProfileResponse { Code = bindResObj.ReturnCode, Message = bindResObj.ReturnMessage, Data = bindResObj };
                }
                if (bindResObj.MemberProfile == null)
                {
                    return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = bindResObj.ReturnMessage, Data = bindResObj };
                }

                //updateUserRemark(request.MallID, bindResObj.MemberProfile.MallId, request.UID, user.Data.Remark20);
                if (cardList.Code == (int)CodeEnum.Success)
                {
                    bindResObj.MemberCardList = cardList.Data.Select(e =>
                    {
                        return new MemberCardLevelModel
                        {
                            CardLevel = Convert.ToInt32(e.CardLevel),
                            Code = e.Code,
                            ID = e.ID,
                            Photo = e.Photo,
                            Title = e.Title
                        };
                    }).ToList();
                }

                return new GetMemberProfileResponse { Code = 1, Data = bindResObj, Message = member.Message };
            }
            catch (Exception)
            {
                return new GetMemberProfileResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message, Data = bindResObj };
            }

        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mpMallId"></param>
        /// <param name="userId"></param>
        /// <param name="remark20"></param>
        public async void updateUserRemark(long mallId, long mpMallId, long userId, string remark20)
        {
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = 10000, ConfigKey = "Custom_HL_CommonConfig" });
            if (config != null && config.Data != null)
            {
                var configObj = config.Data.ConfigValue.ToJsonObject<CommonConfigResponseData>();

                if (configObj != null && configObj.HengLongGroup != null && configObj.HengLongGroup.Any())
                {
                    var targetMall = configObj.HengLongGroup.FirstOrDefault(item =>
                        item.MallCode == mpMallId);

                    if (targetMall != null)
                    {
                        var targetMallId = targetMall.MallID;
                        if (!targetMallId.ToString().Equals(remark20))
                        {
                            var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
                            {
                                UserInfo = $"{{\"Remark20\":\"{targetMallId}\"}}",
                                UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                                {
                                    MallID = mallId,
                                    ID = userId
                                }
                            };
                            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);
                            if (userResponse.Code == 1)
                            {

                            }
                        }
                    }
                }
            }
        }
        #endregion
        /// <summary>
        ///
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberBirthdayResponse> GetMemberBirthday(GetMemberProfileRequest request)
        {
            if (request.UID < 0)
            {
                return new GetMemberBirthdayResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetMemberBirthdayResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
            };
            request.CheckMemberKey = user.Data.Mobile;

            if (string.IsNullOrWhiteSpace(request.CheckMemberKey))
            {
                return new GetMemberBirthdayResponse { Code = (int)CodeEnum.ParamsError, Message = "获取用户信息异常" };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberProfile",
                Args = new List<string> { request.CheckMemberKey }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success || member.Data == null)
            {
                if (member.Code == -1 || member.Message.Contains("接口被禁用"))
                {
                    return new GetMemberBirthdayResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
                }
                return new GetMemberBirthdayResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }

            try
            {
                var memberProfile = Newtonsoft.Json.JsonConvert.DeserializeObject<GetMemberProfileModel>(member.Data);
                if (memberProfile != null && memberProfile.MemberProfile != null)
                {
                    var memberData = memberProfile.MemberProfile;
                    if (!string.IsNullOrEmpty(memberProfile.MemberProfile.BirthYear) && !string.IsNullOrEmpty(memberProfile.MemberProfile.BirthMonth) && !string.IsNullOrEmpty(memberProfile.MemberProfile.BirthDay))
                    {
                        //生日 计算 年龄
                        string birthday = memberProfile.MemberProfile.BirthYear + "-" + memberProfile.MemberProfile.BirthMonth + "-" + memberProfile.MemberProfile.BirthDay;// "2009-1-1";
                        DateTime birthdate = DateTime.ParseExact(birthday, "yyyy-M-d", null);
                        DateTime today = DateTime.Today;
                        int age = today.Year - birthdate.Year;
                        if (birthdate > today.AddYears(-age))
                        {
                            age--;
                        }
                        if (age < 14)
                        {
                            var result = new GetMemberBirthdayModel();

                            //查询 提示文案配置
                            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                            {
                                MallID = request.MallID,
                                ConfigKey = "HL_CheckAgeMessageConfig",
                            });
                            if (configRes.Code == 1 && !string.IsNullOrEmpty(configRes.Data.ConfigValue))
                            {
                                var configValue = configRes.Data.ConfigValue;

                                try
                                {
                                    var keys = JsonConvert.DeserializeObject<Dictionary<string, string>>(configValue);

                                    if (keys.ContainsKey("messageContent"))
                                    {
                                        result.MessageContent = keys["messageContent"];
                                    }
                                    if (keys.ContainsKey("messageTitle"))
                                    {
                                        result.MessageTitle = keys["messageTitle"];
                                    }
                                    if (keys.ContainsKey("confirmText"))
                                    {
                                        result.ConfirmText = keys["confirmText"];
                                    }
                                }
                                catch (Exception)
                                {
                                }

                            }
                            return new GetMemberBirthdayResponse { Code = 1, Message = "用户年龄不达标", Data = result };

                        }
                        else
                        {
                            return new GetMemberBirthdayResponse { Code = 1, Message = "用户年龄达标" };
                        }
                    }
                }
                return new GetMemberBirthdayResponse { Code = (int)CodeEnum.ParamsError, Message = "获取用户年龄异常" };
            }
            catch (Exception)
            {
                return new GetMemberBirthdayResponse { Code = (int)CodeEnum.Fail, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }
        }

        #endregion

        #region 验证准会员
        //恒隆2.25.验证准会员
        public async Task<RegisterPreMemberResponse> RegisterVerifyPreMember(RegisterPreMemberRequest request)
        {
            if (request.Country != null && request.Country != "" && request.Country == "1037")
            {
                if (request.Province == null || request.Province == "")
                {
                    return new RegisterPreMemberResponse { Code = 0, Message = "省不能为空" };
                }
                if (request.City == null || request.City == "")
                {
                    return new RegisterPreMemberResponse { Code = 0, Message = "市不能为空" };
                }

                if (request.Province == "110000" || request.Province == "120000" || request.Province == "310000" || request.Province == "500000")
                {
                    request.City = request.Province;
                }
            }

            //新增 验证准会员 步骤
            var verify = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "VerifyPreMember",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (verify.Code != (int)CodeEnum.Success)
                return new RegisterPreMemberResponse { Code = 9402, Message = verify.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : verify.Message };

            var veriftyData = Newtonsoft.Json.JsonConvert.DeserializeObject<RegisterPreMemberModel>(verify.Data);
            if (veriftyData != null)
            {
                //操作成功，返回值0
                if (veriftyData.ReturnCode == 0)
                {
                    //值为1表示已存在与传入的手机号或电子邮箱对应的会员记录，
                    //值为2表示已存在与传入的手机号或电子邮箱对应的准会员记录
                    //值为0表示不存在与传入的信息对应的会员或准会员记录。
                    if (veriftyData.ExistMember != 0)
                    {
                        return new RegisterPreMemberResponse { Code = 9402, Message = veriftyData.ReturnMessage };
                    }
                }
                else
                {
                    return new RegisterPreMemberResponse { Code = 9402, Message = veriftyData.ReturnMessage.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : veriftyData.ReturnMessage };
                }
            }

            RegisterPreMemberModel bindResObj = null;
            string msg = string.Empty;
            if (request.OpenCard)
            {
                Dictionary<string, object> userinfo = new Dictionary<string, object>();
                userinfo.Add("Remark1", request.FirstName);
                userinfo.Add("Remark2", request.LastName);
                userinfo.Add("Remark3", request.Gender);
                userinfo.Add("Remark4", request.CertificateType);
                userinfo.Add("Remark5", request.CertificateCode);
                userinfo.Add("Remark7", $"{{\"ProvinceID\":\"{request.Country}\",\"CityID\":\"{request.Province}\",\"DistrictsID\":\"{request.City}\"}}");
                userinfo.Add("Birthday", request.BirthDate);
                //添加测试 商场mallid 10008,10232,10296
                var listMallid = new List<long>() { 10008, 10232, 10296, 10127, 10209, 10208, 10126, 10086, 10132, 10243, 10205, 10207, 10211, 11053, 11092, 10131, 10087, 10206, 10210, 10202, 10204, 11407, 11408 };
                if (listMallid.Contains(request.MallID))
                {
                    userinfo = new Dictionary<string, object>();

                    userinfo.Add("Remark1", request.FirstName);
                    userinfo.Add("Remark2", request.LastName);
                    userinfo.Add("Remark3", request.Gender);
                    userinfo.Add("Remark4", request.CertificateType);
                    userinfo.Add("Remark5", request.CertificateCode);
                    userinfo.Add("Remark6", request.Country);
                    userinfo.Add("Remark7", $"{{\"ProvinceID\":\"{request.Province}\",\"CityID\":\"{request.City}\",\"DistrictsID\":\"{request.Districts}\"}}");
                    userinfo.Add("Birthday", request.BirthDate);

                }
                var openCardResp = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new CreateMallCardForOpenRequest()
                {
                    UserInfo = userinfo.ToJson(),
                    Mobile = request.MobileNumber,
                    MallID = request.MallID,
                    BusinessSourceData = request.BusinessSourceData,
                    BusinessSourceID = request.BusinessSourceID
                });
                return new RegisterPreMemberResponse { Code = openCardResp.Code, Message = openCardResp.Message };
            }
            else
            {
                var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "RegisterPreMember",
                    Args = new List<string> { request.ToJson() }
                })).ConfigureAwait(false);

                if (member.Code != (int)CodeEnum.Success)
                    return new RegisterPreMemberResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

                bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<RegisterPreMemberModel>(member.Data);
                msg = member.Message;
            }
            return new RegisterPreMemberResponse { Code = 1, Data = bindResObj, Message = msg };

        }

        public async Task<RegisterPreMemberResponse> RegisterVerifyPreMemberV2(RegisterPreMemberRequest request)
        {
            if (request.Country != null && request.Country != "" && request.Country == "1037")
            {
                if (request.Province == null || request.Province == "")
                {
                    return new RegisterPreMemberResponse { Code = 0, Message = "省不能为空" };
                }
                if (request.City == null || request.City == "")
                {
                    return new RegisterPreMemberResponse { Code = 0, Message = "市不能为空" };
                }

                if (request.Province == "110000" || request.Province == "120000" || request.Province == "310000" || request.Province == "500000")
                {
                    request.City = request.Province;
                }
            }

            //新增 验证准会员 步骤
            var verify = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "VerifyPreMember",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (verify.Code != (int)CodeEnum.Success)
                return new RegisterPreMemberResponse { Code = 9402, Message = verify.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : verify.Message };

            var veriftyData = Newtonsoft.Json.JsonConvert.DeserializeObject<RegisterPreMemberModel>(verify.Data);
            if (veriftyData != null)
            {
                //操作成功，返回值0
                if (veriftyData.ReturnCode == 0)
                {
                    //值为1表示已存在与传入的手机号或电子邮箱对应的会员记录，
                    //值为2表示已存在与传入的手机号或电子邮箱对应的准会员记录
                    //值为0表示不存在与传入的信息对应的会员或准会员记录。
                    if (veriftyData.ExistMember != 0)
                    {
                        return new RegisterPreMemberResponse { Code = 9402, Message = veriftyData.ReturnMessage };
                    }
                }
                else
                {
                    return new RegisterPreMemberResponse { Code = 9402, Message = veriftyData.ReturnMessage.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : veriftyData.ReturnMessage };
                }
            }

            RegisterPreMemberModel bindResObj = null;
            string msg = string.Empty;
            if (request.OpenCard)
            {
                Dictionary<string, object> userinfo = new Dictionary<string, object>();
                userinfo.Add("Remark1", request.FirstName);
                userinfo.Add("Remark2", request.LastName);
                userinfo.Add("Remark3", request.Gender);
                userinfo.Add("Remark4", request.CertificateType);
                userinfo.Add("Remark5", request.CertificateCode);
                userinfo.Add("Remark7", $"{{\"ProvinceID\":\"{request.Country}\",\"CityID\":\"{request.Province}\",\"DistrictsID\":\"{request.City}\"}}");
                userinfo.Add("Birthday", request.BirthDate);
                //添加测试 商场mallid 10008,10232,10296
                var listMallid = new List<long>() { 10008, 10232, 10296, 10127, 10209, 10208, 10126, 10086, 10132, 10243, 10205, 10207, 10211, 11053, 11092, 10131, 10087, 10206, 10210, 10202, 10204, 11407, 11408 };
                if (listMallid.Contains(request.MallID))
                {
                    userinfo = new Dictionary<string, object>();

                    userinfo.Add("Remark1", request.FirstName);
                    userinfo.Add("Remark2", request.LastName);
                    userinfo.Add("Remark3", request.Gender);
                    userinfo.Add("Remark4", request.CertificateType);
                    userinfo.Add("Remark5", request.CertificateCode);
                    userinfo.Add("Remark6", request.Country);
                    userinfo.Add("Remark7", $"{{\"ProvinceID\":\"{request.Province}\",\"CityID\":\"{request.City}\",\"DistrictsID\":\"{request.Districts}\"}}");
                    userinfo.Add("Birthday", request.BirthDate);
                }
                MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
                {
                    UserInfo = userinfo.ToJson(),
                    MallCardPostCModel = new MallCardPostCModel()
                    {
                        MallID = request.MallID,
                        Mobile = request.MobileNumber,
                        BusinessSourceData = request.BusinessSourceData,
                        BusinessSourceID = request.BusinessSourceID,
                        InvitedUID = request.InvitedUID,
                        DataSource = (Mall.Enum.DataSource)request.DataSource
                    }
                };
                var openCardResp = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);
                return new RegisterPreMemberResponse { Code = openCardResp.Code, Message = openCardResp.Message };
            }
            else
            {
                var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "RegisterPreMember",
                    Args = new List<string> { request.ToJson() }
                })).ConfigureAwait(false);

                if (member.Code != (int)CodeEnum.Success)
                    return new RegisterPreMemberResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

                bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<RegisterPreMemberModel>(member.Data);
                msg = member.Message;
            }
            return new RegisterPreMemberResponse { Code = 1, Data = bindResObj, Message = msg };

        }

        #endregion


        #region 注册准会员
        //恒隆2.26.注册准会员
        public async Task<RegisterPreMemberResponse> RegisterPreMember(RegisterPreMemberRequest request)
        {
            if (request.Country != null && request.Country != "" && request.Country == "1037")
            {
                if (request.Province == null || request.Province == "")
                {
                    return new RegisterPreMemberResponse { Code = 0, Message = "省不能为空" };
                }
                if (request.City == null || request.City == "")
                {
                    return new RegisterPreMemberResponse { Code = 0, Message = "市不能为空" };
                }

                if (request.Province == "110000" || request.Province == "120000" || request.Province == "310000" || request.Province == "500000")
                {
                    request.City = request.Province;
                }
            }
            RegisterPreMemberModel bindResObj = null;
            string msg = string.Empty;
            if (request.OpenCard)
            {
                Dictionary<string, object> userinfo = new Dictionary<string, object>();
                userinfo.Add("Remark1", request.FirstName);
                userinfo.Add("Remark2", request.LastName);
                userinfo.Add("Remark3", request.Gender);
                userinfo.Add("Remark4", request.CertificateType);
                userinfo.Add("Remark5", request.CertificateCode);
                userinfo.Add("Remark7", $"{{\"ProvinceID\":\"{request.Country}\",\"CityID\":\"{request.Province}\",\"DistrictsID\":\"{request.City}\"}}");
                userinfo.Add("Birthday", request.BirthDate);
                //添加测试 商场mallid 10008,10232,10296
                var listMallid = new List<long>() { 10008, 10232, 10296, 10127, 10209, 10208, 10126, 10086, 10132, 10243, 10205, 10207, 10211, 11053, 11092, 10131, 10087, 10206, 10210, 10202, 10204, 11407, 11408 };
                if (listMallid.Contains(request.MallID))
                {
                    userinfo = new Dictionary<string, object>();

                    userinfo.Add("Remark1", request.FirstName);
                    userinfo.Add("Remark2", request.LastName);
                    userinfo.Add("Remark3", request.Gender);
                    userinfo.Add("Remark4", request.CertificateType);
                    userinfo.Add("Remark5", request.CertificateCode);
                    userinfo.Add("Remark6", request.Country);
                    userinfo.Add("Remark7", $"{{\"ProvinceID\":\"{request.Province}\",\"CityID\":\"{request.City}\",\"DistrictsID\":\"{request.Districts}\"}}");
                    userinfo.Add("Birthday", request.BirthDate);

                }
                var openCardResp = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new CreateMallCardForOpenRequest()
                {
                    UserInfo = userinfo.ToJson(),
                    Mobile = request.MobileNumber,
                    MallID = request.MallID,
                    BusinessSourceData = request.BusinessSourceData,
                    BusinessSourceID = request.BusinessSourceID
                });
                return new RegisterPreMemberResponse { Code = openCardResp.Code, Message = openCardResp.Message };
            }
            else
            {
                var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "RegisterPreMember",
                    Args = new List<string> { request.ToJson() }
                })).ConfigureAwait(false);

                if (member.Code != (int)CodeEnum.Success)
                    return new RegisterPreMemberResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

                bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<RegisterPreMemberModel>(member.Data);
                msg = member.Message;
            }
            return new RegisterPreMemberResponse { Code = 1, Data = bindResObj, Message = msg };

        }
        #endregion

        #region 自助创建交易记录
        //恒隆2.28.自助创建交易记录
        public async Task<SelfCreateTransactionResponse> SelfCreateTransaction(SelfCreateTransactionRequest request)
        {
            if (request.UID < 0)
            {
                return new SelfCreateTransactionResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.mid,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new SelfCreateTransactionResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.mid,
                Method = "SelfCreateTransaction",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new SelfCreateTransactionResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<SelfCreateTransactionModel>(member.Data);

            return new SelfCreateTransactionResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }
        //恒隆2.32.扫码自助创建交易记录
        public async Task<SelfCreateTransactionResponse> GetBonus(QRSelfCreateTransactionRequest request)
        {
            //var redisKey = "QRSelfCreateTransaction_" + request.MobileNumber;
            //var redisModel = await RedisServiceClient.CacheInstance.ExistsAsync(redisKey);
            //if (redisModel)
            //{
            //    return new SelfCreateTransactionResponse { Code = (int)CodeEnum.Error, Message = "扫码上传中，请稍后重试" };
            //}
            //await RedisServiceClient.CacheInstance.SetAsync(redisKey, "QRSelfCreateTransaction", TimeSpan.FromSeconds(1));

            if (request.UID < 0)
            {
                return new SelfCreateTransactionResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.mid,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new SelfCreateTransactionResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;


            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.mid,
                Method = "QRSelfCreateTransaction",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success) {
                if (member.Code == 120403)
                {
                    return new SelfCreateTransactionResponse { Code = member.Code, Message = member.Message };
                }
                return new SelfCreateTransactionResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }

            var bindResObj = new SelfCreateTransactionModel
            {
                ReturnMessage = member.Data
            };

            return new SelfCreateTransactionResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }
        #endregion

        #region 上传交易图片

        // 恒隆 2.29.上传交易图片
        public async Task<UploadTransactionImageResponse> UploadTransactionImage(UploadTransactionImageRequest request)
        {
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.mid,
                Method = "UploadTransactionImage",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new UploadTransactionImageResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<UploadTransactionImageModel>(member.Data);

            return new UploadTransactionImageResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }
        #endregion

        #region 查询商户
        // 恒隆 2.31.2.31.	查询商户
        public async Task<GetTenantsResponse> GetTenants(GetTenantsRequest request)
        {
            // 缓存处理
            string redisKey = $"HLTenants:{request.mid}";
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);
            if (redisModel != null)
            {
                var cacheResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetTenantsModel>(redisModel);
                return new GetTenantsResponse { Code = 1, Data = cacheResObj, Message = "" };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.mid,
                Method = "GetTenants",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new GetTenantsResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetTenantsModel>(member.Data);
            if (bindResObj.TenantList != null && bindResObj.TenantList.Length > 0)
            {
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<string>(redisKey, member.Data, TimeSpan.FromMinutes(30));
            }

            return new GetTenantsResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }

        #endregion

        #region 重新开卡
        //恒隆 重新开卡
        public async Task<ResponseModel> ReCreateMallcard(GetMemberProfileRequest request)
        {

            var userReq = new ReCreateMallcardRequest() { MallID = request.MallID, UserID = request.UID };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReCreateMallcardAsync(userReq);
            return userResponse;
        }

        //恒隆 开卡
        public async Task<ResponseModel> CreateMallcard(GetMemberProfileRequest request)
        {

            MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
            {
                UserInfo = "",
                MallCardPostCModel = new MallCardPostCModel()
                {
                    MallID = request.MallID,
                    Mobile = request.CheckMemberKey,
                    UID = request.UID,
                    DataSource = (Mall.Enum.DataSource)3,
                    BusinessSourceData = request.BusinessSourceData,
                    BusinessSourceID = request.BusinessSourceID
                }
            };

            var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);

            return new ResponseModel
            {
                Code = userResponse.Code,
                Message = userResponse.Message
            };

        }

        //恒隆 开卡
        public async Task<ResponseModel> HLCreateMallcard(GetMemberProfileRequest request)
        {

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                if (!string.IsNullOrEmpty(mallCardRes.Data.Mobile))
                {
                    request.CheckMemberKey = mallCardRes.Data.Mobile;
                }
                var creatuser = new { MobileNumber = request.CheckMemberKey, OpenId = request.OpenID };

                var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "CreateUser",//CreateMember//3rd,接口名称
                    Args = new List<string> { creatuser.ToJson() }
                })).ConfigureAwait(false);


                if (member.Code != (int)CodeEnum.Success)
                {
                    return new ResponseModel { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
                }

                return new ResponseModel { Code = 1, Message = member.Message };

            }
            else
            {
                MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
                {
                    UserInfo = "",
                    MallCardPostCModel = new MallCardPostCModel()
                    {
                        MallID = request.MallID,
                        Mobile = request.CheckMemberKey,
                        UID = request.UID,
                        DataSource = (Mall.Enum.DataSource)3,
                        BusinessSourceData = request.BusinessSourceData,
                        BusinessSourceID = request.BusinessSourceID
                    }
                };

                var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);

                return new ResponseModel
                {
                    Code = userResponse.Code,
                    Message = userResponse.Message
                };

            }
        }

        #endregion

        #region 发送短信验证码

        /// <summary>
        /// 恒隆 发送短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SendMobileMessageResponse> SendMobileMessage(SendMobileMessageRequest request)
        {
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallId,
                Method = "SendMobileMessage",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new SendMobileMessageResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<SendMobileMessageModel>(member.Data);

            return new SendMobileMessageResponse { Code = 1, Data = bindResObj, Message = member.Message };
        }

        #endregion

        #region 2.6.查询积分账户信息
        public async Task<ContractModel.ResponseModel<string>> GetPointAccountInfo(GetPointAccountInfo request)
        {
            if (request == null)
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            //var bonusResult =  await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusAsync(new BonusGetRequest()
            //{
            //    MallID = request.MallID,
            //    UserID = request.UID
            //});
            //if (bonusResult.Code != 1 || bonusResult.Data == null)
            //{
            //    return new ContractModel.ResponseModel<double> { Code = bonusResult.Code, Message = bonusResult.Message };
            //};

            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new ContractModel.ResponseModel<string> { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetPointAccountInfo",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (pointResult.Code != (int)CodeEnum.Success)
            {
                if (pointResult.Code == -1 || pointResult.Message.Contains("接口被禁用"))
                {
                    return new ContractModel.ResponseModel<string>() { Code = (int)CodeEnum.Error, Message = pointResult.Message };
                }
                return new ContractModel.ResponseModel<string>() { Code = (int)CodeEnum.Fail, Message = pointResult.Message };
            }
            return new ContractModel.ResponseModel<string>() { Data = pointResult.Data };
        }

        #endregion

        #region 2.7.查询积分历史记录
        public async Task<GetPointHistoryResponse> GetPointHistory(GetPointHistoryRequest request)
        {
            if (request == null)
                return new GetPointHistoryResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetPointHistoryResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            //if (request.MallID == 10232 || request.MallID == 10127)
            //{
            request.OrderField = "CreateTime";
            //}
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetPointHistory",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            //if (request.MallID == 10232 || request.MallID == 10127)
            //{
            if (pointResult.Code == 1 && pointResult.Data != null)
            {
                var data = JsonConvert.DeserializeObject<PointHistory>(pointResult.Data);
                if (data.PointRecords != null)
                {
                    //data.PointRecords = data.PointRecords.Select(e => new PointRecord
                    //{
                    //    ChangePoint = e.ChangePoint,
                    //    AvailblePoint = e.AvailblePoint,
                    //    OperationType = e.OperationType,
                    //    TenantName = e.TenantName,
                    //    PointDate = e.CreateTime,
                    //    ChangeTime = e.ChangeTime,
                    //    BusinessUnit = e.BusinessUnit,
                    //    CreateTime = e.CreateTime
                    //}).ToList();

                    return new GetPointHistoryResponse
                    {
                        Data = data
                    };
                }
                else
                {
                    return new GetPointHistoryResponse { Code = 0, Message = "未查到相关数据" };

                }


            }
            //}
            //if (pointResult.Code == 1)
            //{
            //    return new GetPointHistoryResponse
            //    {
            //        Data = JsonConvert.DeserializeObject<PointHistory>(pointResult.Data)
            //    };
            //}
            return new GetPointHistoryResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region 2.30.查询历史交易记录
        public async Task<GetTransactionHistoryResponse> GetTransactionHistory(GetTransactionHistoryRequest request)
        {
            if (request == null)
                return new GetTransactionHistoryResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetTransactionHistoryResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetTransactionHistory",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                return new GetTransactionHistoryResponse
                {
                    Data = JsonConvert.DeserializeObject<GetTransactionHistoryData>(pointResult.Data)
                };
            }
            return new GetTransactionHistoryResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region 2.8.查询奖赏主题分类
        public async Task<GetRewardSubjectResponse> GetRewardSubject(GetRewardSubjectRequest request)
        {
            if (request == null)
                return new GetRewardSubjectResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetRewardSubjectResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetRewardSubject",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                return new GetRewardSubjectResponse
                {
                    Data = JsonConvert.DeserializeObject<RewardSubject>(pointResult.Data)
                };
            }
            return new GetRewardSubjectResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region 2.9 查询奖赏列表
        //2.9.查询奖赏列表

        public async Task<GetRewardListResponse> GetRewardList(GetRewardListRequest request)
        {
            if (request == null)
                return new GetRewardListResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetRewardListResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;

            #region 缓存一下列表内容 5s
            // 缓存处理
            string redisKeys = $"HL_RewardListKey_{request.MallID}_{request.MobileNumber}";
            string redisRewardKey = $"HL_RewardList_{request.MallID}_{request.MobileNumber}_{request.RewardType}_{request.ApplytoTier}_{request.OrderType}_{request.OrderField}_{request.SubjectCategoryCode}_{request.RewardUse}_{request.PageIndex}_{request.MinPoint}_{request.MaxPoint}_{JsonConvert.SerializeObject(request.RewardDetailTypeName)}_{request.IncludeUnavailable}";

            var redisKeysModel = await RedisServiceClient.CacheInstance.GetAsync<List<string>>(redisKeys);

            if (redisKeysModel != null)
            {
                if (redisKeysModel.Exists(x => x == redisRewardKey))
                {
                    var rewardModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisRewardKey);
                    if (rewardModel != null)
                    {
                        try
                        {
                            return new GetRewardListResponse
                            {
                                Data = JsonConvert.DeserializeObject<GetRewardList>(rewardModel)
                            };
                        }
                        catch (Exception)
                        {
                            // 缓存数据反序列化失败，跳过缓存继续请求上游
                        }
                    }
                }
            }
            else
            {
                redisKeysModel = new List<string>();
            }
            redisKeysModel.Add(redisRewardKey);
            #endregion

            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetRewardList",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                // 添加主缓存
                RedisServiceClient.CacheInstance.Set<List<string>>(redisKeys, redisKeysModel, TimeSpan.FromSeconds(5));
                // 添加内容缓存
                RedisServiceClient.CacheInstance.Set<string>(redisRewardKey, pointResult.Data, TimeSpan.FromSeconds(6));

                try
                {
                    return new GetRewardListResponse
                    {
                        Data = JsonConvert.DeserializeObject<GetRewardList>(pointResult.Data)
                    };
                }
                catch (Exception)
                {
                    return new GetRewardListResponse { Code = (int)CodeEnum.Error, Message = "数据解析异常，请稍后重试" };
                }
            }
            return new GetRewardListResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region 2.19.查询等级 根据商场查询商场可用的会员等级
        public async Task<GetTiersResponse> GetTiers(GetTiersRequest request)
        {
            if (request == null)
                return new GetTiersResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetTiers",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                return new GetTiersResponse
                {
                    Data = JsonConvert.DeserializeObject<GetTiersData>(pointResult.Data)
                };
            }
            return new GetTiersResponse { Code = pointResult.Code, Message = pointResult.Message };
        }
        #endregion

        #region 2.10.查询奖赏 查询单条奖赏记录，如奖赏的可用库存为0，则不返回此记录
        public async Task<GetRewardItemResponse> GetRewardItem(GetRewardItemRequest request)
        {
            if (request == null)
                return new GetRewardItemResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetRewardItemResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;

            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetRewardItem",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            #region 移出 列表 缓存
            string redisKeys = $"HL_RewardListKey_{request.MallID}_{request.MobileNumber}";
            var redisKeysModel = await RedisServiceClient.CacheInstance.GetAsync<List<string>>(redisKeys);
            if (redisKeysModel != null)
            {

                await RedisServiceClient.CacheInstance.RemoveAllAsync(redisKeysModel);
                await RedisServiceClient.CacheInstance.RemoveAsync(redisKeys);
            }
            #endregion

            if (pointResult.Code == 1)
            {
                return new GetRewardItemResponse
                {
                    Data = JsonConvert.DeserializeObject<RewardItemData>(pointResult.Data)
                };
            }
            return new GetRewardItemResponse { Code = pointResult.Code, Message = pointResult.Message };
        }


        #endregion

        #region 2.11.兑换奖赏 会员兑换奖赏接口，兑换成功后扣除会员的积分。
        public async Task<GetRewardRedemptionResponse> GetRewardRedemption(GetRewardRedemptionRequest request)
        {
            if (request == null)
                return new GetRewardRedemptionResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            if (request.RewardQuantity <= 0)
            {
                return new GetRewardRedemptionResponse { Code = (int)CodeEnum.ParamsError, Message = "兑换数量异常" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetRewardRedemptionResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            request.RewardList = new List<RedemptionRewardListItem>() { new RedemptionRewardListItem() { RewardCode = request.RewardCode, Quantity = request.RewardQuantity } };
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "RewardRedemption",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                return new GetRewardRedemptionResponse
                {
                    Data = JsonConvert.DeserializeObject<RewardRedemptionData>(pointResult.Data)
                };
            }
            return new GetRewardRedemptionResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region 2.12.查询奖赏兑换历史记录
        public async Task<GetRedemptionHistoryResponse> GetRedemptionHistory(GetRedemptionHistoryRequest request)
        {
            if (request == null)
                return new GetRedemptionHistoryResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetRedemptionHistoryResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetRedemptionHistory",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                return new GetRedemptionHistoryResponse
                {
                    Data = JsonConvert.DeserializeObject<GetRedemptionHistoryData>(pointResult.Data)
                };
            }
            return new GetRedemptionHistoryResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region 2.13.查询奖赏兑换记录 查询会员兑换奖赏的单条记录。
        public async Task<GetRedemptionRecordResponse> GetRedemptionRecord(GetRedemptionRecordRequest request)
        {
            if (request == null)
                return new GetRedemptionRecordResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetRedemptionRecordResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetRedemptionRecord",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                return new GetRedemptionRecordResponse
                {
                    Data = JsonConvert.DeserializeObject<RedemptionRecordData>(pointResult.Data)
                };
            }
            return new GetRedemptionRecordResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region 2.14.取消兑换奖赏
        public async Task<GetVoidRedemptionResponse> GetVoidRedemption(GetVoidRedemptionRequest request)
        {
            if (request == null)
                return new GetVoidRedemptionResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new GetVoidRedemptionResponse { Code = user.Code, Message = user.Message };
            };
            request.MobileNumber = user.Data.Mobile;
            var pointResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "VoidRedemption",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if (pointResult.Code == 1)
            {
                return new GetVoidRedemptionResponse
                {
                    Data = JsonConvert.DeserializeObject<VoidRedemptionData>(pointResult.Data)
                };
            }
            return new GetVoidRedemptionResponse { Code = pointResult.Code, Message = pointResult.Message };
        }

        #endregion

        #region CheckVIP
        public async Task<ContractModel.ResponseModel<int>> CheckVIP(GetMemberProfileRequest request)
        {
            var result = new ContractModel.ResponseModel<int>();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                result.Code = 0;
                result.Message = user.Message;
                return result;
            };
            request.CheckMemberKey = user.Data.Mobile;
            var response = await GetMemberProfile(request);
            if (response.Code == 1 && response.Data != null && response.Data.MemberProfile != null)
            {
                if (response.Data.MemberProfile.AccountStatus == 100000000 && response.Data.MemberProfile.PreMemberStatus == 100000001)
                {
                    result.Code = 1;
                    result.Data = 1;
                }
            }
            return result;
        }
        #endregion

        #region         ///获取国家代码

        static CountryCodeRepo countryCodeRepo => RepositoryContainer.Resolve<CountryCodeRepo>();

        public async Task<GetCountryCodeResponse> GetCountryCode(GetCountryCodeRequest request)
        {
            var result = new GetCountryCodeResponse();
            var codeData = await countryCodeRepo.GetListAsync(null, null, x => x.Code, MongoDB.Repository.SortType.Ascending);

            if (codeData != null)
            {
                var cData = Mc.Util.ModelConverter.ConvertObject<List<Entity.Mall.CountryCode>, List<GetCountryCodeModel>>(codeData);

                var index = cData.FindIndex(x => x.Code == "1037");
                if (index > 0)
                {
                    var china = cData[index];
                    cData.RemoveAt(index);
                    cData.Insert(0, china);
                }
                result.Data = cData;
            }
            else
            {
                result.Code = 0;
            }

            return result;

        }

        #endregion

        #region 首页瀑布流
        static LongPictureRepo longRepo => RepositoryContainer.Resolve<LongPictureRepo>();

        public async Task<GetLongPictureResponse> GetLongPictureList(GetLongPictureRequest request)
        {
            var result = new GetLongPictureResponse();
            var longData = await longRepo.GetLongListAsync(request.MallID, request.PageIndex, request.PageSize);

            if (longData != null)
            {
                var cData = Mc.Util.ModelConverter.ConvertObject<List<LongPicture>, List<LongPictureModel>>(longData);
                result.Data = cData;
            }
            else
            {
                result.Code = 0;
            }

            return result;

        }
        #endregion

        #region 自助积分配置信息
        static HLPointSettingRepo settingRepo => RepositoryContainer.Resolve<HLPointSettingRepo>();

        public async Task<HLPointSettingResponse> GetPointSetting(HLPointSettingRequest request)
        {
            var result = new HLPointSettingResponse();
            var settingData = await settingRepo.GetPointSetting(request.MallID);

            if (settingData != null)
            {
                var cData = Mc.Util.ModelConverter.ConvertObject<HLPointSetting, HLPointSettingModel>(settingData);
                result.Data = cData;
            }
            else
            {
                result.Code = 0;
            }

            return result;

        }
        #endregion


        #region 武汉恒隆邀新活动
        static QROpenCardActivityRepo qrOpenCardActivityRepo => RepositoryContainer.Resolve<QROpenCardActivityRepo>();
        static QROpenCardRecordRepo qrOpenCardRecordRepo => RepositoryContainer.Resolve<QROpenCardRecordRepo>();
        public async Task<GetQROpenCardActivityResponse> GetQROpenCardActivity(GetQROpenCardActivityRequest request)
        {
            var result = new GetQROpenCardActivityResponse();

            switch (request.Type)
            {
                case 1://单码
                    var config = await MemberCardService.GetSendGiftConfigByQR(request.MallID, request.QRData);
                    if (config == null || config.ID == 0)
                    {
                        result.Code = 0;
                        result.Message = "活动已经到期";//活动过期
                        return result;
                    }
                    //有效活动，验证活动剩余名额
                    //var recordList = await qrOpenCardRecordRepo.GetQROpenCardSendGiftRecordListAsync(request.MallID, config.ID);
                    if (config.OpenNum >= config.Num)
                    {
                        result.Code = 0;
                        result.Message = "活动名额已满";//当前二维码活动名额已用完
                        return result;
                    }
                    var configData = new QROpenCardActivityModel()
                    {
                        MallID = config.MallID,
                        ActivityName = config.Name,
                        ActivityID = config.ID,
                        Title = config.Info,
                        BGImage = config.BGImage,

                    };
                    result.Data = configData;
                    return result;
                case 0://一人一码
                    var record = await MemberCardService.GetSendGiftRecordByQR(request.MallID, request.QRData);
                    if (record == null || record.ConfigID == 0)
                    {
                        result.Code = 0;
                        result.Message = "活动已经到期";//无效的二维码
                        return result;
                    }
                    else
                    {
                        if (record.IsUse == true)
                        {
                            result.Code = 0;
                            result.Message = "活动名额已满";//当前二维码已被使用 IsUse
                            return result;
                        }

                        //码有效，验证活动信息
                        var activityData = await qrOpenCardActivityRepo.GetQROpenCardSendGiftConfigAsync(request.MallID, record.ConfigID);
                        if (activityData == null)
                        {
                            result.Code = 0;
                            result.Message = "活动已经到期";//活动过期
                            return result;
                        }
                        if (activityData.Status == Enum.BasicStatus.Disabled)
                        {
                            result.Code = 0;
                            result.Message = "活动已经结束";//活动被禁用
                            return result;
                        }

                        var cData = new QROpenCardActivityModel()
                        {
                            MallID = activityData.MallID,
                            ActivityName = activityData.Name,
                            ActivityID = activityData.ID,
                            Title = activityData.Info,
                            BGImage = activityData.BGImage,

                        };
                        result.Data = cData;
                        return result;
                    }
            }


            result.Code = 0;
            result.Message = "无效的二维码";//无效的二维码
            return result;

        }

        public async Task<GetQROpenCardActivityResponse> CheckQROpenCardActivity(GetQROpenCardActivityRequest request)
        {
            var result = new GetQROpenCardActivityResponse();

            switch (request.Type)
            {
                case 1://单码
                    var config = await MemberCardService.GetSendGiftConfigByQR(request.MallID, request.QRData);
                    if (config == null || config.ID == 0)
                    {
                        result.Code = 0;
                        result.Message = "活动已经到期";//活动过期
                        return result;
                    }
                    if (config.OpenNum >= config.Num)
                    {
                        result.Code = 0;
                        result.Message = "活动名额已满";//当前二维码活动名额已用完
                        return result;
                    }
                    result.Code = 1;
                    return result;
                case 0://一人一码
                    var record = await MemberCardService.GetSendGiftRecordByQR(request.MallID, request.QRData);
                    if (record == null || record.ConfigID == 0)
                    {
                        result.Code = 0;
                        result.Message = "活动已经到期";//无效的二维码
                        return result;
                    }
                    else
                    {
                        if (record.IsUse == true)
                        {
                            result.Code = 0;
                            result.Message = "活动名额已满";//当前二维码已被使用 IsUse
                            return result;
                        }
                        //码有效，验证活动信息
                        var activityData = await qrOpenCardActivityRepo.GetQROpenCardSendGiftConfigAsync(request.MallID, record.ConfigID);
                        if (activityData == null)
                        {
                            result.Code = 0;
                            result.Message = "活动已经到期";//活动过期
                            return result;
                        }
                        if (activityData.Status == Enum.BasicStatus.Disabled)
                        {
                            result.Code = 0;
                            result.Message = "活动已经结束";//活动被禁用
                            return result;
                        }
                        result.Code = 1;
                        return result;
                    }
            }
            result.Code = 0;
            result.Message = "无效的二维码";//无效的二维码
            return result;

        }

        #endregion

        #region 上海恒隆 绿宝地锁

        static MemberCarNoRepo memberCarNoRepo => RepositoryContainer.Resolve<MemberCarNoRepo>();
        static FloorLockLiftRecordRepo floorLockRecordRepo => RepositoryContainer.Resolve<FloorLockLiftRecordRepo>();

        /// <summary>
        /// 验证绿宝
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<int>> CheckEmerald(GetMemberProfileRequest request)
        {
            var result = new ContractModel.ResponseModel<int>();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                result.Code = 0;
                result.Message = user.Message;
                return result;
            };
            request.CheckMemberKey = user.Data.Mobile;
            //商场线下会员
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberProfile",
                Args = new List<string> { request.CheckMemberKey }
            })).ConfigureAwait(false);

            if (member.Code == 1 && member.Data != null)
            {
                try
                {
                    var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetMemberProfileModel>(member.Data);

                    if (bindResObj.MemberProfile != null)
                    {
                        if (request.MallID == 10086 || request.MallID == 10087 || request.MallID == 10243 || request.MallID == 10202)
                        {
                            //无锡 + 天津恒隆 支持蓝宝和绿宝
                            if (bindResObj.MemberProfile.AccountStatus == 100000000 && ( bindResObj.MemberProfile.TierCode == "100000004" || bindResObj.MemberProfile.TierCode == "100000005") )
                            {
                                result.Code = 1;
                                result.Data = 1;
                                return result;
                            }
                        }
                        else if (request.MallID == 13172 || request.MallID == 13159)
                        {
                            //杭州恒隆 支持蓝宝和绿宝和VIP
                            if (bindResObj.MemberProfile.AccountStatus == 100000000 && (bindResObj.MemberProfile.TierCode == "100000004" || bindResObj.MemberProfile.TierCode == "100000005" || bindResObj.MemberProfile.TierCode == "100000006"))
                            {
                                result.Code = 1;
                                result.Data = 1;
                                return result;
                            }
                        }
                        else
                        {
                            if (bindResObj.MemberProfile.AccountStatus == 100000000 && bindResObj.MemberProfile.TierCode == "100000005")
                            {
                                result.Code = 1;
                                result.Data = 1;
                                return result;
                            }
                        }

                    }
                }
                catch
                {
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取地锁列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<FloorLockListModelResponse> GetFloorLockList(GetMemberProfileRequest request)
        {
            var result = new FloorLockListModelResponse();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //验证 绿宝会员
            var response = await CheckEmerald(request);
            if (response.Code != 1 || response.Data != 1)
            {
                result.Code = 100000004;
                result.Message = "本功能仅对绿宝会员开放，点击返回";
                return result;
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetFloorLockList",
                Args = new List<string> { request.MallID.ToString() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new FloorLockListModelResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FloorLockListModel>>(member.Data);
            List<FloorLockListModel> data = new List<FloorLockListModel>();
            if (bindResObj.Count > 0)
            {
                Dictionary<string, Tuple<string, int>> parkingSpotConfig = new Dictionary<string, Tuple<string, int>>
                {
                    //上海恒隆
                    {"C152", new Tuple<string, int>("VIP 1 (B2-C152)", 20)},
                    {"01", new Tuple<string, int>("VIP 2 (B2-C151)", 19)},
                    {"02", new Tuple<string, int>("VIP 3 (B2-C150)", 18)},
                    {"03", new Tuple<string, int>("VIP 5 (B2-C149)", 17)},
                    {"04", new Tuple<string, int>("VIP 6 (B2-C148)", 16)},
                    {"05", new Tuple<string, int>("VIP 7 (B2-C147)", 15)},
                    {"06", new Tuple<string, int>("VIP 8 (B2-C146)", 14)},
                    {"C145", new Tuple<string, int>("VIP 9 (B2-C145)", 13)},
                    {"C144", new Tuple<string, int>("VIP 10 (B2-C144)", 12)},
                    {"C136", new Tuple<string, int>("VIP A (B2-C136)", 11)},
                    {"C135", new Tuple<string, int>("VIP B (B2-C135)", 10)},
                    {"C134", new Tuple<string, int>("VIP C (B2-C134)", 9)},
                    {"C133", new Tuple<string, int>("VIP D (B2-C133)", 8)},
                    {"C130", new Tuple<string, int>("VIP E (B2-C130)", 7)},
                    {"C129", new Tuple<string, int>("VIP F (B2-C129)", 6)},
                    {"C128", new Tuple<string, int>("VIP G (B2-C128)", 5)},
                    {"C127", new Tuple<string, int>("VIP H (B2-C127)", 4)},
                    //无锡恒隆
                    {"B2-A027", new Tuple<string, int>("VIP 1 (B2-A027)", 18)},
                    {"B2-A028", new Tuple<string, int>("VIP 2 (B2-A028)", 17)},
                    {"B2-A029", new Tuple<string, int>("VIP 3 (B2-A029)", 16)},
                    {"B2-A030", new Tuple<string, int>("VIP 4 (B2-A030)", 15)},
                    {"B2-A031", new Tuple<string, int>("VIP 5 (B2-A031)", 12)},
                    {"B2-A032", new Tuple<string, int>("VIP 6 (B2-A032)", 11)},
                    {"B2-A033", new Tuple<string, int>("VIP 7 (B2-A033)", 10)},
                    {"B2-A034", new Tuple<string, int>("VIP 8 (B2-A034)", 9)},
                    {"B2-A035", new Tuple<string, int>("VIP 9 (B2-A035)", 8)},
                    {"B2-A036", new Tuple<string, int>("VIP 10 (B2-A036)", 7)},
                    {"B2-A037", new Tuple<string, int>("VIP 11 (B2-A037)", 6)},
                    {"B2-A038", new Tuple<string, int>("VIP 12 (B2-A038)", 5)},
                    {"B2-A039", new Tuple<string, int>("VIP 15 (B2-A039)", 4)},
                    {"B2-A040", new Tuple<string, int>("VIP 16 (B2-A040)", 3)},
                    {"B2-A041", new Tuple<string, int>("VIP 17 (B2-A041)", 2)},
                    {"B2-A042", new Tuple<string, int>("VIP 18 (B2-A042)", 1)}
                };

                foreach (var c in bindResObj)
                {
                    Tuple<string, int> parkItem;
                    if (parkingSpotConfig.TryGetValue(c.name, out parkItem))
                    {
                        c.name = parkItem.Item1;
                        c.rank = parkItem.Item2;
                    }
                    else
                    {
                        c.name = c.name;
                    }

                    #region 车位名称转换
                    //switch (c.name)
                    //{
                    //    //上海恒隆
                    //    case "C152":
                    //        c.name = "VIP 1 (B2-C152) ";
                    //        c.rank = 20;
                    //        break;
                    //    case "01":
                    //        c.name = "VIP 2 (B2-C151) ";
                    //        c.rank = 19;
                    //        break;
                    //    case "02":
                    //        c.name = "VIP 3 (B2-C150) ";
                    //        c.rank = 18;
                    //        break;
                    //    case "03":
                    //        c.name = "VIP 5 (B2-C149) ";
                    //        c.rank = 17;
                    //        break;
                    //    case "04":
                    //        c.name = "VIP 6 (B2-C148) ";
                    //        c.rank = 16;
                    //        break;
                    //    case "05":
                    //        c.name = "VIP 7 (B2-C147) ";
                    //        c.rank = 15;
                    //        break;
                    //    case "06":
                    //        c.name = "VIP 8 (B2-C146) ";
                    //        c.rank = 14;
                    //        break;
                    //    case "C145":
                    //        c.name = "VIP 9 (B2-C145) ";
                    //        c.rank = 13;
                    //        break;
                    //    case "C144":
                    //        c.name = "VIP 10 (B2-C144) ";
                    //        c.rank = 12;
                    //        break;
                    //    case "C136":
                    //        c.name = "VIP A (B2-C136) ";
                    //        c.rank = 11;
                    //        break;
                    //    case "C135":
                    //        c.name = "VIP B (B2-C135) ";
                    //        c.rank = 10;
                    //        break;
                    //    case "C134":
                    //        c.name = "VIP C (B2-C134) ";
                    //        c.rank = 9;
                    //        break;
                    //    case "C133":
                    //        c.name = "VIP D (B2-C133) ";
                    //        c.rank = 8;
                    //        break;
                    //    case "C130":
                    //        c.name = "VIP E (B2-C130) ";
                    //        c.rank = 7;
                    //        break;
                    //    case "C129":
                    //        c.name = "VIP F (B2-C129) ";
                    //        c.rank = 6;
                    //        break;
                    //    case "C128":
                    //        c.name = "VIP G (B2-C128) ";
                    //        c.rank = 5;
                    //        break;
                    //    case "C127":
                    //        c.name = "VIP H (B2-C127) ";
                    //        c.rank = 4;
                    //        break;
                    //    //无锡恒隆
                    //    case "B2-A027":
                    //        c.name = "VIP 1 (B2-A027) ";
                    //        c.rank = 1;
                    //        break;
                    //    case "B2-A028":
                    //        c.name = "VIP 2 (B2-A028) ";
                    //        c.rank = 2;
                    //        break;
                    //    case "B2-A029":
                    //        c.name = "VIP 3 (B2-A029) ";
                    //        c.rank = 3;
                    //        break;
                    //    case "B2-A030":
                    //        c.name = "VIP 4 (B2-A030) ";
                    //        c.rank = 4;
                    //        break;
                    //    case "B2-A031":
                    //        c.name = "VIP 5 (B2-A031) ";
                    //        c.rank = 5;
                    //        break;
                    //    case "B2-A032":
                    //        c.name = "VIP 6 (B2-A032) ";
                    //        c.rank = 6;
                    //        break;
                    //    case "B2-A033":
                    //        c.name = "VIP 7 (B2-A033) ";
                    //        c.rank = 7;
                    //        break;
                    //    case "B2-A034":
                    //        c.name = "VIP 8 (B2-A034) ";
                    //        c.rank = 8;
                    //        break;
                    //    case "B2-A035":
                    //        c.name = "VIP 9 (B2-A035) ";
                    //        c.rank = 9;
                    //        break;
                    //    case "B2-A036":
                    //        c.name = "VIP 10 (B2-A036) ";
                    //        c.rank = 10;
                    //        break;
                    //    case "B2-A037":
                    //        c.name = "VIP 11 (B2-A037) ";
                    //        c.rank = 11;
                    //        break;
                    //    case "B2-A038":
                    //        c.name = "VIP 12 (B2-A038) ";
                    //        c.rank = 12;
                    //        break;
                    //    case "B2-A039":
                    //        c.name = "VIP 15 (B2-A039) ";
                    //        c.rank = 15;
                    //        break;
                    //    case "B2-A040":
                    //        c.name = "VIP 16 (B2-A040) ";
                    //        c.rank = 16;
                    //        break;
                    //    case "B2-A041":
                    //        c.name = "VIP 17 (B2-A041) ";
                    //        c.rank = 17;
                    //        break;
                    //    case "B2-A042":
                    //        c.name = "VIP 18 (B2-A042) ";
                    //        c.rank = 18;
                    //        break;
                    //    default:
                    //        c.name = c.name;
                    //        break;
                    //}
                    #endregion

                    if (c.upDownState == 0 && (c.csbState == 0 || c.csbState == 3 || c.csbState == 2) && c.onlineState == 1)
                    {
                        data.Add(c);
                    }
                }
            }
            if (data.Count <= 0)
            {
                return new FloorLockListModelResponse { Code = 0, Message = "当前无可用地锁停车位" };
            }
            data.Sort((a, b) => b.rank.CompareTo(a.rank));
            return new FloorLockListModelResponse { Code = 1, Data = data, Message = member.Message };

        }

        /// <summary>
        ///  降锁查询 地锁
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<string>>> SetFloorLockUpdownState(GetFloorLockListRequest request)
        {
            //查询当前用户手机号
            var result = new ResponseModel<List<string>>();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //查询会员车牌绑定关系
            var memberCarNo = await memberCarNoRepo.GetMemberCarNoAsync(request.MallID, request.UID);
            if (memberCarNo == null)
            {
                result.Code = 0;
                result.Message = "该会员没有绑定车牌";//
                return result;
            }
            //拿到当前用户绑定车牌列表
            result.Data = memberCarNo.CarNoList;
            return result;

        }
        /// <summary>
        ///  确认降锁
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ConfirmFloorLockUpdownState(GetFloorLockListRequest request)
        {
            //查询当前车牌号，是否在场

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "SetFloorLockUpdownState",
                Args = new List<string> { request.LockMac, "1" }
            })).ConfigureAwait(false);

            var record = new FloorLockLiftRecord
            {
                MallID = request.MallID,
                UID = request.UID,
                CarNo = request.CarNo,
                LockName = request.LockName,
                LockMac = request.LockMac

            };


            if (member.Code != (int)CodeEnum.Success)
            {
                var msg = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                record.State = 2;
                record.Message = msg;
                await floorLockRecordRepo.InsertAsync(record);

                return new ResponseModel { Code = (int)CodeEnum.Error, Message = msg };
            }

            //降锁成功，记录入表
            record.State = 1;
            await floorLockRecordRepo.InsertAsync(record);

            return new ResponseModel { Code = 1, Message = "降锁成功" };

        }


        public async Task<FloorLockLiftRecordResponse> GetFloorLockLiftRecord(GetFloorLockListRequest request)
        {
            var result = new FloorLockLiftRecordResponse();

            var record = await floorLockRecordRepo.GetFloorLockLiftRecordAsync(request.MallID, request.UID);

            if (record == null && record.Count <= 0)
            {
                result.Code = 0;
                result.Message = "暂无数据";
                return result;
            }
            var recordData = Mc.Util.ModelConverter.ConvertObject<List<FloorLockLiftRecord>, List<FloorLockLiftRecordModel>>(record);
            result.Data = recordData;
            return result;

        }
        #endregion


        #region 武汉恒隆 机械车位


        private AutoIncrementedRepo autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private MLong_CustomRepostory<ParkingOrder> ParkingOrderRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ParkingOrder>>();

        /// <summary>
        /// 根据用户查询未完成订单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingSpaceOrderStatus> GetUserParkingOrder(ParkingSpaceRequest request)
        {
            if (request.UID <= 0)
            {
                throw new Exception("用户id不能为空");
            }
            var entity = await ParkingOrderRepostory.GetAsync(x => x.UserId == request.UID && x.MallID == request.MallID && x.OrderStatus < 4);
            if (entity != null)
            {
                return new ParkingSpaceOrderStatus()
                {
                    GarageNo = entity.ParkingNo,
                    OrderStatus = entity.OrderStatus,
                    OrderTime = entity.CreateTime,
                    OrderNo = entity.OrderNo
                };
            }
            return null;
        }



        /// <summary>
        /// 小程序-呼叫下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> CallToOrderByGarageNo(CallToOrderByGarageNoRequest request)
        {
            var entity = await ParkingOrderRepostory.GetAsync(x => x.UserId == request.UID && x.MallID == request.MallID && x.OrderStatus < 4);
            if (entity != null)
            {
                return entity.OrderNo;
            }
            var OrderNo = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(ParkingOrder), "OrderNo", request.MallID);
            var userdate = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (userdate.Code != 1 || userdate.Data == null)
            {
                throw new UserAuthException_Ext(userdate.Code, userdate.Message);
            }
            var mallcarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallcarddata.Code != 1 || mallcarddata.Data == null)
            {
                throw new MenberAuthException_Ext(mallcarddata.Code, mallcarddata.Message);
            }
            await ParkingOrderRepostory.InsertAsync(new ParkingOrder()
            {
                CardId = mallcarddata.Data.CardTypeID.Value,
                CardName = mallcarddata.Data.CardTitle,
                CardNo = mallcarddata.Data.CardNo,
                CreateTime = DateTime.Now,
                HasDialogue = false,
                HasNoReply = false,
                Log = new List<ParkingOrderLog>()
                        {
                            new ParkingOrderLog()
                            {
                                Explain="创建了订单",
                                OrderStatus=0,
                                ProduceMenber=userdate.Data.ID+"",
                                ProduceMenberName=userdate.Data.UserName,
                                ProduceMenberType=0,
                                ProduceTime=DateTime.Now
                            }
                        },
                MallID = request.MallID,
                Mobile = userdate.Data.Mobile,
                Operation = null,
                OrderNo = OrderNo,
                OrderStatus = 0,
                ParkingNo = request.GarageNo,
                UserId = userdate.Data.ID,
                UserName = userdate.Data.UserName
            });
            return OrderNo;
        }

        /// <summary>
        /// 小程序-车位-工单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingSpaceOrderStatus> GetParkingSpaceOrderStatus(GetParkingSpaceOrderStatusRequest request)
        {
            var entity = await ParkingOrderRepostory.GetAsync(x => x.OrderNo == request.OrderNo);
            if (entity != null)
            {
                return new ParkingSpaceOrderStatus()
                {
                    GarageNo = entity.ParkingNo,
                    OrderStatus = entity.OrderStatus,
                    OrderTime = entity.CreateTime,
                    OrderNo = entity.OrderNo
                };
            }
            throw new Exception("未找到订单信息");
        }

        #region 猫管家接口
        /// <summary>
        /// 猫管家-管理员 车位工单 列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<ParkingSpaceOrderModel>> OAAdminGetParkingSpaceOrderList(GetOperatorOrderListRequest request)
        {
            Expression<Func<ParkingOrder, bool>> filter = x => x.MallID == request.Mallid;
            if (!string.IsNullOrEmpty(request.EmployeeNo))
            {
                filter = filter.And(x => x.Operation.EmployeeNo == request.EmployeeNo);
            }
            var list = await ParkingOrderRepostory.TupleList(filter, null, x => x.CreateTime, MongoDB.Repository.SortType.Descending, null, null, request.PageInfo.PageIndex, request.PageInfo.PageSize);
            return list.Item1.Select(x => new ParkingSpaceOrderModel()
            {
                OrderNo = x.OrderNo,
                OrderStatus = x.OrderStatus,
                OrderTime = x.CreateTime,
                ParkingNo = x.ParkingNo,
                CardTitle = x.CardName,
                MenberName = x.UserName,
                Mobile = x.Mobile,
                OrderId = x.ID
            }).ToList();
        }
        /// <summary>
        /// 猫管家-管理员 车位工单 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingSpaceOrderModel> OAAdminGetParkingSpaceOrderDetail(GetParkingSpaceOrderStatusRequest request)
        {
            var entity = await ParkingOrderRepostory.GetAsync(x => x.OrderNo == request.OrderNo);

            return new ParkingSpaceOrderModel()
            {
                OrderNo = entity.OrderNo,
                OrderStatus = entity.OrderStatus,
                OrderTime = entity.CreateTime,
                ParkingNo = entity.ParkingNo,
                CardTitle = entity.CardName,
                MenberName = entity.UserName,
                Mobile = entity.Mobile,
                OrderId = entity.ID
            };
        }

        /// <summary>
        /// 猫管家-管理员 分派工单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> OAAdminAssignOrder(OAAdminAssignOrderRequest request)
        {
            var Operator = await parkingOperatorRepository.GetAsync(x => x.MallID == request.MallID && x.ID == request.OperatorID && !x.IsDel);
            if (Operator != null)
            {
                var orderlist = await ParkingOrderRepostory.GetListAsync(x => x.MallID == request.MallID && request.OrderIDs.Contains(x.ID) && x.OrderStatus == 0);
                if (orderlist.Count == request.OrderIDs.Count)
                {
                    try
                    {
                        orderlist.ForEach(x =>
                        {
                            x.OrderStatus = 1;
                            x.Operation = new OperationInfo()
                            {
                                EmployeeNo = Operator.EmployeeNo,
                                ProduceTime = DateTime.Now
                            };
                            x.Log.Add(new ParkingOrderLog() { Explain = "指派了操作员", OrderStatus = 1, ProduceMenber = request.UID + "", ProduceMenberName = request.UserName, ProduceMenberType = 1, ProduceTime = DateTime.Now });
                            ParkingOrderRepostory.UpdateOneAsync(e => e.ID == x.ID, x);
                        });
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
                else
                {
                    throw new Exception($"ID为{string.Join("、", request.OrderIDs.Where(x => !orderlist.Select(e => e.ID).Contains(x)).ToList())}的订单状态不正确");
                }
            }
            else
            {
                throw new Exception("未找到操作员信息");
            }


        }

        private static MLong_CustomRepostory<ParkingOperator> parkingOperatorRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ParkingOperator>>();

        /// <summary>
        /// 猫管家-管理员 获取操作员列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingSpaceOperatorModel>>> OAAdminGetOperatorList(ParkingSpaceRequest request)
        {
            var result = new ContractModel.ResponseModel<List<ParkingSpaceOperatorModel>>();

            var operatorData = await parkingOperatorRepository.GetListAsync(o => o.MallID == request.MallID && !o.IsDel);
            if (operatorData == null || operatorData.Count <= 0)
            {
                result.Code = 0;
                result.Message = "未配置操作员信息";
                result.Data = null;
                return result;
            }

            List<ParkingSpaceOperatorModel> operatorList = operatorData.Select(e =>
            {
                return new ParkingSpaceOperatorModel
                {
                    OperatorID = e.ID,
                    Name = e.NickName,
                    Avatar = e.HeadPortrait,
                    Tel = e.Phone,
                };
            }).ToList();

            result.Data = operatorList;
            return result;
        }


        /// <summary>
        /// 猫管家-操作员 接单 到场 结单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> OAOperatorChangeOrderStatus(OperatorChangeOrderStatusRequest request)
        {
            try
            {
                var Operator = await parkingOperatorRepository.GetAsync(x => x.MallID == request.MallID && x.EmployeeNo == request.EmployeeNo && !x.IsDel);
                if (Operator == null)
                {
                    throw new Exception("未找到操作员信息");
                }
                var order = await ParkingOrderRepostory.GetAsync(x => x.OrderNo == request.OrderID && x.MallID == request.MallID);
                if (order == null)
                {
                    throw new Exception("未找到订单信息");
                }
                string Explain = string.Empty;
                if (order.Operation == null)
                {
                    throw new Exception("您不是当前订单的操作员，请确认！");
                }
                if (order.Operation.EmployeeNo.Trim() != Operator.EmployeeNo.Trim())
                {
                    throw new Exception("您不是当前订单的操作员，请确认！");
                }
                string businessModuleId = "custombusiness";
                string businessNodeId = "";

                var receiveTime = DateTime.Now;
                switch (request.OrderStatus)
                {
                    case 2:
                        //接单
                        if (order.OrderStatus != 1)
                        {
                            throw new Exception("当前订单不可操作接单");
                        }
                        Explain = "操作了接单";
                        businessNodeId = "HL_ParkingSpace_Receive";
                        order.Operation.ReceivingTime = receiveTime;
                        break;
                    case 3:
                        //到场
                        if (order.OrderStatus != 2)
                        {
                            throw new Exception("当前订单不可操作到场");
                        }
                        Explain = "操作了到场";
                        break;
                    case 4:
                        //结单
                        if (order.OrderStatus != 3)
                        {
                            throw new Exception("当前订单不可操作结单");
                        }
                        Explain = "操作了结单";
                        businessNodeId = "HL_ParkingSpace_End";
                        order.Operation.ReceivingTime = receiveTime;
                        break;
                    default:
                        throw new Exception("不可操作的状态");

                }
                order.OrderStatus = request.OrderStatus;
                order.Log.Add(new ParkingOrderLog()
                {
                    Explain = Explain,
                    OrderStatus = request.OrderStatus,
                    ProduceMenber = Operator.EmployeeNo,
                    ProduceMenberName = request.OperatorName,
                    ProduceMenberType = 2,
                    ProduceTime = receiveTime
                });
                await ParkingOrderRepostory.UpdateOneAsync(x => x.ID == order.ID, order);

                #region 消息中心2.0
                if (!string.IsNullOrWhiteSpace(businessNodeId))
                {
                    Dictionary<string, string> parameters = new Dictionary<string, string>();

                    parameters.Add("ParkingNo", order.ParkingNo);
                    parameters.Add("OrderNo", order.OrderNo);
                    parameters.Add("OrderStatus", order.txtOrderStatus);
                    parameters.Add("CreateTime", order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    parameters.Add("ProduceTime", receiveTime.ToString("yyyy-MM-dd HH:mm:ss"));//操作发生时间，接单时间，结单时间

                    _ = Task.Run(async () =>
                        await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                        {
                            MallId = order.MallID,
                            Module = businessModuleId,
                            Event = businessNodeId,
                            Parameters = parameters,
                            UserAuth = new MessageCenter2.Client.contract.UserAuth()
                            {
                                UserId = order.UserId
                            },
                            Order = new MessageCenter2.Client.contract.OrderCollection()
                            {
                                BusinessId = order.OrderNo,
                                RelationId = order.ID.ToString()
                            },
                        })
                    );

                }
                #endregion

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region  会话评价
        /// <summary>
        /// 根据 工单 查询 工单评价
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ParkingSpaceAppraiseModel> GetUserParkingOrderDetail(ParkingSpaceAppraiseRequest request)
        {
            if (request.UID <= 0)
            {
                throw new Exception("用户id不能为空");
            }

            var entity = await ParkingOrderRepostory.GetAsync(x => x.UserId == request.UID && x.MallID == request.MallID && x.OrderNo == request.OrderNo && x.OrderStatus >= 4);
            if (entity != null)
            {
                var result = new ParkingSpaceAppraiseModel()
                {
                    OrderId = entity.ID,
                    OrderTime = entity.CreateTime,
                    OrderNo = entity.OrderNo,
                    ParkingNo = entity.ParkingNo,
                    AppraiseContent = entity.AppraiseContent
                };
                if (entity.Operation != null && entity.Operation.EndTime.HasValue)
                {
                    result.EndTime = entity.Operation.EndTime.Value;
                }
                //查用户
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID
                });
                if (user.Code != 1 || user.Data == null)
                {
                    throw new Exception(user.Message);
                };
                result.Avatar = user.Data.Avatar;
                result.UserName = string.IsNullOrEmpty(user.Data.UserName) ? user.Data.NickName : user.Data.UserName;

                return result;
            }
            throw new Exception("当前用户未查到已结单订单");
        }

        /// <summary>
        /// 提交评价
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> SubmitParkingOrderAppraise(ParkingSpaceAppraiseRequest request)
        {
            if (request.UID <= 0)
            {
                throw new Exception("用户id不能为空");
            }
            if (string.IsNullOrEmpty(request.Content))
            {
                throw new Exception("评价内容不可为空");
            }
            var orderInfo = await ParkingOrderRepostory.GetAsync(x => x.UserId == request.UID && x.MallID == request.MallID && x.OrderNo == request.OrderNo && x.OrderStatus >= 4 && !x.HasAppraise);
            if (orderInfo != null)
            {
                var now = DateTime.Now;
                orderInfo.Log.Add(new ParkingOrderLog()
                {
                    Explain = "用户结单后评价工单",
                    OrderStatus = 6,
                    ProduceMenber = request.UID + "",
                    ProduceMenberName = "",
                    ProduceMenberType = 0,
                    ProduceTime = now
                });

                await ParkingOrderRepostory.UpdateOneAsync(e => e.ID == orderInfo.ID, x => x.Set(f => f.AppraiseContent, request.Content).Set(f => f.OrderStatus, 6)
                .Set(f => f.AppraiseTime, now).Set(f => f.HasAppraise, true).Set(f => f.Log, orderInfo.Log));

                return true;
            }
            throw new Exception("当前工单状态不可评价");
        }


        #endregion

        #endregion

        #region 恒隆 2.38	查询奖赏详细分类
        // 恒隆 2.38	查询奖赏详细分类
        /// <summary>
        /// 查询奖赏详细分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetRewardDetailTypeResponse> GetRewardDetailType(GetRewardDetailTypeRequest request)
        {
            if (request.MallID <= 0)
            {
                return new GetRewardDetailTypeResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }

            if (request.UID > 0)
            {
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID
                });
                if (user.Code != 1 || user.Data == null)
                {
                    return new GetRewardDetailTypeResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
                };
                request.MobileNumber = user.Data.Mobile;
            }

            // 缓存处理
            string redisKey = $"HLGetRewardDetailType:{request.MallID}";
            if (!string.IsNullOrEmpty(request.MobileNumber))
            {
                redisKey = $"HLGetRewardDetailType:{request.MallID}:{request.MobileNumber}";
            }
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);
            if (redisModel != null)
            {
                var cacheResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetRewardDetailTypeModel>(redisModel);
                return new GetRewardDetailTypeResponse { Code = 1, Data = cacheResObj, Message = "" };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetRewardDetailType",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new GetRewardDetailTypeResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetRewardDetailTypeModel>(member.Data);
            if (bindResObj.RewardDetailTypeList != null && bindResObj.RewardDetailTypeList.Count > 0)
            {
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<string>(redisKey, member.Data, TimeSpan.FromMinutes(3));
            }

            return new GetRewardDetailTypeResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }

        #endregion



        #region 恒隆 HandsFree
        private static MLong_CustomRepostory<SecretReportRecord> secretReportRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SecretReportRecord>>();
        /// <summary>
        /// 恒隆 HandsFree 消息回执
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> HandsFreeSecretReport(ContractModel.OuterAPI.OuterAPISecretReport request)
        {
            var result = new ContractModel.ResponseModel();
            if (request != null)
            {
                var entity = Mc.Util.ModelConverter.ConvertObject<ContractModel.OuterAPI.OuterAPISecretReport, SecretReportRecord>(request);
                entity.MallID = 10131;
                entity.MallName = "上海恒隆广场";
                await secretReportRepository.InsertAsync(entity);

                result.Code = 1;
            }
            else
            {
                result.Code = 0;
            }
            return result;
        }
        #endregion


        #region 港汇 地锁

        /// <summary>
        /// 获取地锁列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GHFloorLockListModel>>> GetFloorLockListByGH(GetMemberProfileRequest request)
        {
            var result = new ResponseModel<List<GHFloorLockListModel>>();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //验证 绿宝会员 是否为绿宝会员
            var response = await CheckEmerald(request);
            if (response.Code != 1 || response.Data != 1)
            {
                result.Code = 100000004;
                result.Message = "本功能仅对绿宝会员开放，点击返回";
                return result;
            }

            var parkingId = "53";
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "GHHL_FloorLockConfig",
            });
            if (configRes.Code == 1 && !string.IsNullOrEmpty(configRes.Data.ConfigValue))
            {
                var configValue = configRes.Data.ConfigValue;
                try
                {
                    var keys = JsonConvert.DeserializeObject<Dictionary<string, string>>(configValue);

                    if (keys.ContainsKey("parkingId"))
                    {
                        parkingId = keys["parkingId"];
                    }
                }
                catch (Exception)
                {
                }
            }

            Dictionary<string, string> dic = new Dictionary<string, string>()
            {
                { "parkingId", parkingId }
            };


            var floorLockResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetFloorLockListByGH",
                Args = new List<string> { dic.ToJson() }
            })).ConfigureAwait(false);

            if (floorLockResult.Code != (int)CodeEnum.Success)
            {
                result.Code = floorLockResult.Code;
                result.Message = floorLockResult.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : floorLockResult.Message;
                return result;
            }

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GHFloorLockListModelResponse>(floorLockResult.Data);


            if (bindResObj.errCode == "0" && !string.IsNullOrEmpty(bindResObj.parkingSpaceList))
            {
                result.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<GHFloorLockListModel>>(bindResObj.parkingSpaceList);
                return result;
            }
            result.Code = 0;
            result.Message = string.IsNullOrWhiteSpace(bindResObj.errMsg) ? "当前无可用地锁停车位" : bindResObj.errMsg;
            return result;

        }

        /// <summary>
        ///  降锁查询 地锁 状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> GetFloorLockUpdownStateByGH(GetGHGetFloorLockUpdownStateRequest request)
        {
            //根据降锁编号，查询降锁信息
            var result = new ResponseModel<string>();
            Dictionary<string, object> dic = new Dictionary<string, object>()
            {
                { "outLiftNum", request.RecordNo }
            };
            var lockResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetFloorLockStatusByGH",
                Args = new List<string> { dic.ToJson() }
            })).ConfigureAwait(false);


            if (lockResult.Code != (int)CodeEnum.Success)
            {
                result.Code = lockResult.Code;
                result.Message = lockResult.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : lockResult.Message;
                return result;
            }

            var lockResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GHGetFloorLockUpdownState>(lockResult.Data);

            if (lockResObj.errCode == "0" && lockResObj.liftResult)
            {
                //地锁升降时间
                var liftTime = DateTime.Now;
                DateTime.TryParseExact(lockResObj.liftTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out liftTime);

                //查询降锁记录                 //更新降锁记录表
                var recordData = await floorLockRecordRepo.GetAsync(x => x.RecordNo == request.RecordNo && x.MallID == request.MallID);
                if (recordData != null)
                {
                    if (lockResObj.lockState == "2" && recordData.State < 2) //降锁成功
                    {
                        if (recordData.State != 1)
                        {
                            recordData.Logs.Add(new FloorLockRecordLog
                            {
                                Operation = "主动查询降锁状态，降锁成功，变更降锁记录状态值",
                                UpdateTime = DateTime.Now,
                                Updator = recordData.UID.ToString()
                            });

                            if (lockResObj.parkingState == "1")
                            {
                                await floorLockRecordRepo.FindOneAndUpdateAsync(x => x.ID == recordData.ID, x => x.Set(f => f.State, 1).Set(f => f.Logs, recordData.Logs)
                                .Set(f => f.CarNo, lockResObj.carNumber).Set(f => f.DropLockTime, liftTime));
                            }
                            else
                            {
                                await floorLockRecordRepo.FindOneAndUpdateAsync(x => x.ID == recordData.ID, x => x.Set(f => f.State, 1).Set(f => f.Logs, recordData.Logs)
                                .Set(f => f.DropLockTime, liftTime));
                            }
                        }

                        result.Code = 1;
                        result.Message = "降锁成功";
                        return result;
                    }
                    else if (lockResObj.lockState == "1" && recordData.State == 1)//地锁 升起
                    {
                        recordData.Logs.Add(new FloorLockRecordLog
                        {
                            Operation = "主动查询降锁状态，地锁升起，变更降锁记录状态值",
                            UpdateTime = DateTime.Now,
                            Updator = recordData.UID.ToString()
                        });
                        //计算停车时长
                        string parkingTime = "";
                        if (recordData.DropLockTime.HasValue)
                        {
                            long nowDate = long.Parse(liftTime.ToTimestamp());//入参时间\
                            long dropTimestamp = long.Parse(recordData.DropLockTime.Value.ToTimestamp());//时间戳
                            var timediff = nowDate - dropTimestamp;
                            if (timediff > 0)
                            {
                                long hour = timediff / 3600;
                                long minute = (timediff % 3600) / 60;
                                long second = (timediff % 3600) % 60;
                                if (hour > 0)
                                {
                                    parkingTime = $"{hour}时";
                                }
                                if (minute > 0)
                                {
                                    parkingTime += $"{minute}分";
                                }
                                if (second > 0)
                                {
                                    parkingTime += $"{second}秒";
                                }
                            }
                        }
                        await floorLockRecordRepo.FindOneAndUpdateAsync(x => x.ID == recordData.ID, x => x.Set(f => f.State, 3).Set(f => f.Logs, recordData.Logs)
                        .Set(f => f.DepartureTime, liftTime).Set(f => f.ParkingTime, parkingTime));

                        result.Code = 1;
                        return result;
                    }
                    //地锁 查询 状态不对，可再次查询
                    result.Code = (int)CodeEnum.Error;
                    result.Data = request.RecordNo;
                    return result;
                }
                //没有查询到，不做处理
                result.Code = 1;
                return result;
            }
            result.Code = (int)CodeEnum.Error;
            result.Message = "升降锁查询失败";
            return result;

        }

        /// <summary>
        ///  确认降锁
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> ConfirmFloorLockUpdownStateByGH(GetFloorLockListRequest request)
        {
            //点击降锁
            //判断当前位置是否在1公里范围内  该车辆未在场，无法使用该权益， 返回首页

            ////验证 绿宝会员 是否为绿宝会员
            //var response = await CheckEmerald(new GetMemberProfileRequest {
            //        MallID = request.MallID,
            //        UID = request.UID
            //});
            //if (response.Code != 1 || response.Data != 1)
            //{
            //    return new ResponseModel<string> { Code = 100000004, Message = "本功能仅对绿宝会员开放，点击返回" };
            //}

            //查询会员最近一次降锁  请求是否完成 ；您已有车辆停放在地锁车位，返回首页
            var recordDB = await floorLockRecordRepo.GetFloorLockLiftRecordAsyncByGH(request.MallID, request.UID);

            if (recordDB != null && recordDB.Count > 0)
            {
                foreach (var recordModel in recordDB)
                {
                    if (!string.IsNullOrEmpty(recordModel.RecordNo) && recordModel.State < 2)
                    {
                        return new ResponseModel<string> { Code = (int)CodeEnum.Error, Data = recordModel.RecordNo, Message = "您已有车辆停放在地锁车位" };
                    }
                }
            }

            //调用接口 发起降锁信息  ；弹窗提示接口返回原因
            //弹窗展示该车位锁降锁成功( 降锁记录 入表 )，关闭弹窗后，页面自动刷新
            var OrderNo = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(FloorLockLiftRecord), "RecordNo", request.MallID);
            var ipAddress = GetIP();
            Dictionary<string, object> dic = new Dictionary<string, object>()
            {
                { "outDeviceNum", request.LockMac },            // 商户设备编号(枪编号) == request.LockMac;
                { "outLiftNum", OrderNo },
                { "liftKind", "2" },
                { "ip", ipAddress }
            };

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "SetFloorLockUpdownStateByGH",
                Args = new List<string> { dic.ToJson() }
            })).ConfigureAwait(false);


            var appId = "E1510BBD8";
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "GHHL_FloorLockConfig",
            });
            if (configRes.Code == 1 && !string.IsNullOrEmpty(configRes.Data.ConfigValue))
            {
                var configValue = configRes.Data.ConfigValue;
                try
                {
                    var keys = JsonConvert.DeserializeObject<Dictionary<string, string>>(configValue);

                    if (keys.ContainsKey("appId"))
                    {
                        appId = keys["appId"];
                    }
                }
                catch (Exception)
                {
                }
            }

            var record = new FloorLockLiftRecord
            {
                State = 0,//降锁发起成功，降锁中；
                RecordNo = OrderNo,
                MallID = request.MallID,
                UID = request.UID,
                LockName = request.LockName, //地锁编码
                LockMac = request.LockMac,//枪编码
                IPAddress = ipAddress,
                AppID = appId,
                Logs = new List<FloorLockRecordLog>()
            };

            #region 记录 增加卡号手机号
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                UserID = request.UID,
                MallID = request.MallID
            });
            if (mallcardRes.Code == 1)
            {
                record.Mobile = mallcardRes.Data.Mobile;
                record.CardNo = mallcardRes.Data.CardNo;
            }
            #endregion

            if (member.Code != (int)CodeEnum.Success)
            {
                var msg = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                record.Logs.Add(new FloorLockRecordLog
                {
                    Operation = "用户主动发起降锁失败",
                    UpdateTime = DateTime.Now,
                    Updator = request.UID.ToString()
                });
                record.State = 2;//接口请求失败，降锁失败
                record.Message = msg;
                await floorLockRecordRepo.InsertAsync(record);

                return new ResponseModel<string> { Code = 2, Message = msg };
            }

            record.Logs.Add(new FloorLockRecordLog
            {
                Operation = "用户主动降锁发起成功",
                UpdateTime = DateTime.Now,
                Updator = request.UID.ToString()
            });

            //降锁发起成功，记录入表 ；定时查询地锁状态
            await floorLockRecordRepo.InsertAsync(record);
            return new ResponseModel<string> { Code = 1, Data = OrderNo, Message = "降锁中" };

        }


        private static string GetIP()
        {
            try
            {
                string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]; }
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = System.Web.HttpContext.Current.Request.UserHostAddress; }
                if (ip.Contains(",")) { ip = ip.Split(',')[0]; }

                return ip;
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// 港汇 恒隆 地锁状态 通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> FloorLockStatusNotification(HengLongFloorLockRequest request)
        {
            var result = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();
            //主动升降锁 失败通知
            if (request.Event == "7" && request.IsOutLift == "1" && !string.IsNullOrEmpty(request.OutLiftNum))
            {
                //地锁通知，查询当前降锁编号订单
                var recordData = await floorLockRecordRepo.GetAsync(x => x.AppID == request.AppID && x.RecordNo == request.OutLiftNum && x.LockMac == request.OutDeviceNum);
                if (recordData == null)
                {
                    result.Code = 0;
                    result.Message = "未查询到相关订单";
                    return result;
                }
                if (recordData.Logs == null)
                {
                    recordData.Logs = new List<FloorLockRecordLog>();
                }
                recordData.Logs.Add(new FloorLockRecordLog
                {
                    Operation = "主动升降锁失败（控锁服务未响应等）",
                    UpdateTime = DateTime.Now,
                    Updator = "地锁通知回调"
                });
                await floorLockRecordRepo.FindOneAndUpdateAsync(x => x.ID == recordData.ID, x => x.Set(f => f.State, 2).Set(f => f.Logs, recordData.Logs));

            }

            //地锁升降时间
            var liftTime = DateTime.Now;
            DateTime.TryParseExact(request.LiftTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out liftTime);


            //地锁 自动 升起 通知
            if (request.Event == "0" && request.IsOutLift == "0" && request.LockState == "1")
            {
                //自动升锁通知，查询当前地锁降锁成功订单
                var recordList = await floorLockRecordRepo.GetListAsync(x => x.AppID == request.AppID && x.State == 1 && x.LockMac == request.OutDeviceNum);
                if (recordList.Count <= 0)
                {
                    result.Code = 0;
                    result.Message = "未查询到相关订单";
                    return result;
                }
                foreach (var record in recordList)
                {
                    if (record.Logs == null)
                    {
                        record.Logs = new List<FloorLockRecordLog>();
                    }
                    //降锁成功订单，收到地锁升起通知
                    //修改订单状态，为已完成
                    record.Logs.Add(new FloorLockRecordLog
                    {
                        Operation = "地锁状态升起通知",
                        UpdateTime = DateTime.Now,
                        Updator = "地锁通知回调"
                    });
                    //计算停车时长
                    string parkingTime = "";
                    if (record.DropLockTime.HasValue)
                    {
                        long nowDate = long.Parse(liftTime.ToTimestamp());//入参时间\
                        long dropTimestamp = long.Parse(record.DropLockTime.Value.ToTimestamp());//时间戳
                        var timediff = nowDate - dropTimestamp;
                        if (timediff > 0)
                        {
                            long hour = timediff / 3600;
                            long minute = (timediff % 3600) / 60;
                            long second = (timediff % 3600) % 60;
                            if (hour > 0)
                            {
                                parkingTime = $"{hour}时";
                            }
                            if (minute > 0)
                            {
                                parkingTime += $"{minute}分";
                            }
                            if (second > 0)
                            {
                                parkingTime += $"{second}秒";
                            }
                        }
                    }
                    await floorLockRecordRepo.FindOneAndUpdateAsync(x => x.ID == record.ID, x => x.Set(f => f.State, 3).Set(f => f.Logs, record.Logs).Set(f => f.DepartureTime, liftTime)
                    .Set(f => f.ParkingTime, parkingTime));
                }
            }

            //主动 下降 地锁通知
            if (request.Event == "1" && request.IsOutLift == "1" && request.LockState == "2") //&& !string.IsNullOrEmpty(request.OutLiftNum)
            {
                //降锁通知，查询当前降锁编号订单
                //var recordData = await floorLockRecordRepo.GetAsync(x => x.AppID == request.AppID && x.RecordNo == request.OutLiftNum && x.LockMac == request.OutDeviceNum);
                //自动升锁通知，查询当前地锁降锁成功订单
                var recordList = await floorLockRecordRepo.GetListAsync(x => x.AppID == request.AppID && x.State == 0 && x.LockMac == request.OutDeviceNum);
                if (recordList.Count <= 0)
                {
                    result.Code = 0;
                    result.Message = "未查询到相关订单";
                    return result;
                }
                foreach (var recordData in recordList)
                {
                    //判断记录 状态 // 降锁中 订单，支持修改状态
                    if (recordData.State == 0)
                    {
                        if (recordData.Logs == null)
                        {
                            recordData.Logs = new List<FloorLockRecordLog>();
                        }
                        recordData.Logs.Add(new FloorLockRecordLog
                        {
                            Operation = "地锁状态下降通知",
                            UpdateTime = DateTime.Now,
                            Updator = "地锁通知回调"
                        });
                        if (request.ParkingState == "1")
                        {
                            await floorLockRecordRepo.FindOneAndUpdateAsync(x => x.ID == recordData.ID, x => x.Set(f => f.State, 1).Set(f => f.Logs, recordData.Logs)
                            .Set(f => f.CarNo, request.CarNumber).Set(f => f.DropLockTime, liftTime));
                        }
                        else
                        {
                            await floorLockRecordRepo.FindOneAndUpdateAsync(x => x.ID == recordData.ID, x => x.Set(f => f.State, 1).Set(f => f.Logs, recordData.Logs).Set(f => f.DropLockTime, liftTime));
                        }
                    }
                }

            }

            result.Code = 1;
            return result;
        }
        #endregion



        #region 恒隆 2.45.	查询会员交易明细
        /// 恒隆 2.45.	查询会员交易明细
        /// <summary>
        /// 查询奖赏详细分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetTransactionDetailResponse> GetTransactionDetail(GetTransactionDetailRequest request)
        {
            if (request.MallID <= 0)
            {
                return new GetTransactionDetailResponse { Code = (int)CodeEnum.ParamsError, Message = "参数异常" };
            }

            if (request.UID > 0)
            {
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID
                });
                if (user.Code != 1 || user.Data == null)
                {
                    return new GetTransactionDetailResponse { Code = (int)CodeEnum.ParamsError, Message = user.Message };
                };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetTransactionDetail",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new GetTransactionDetailResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GetTransactionDetailModel>(member.Data);
            if (bindResObj != null)
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = 10000, ConfigKey = "Custom_HL_CommonConfig" });
                if (config != null && config.Data != null)
                {
                    var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(config.Data.ConfigValue) as JObject;
                    var pictureCer = configObj.Value<string>("TicketPictureCert");
                    if (string.IsNullOrWhiteSpace(pictureCer))
                    {
                        bindResObj.TicketPictureCode = "";
                    }
                    string[] configValueChinaEBICert = pictureCer.Split(',');
                    if (configValueChinaEBICert.Length != 2)
                    {
                        bindResObj.TicketPictureCode = "";
                    }
                    if (!string.IsNullOrEmpty(bindResObj.TicketPictureCode))
                    {
                        string decryptStr = Mc.Custom.Util.RSAHelper.RSADecryptEx(configValueChinaEBICert[1], bindResObj.TicketPictureCode);
                        bindResObj.TicketPictureCode = decryptStr;
                    }
                }
            }
            return new GetTransactionDetailResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }


        #endregion




        #region update
        /// <summary>
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> UpdateMemberCarNoList(UpdateOrderRequest request)
        {
            //异步处理
            var _ = Task.Run(async () =>
            {
                // Excel文件的URL地址
                // 创建WebClient对象
                WebClient webClient = new WebClient();
                // 下载Excel文件到内存流
                byte[] excelBytes = webClient.DownloadData(request.FileUrl);
                MemoryStream excelStream = new MemoryStream(excelBytes);
                // 使用XSSFWorkbook加载Excel文件
                XSSFWorkbook workbook = new XSSFWorkbook(excelStream);
                // 获取第一个Sheet
                ISheet sheet = workbook.GetSheetAt(0);
                // 遍历Sheet的内容
                for (int row = 1; row < sheet.LastRowNum; row++)
                {
                    IRow excelRow = sheet.GetRow(row);
                    if (excelRow != null)
                    {
                        // 原UserID
                        var userID = excelRow.GetCell(0).ToLong();
                        // 修改后UserID
                        var afterUserID = excelRow.GetCell(1).ToLong();
                        // 手机号
                        var mobile = excelRow.GetCell(2).ToString();
                        // MallID
                        var mallID = excelRow.GetCell(3).ToLong();

                        //查 原UserID 订单
                        var filter = MemberCarNoRepo.Filter.Where(e => e.UID == userID && e.MallID == mallID);
                        //查订单
                        var orderList = await memberCarNoRepo.GetListAsync(filter);
                        if (orderList != null && orderList.Count > 0)
                        {
                            foreach (var order in orderList)
                            {
                                await memberCarNoRepo.FindOneAndUpdateAsync(MemberCarNoRepo.Filter.Where(e => e.ID == order.ID), MemberCarNoRepo.Update
                                    .Set(e => e.UID, afterUserID));
                            }
                        }
                    }
                }
                // 关闭流和释放资源
                excelStream.Close();
                workbook.Close();

            });

            var result = new ResponseModel<bool>();

            return new ResponseModel<bool> { Code = 1, Data = true, Message = "成功" };
        }
        #endregion




    }
}

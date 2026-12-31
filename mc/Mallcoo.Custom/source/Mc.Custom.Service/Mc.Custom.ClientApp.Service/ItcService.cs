using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.Itc;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ITC;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity;
using Mc.Custom.Entity.ITC;
using Mc.Custom.Entity.Logs;
using Mc.Custom.Enum.ITC;
using Mc.Mall.Code;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ResponseModel = Mc.Custom.ClientApp.Service.ContractModel.ResponseModel;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// itc 
    /// </summary>
    public class ItcService
    {
        private static ItcMallCardInfoRepo itcMallCardInfoRepo => RepositoryContainer.Resolve<ItcMallCardInfoRepo>();

        private static UpgradeConfigRepo upgradeConfigRepo => RepositoryContainer.Resolve<UpgradeConfigRepo>();
        private static MLong_CustomRepostory<CustomCsTicketBonus> iTCCsTicketBonusRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomCsTicketBonus>>();
        private static MLong_CustomRepostory<ITCUserInfo> itcUserInfoRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ITCUserInfo>>();
        private static ConfigBaseRepository_Mongo<IFCConsumeConfig, long> IFCConsumeConfigRepository =>RepositoryContainer.Resolve<ConfigBaseRepository_Mongo<IFCConsumeConfig,long>>();
        /// <summary>
        /// 首笔积分计算清零时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ItcMQBonusChange(MQBonusChangeRequest request)
        {
            //if (request.Data.BonusAction == 10)
            //{
            //    return new MQNoResultResponse { Code = 0, Message = "注册奖励积分" };
            //}

            var lockKey = $"ItcMQBonusChange:{request.Data.MallID}:{request.Data.EventID}";
            // 加分布式锁
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(lockKey, 1, TimeSpan.FromMinutes(2));
            if (!isLock)
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1, Message = "重复调用" };


            if (request.Data.GetBonus <= 0)
            {
                return new MQNoResultResponse { Code = 0, Message = "减积分不处理" };
            }
            // 当前是否存在清零积分的记录
            #region 此部分暂时去掉 2020年12月16日
            //var itcMallCardInfo = await itcMallCardInfoRepo.GetAsync(o => o.MallID == request.Data.MallID
            //    && o.UID == request.Data.UserID && !o.IsClear);
            //if (itcMallCardInfo != null && itcMallCardInfo.ClearTime > DateTime.Now)
            //{
            //    // 清零积分
            //    await ClearItcBonus(new CommonRequest
            //    {
            //        MallID = request.Data.MallID
            //    });
            //} 
            #endregion
            if (!await itcMallCardInfoRepo.ExistsAsync(o => o.MallID == request.Data.MallID
               && o.UID == request.Data.UserID && !o.IsClear))
            {
                var card_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });

                if (card_res.Code != 1)
                {
                    return new MQNoResultResponse { Code = 0, Message = card_res.Message };
                }

                var itcMallCardInfo = new ItcMallCardInfo
                {
                    MallID = request.Data.MallID,
                    Mobile = card_res.Data.Mobile,
                    CardNo = card_res.Data.CardNo,
                    CreateTime = request.Data.CreateTime,
                    UID = card_res.Data.UID,
                    ClearTime = request.Data.CreateTime.AddYears(1)
                };
                await itcMallCardInfoRepo.InsertAsync(itcMallCardInfo);
            }
            return new MQNoResultResponse();
        }

        /// <summary>
        /// 清零积分逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ClearItcBonus(CommonRequest request)
        {
            var cardList = await itcMallCardInfoRepo.GetListAsync(x => x.MallID == request.MallID && x.ClearTime <= DateTime.Now && !x.IsClear);
            if (cardList != null && cardList.Count > 0)
            {
                foreach (var item in cardList)
                {
                    // 查询用户积分
                    var card_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                    {
                        ISRealBonus = true,
                        MallID = item.MallID,
                        UserID = item.UID
                    });
                    if (card_res.Code == 1)
                    {
                        if (card_res.Data.Bonus > 0)
                        {
                            var modify_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                            {
                                MallID = item.MallID,
                                UserID = item.UID,
                                //业务唯一单号
                                RefID = $"Itc{item.ClearTime.Year}{item.MallID}{item.UID}",
                                BonusTime = DateTime.Now,
                                BonusAction = ClientUser.Enum.BonusAction.BonusClear_Redu,
                                Bonus = -card_res.Data.Bonus,
                                Reason = "积分清零"
                            });
                            if (modify_res.Code != 1)
                            {
                                continue;
                            }
                        }
                        // 清零积分
                        item.RealClearTime = DateTime.Now;
                        item.IsClear = true;
                        item.ClearBonus = card_res.Data.Bonus;
                        await itcMallCardInfoRepo.UpdateOneAsync(o => o.ID == item.ID, item);
                    }
                }
            }
            return new MQNoResultResponse();
        }
        /// <summary>
        /// 清零积分任务
        /// </summary>
        /// <returns></returns>
        public static async Task ItcClearBonusJob(BaseRequest request)
        {
            var mid_s = "";
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
            {
                MallID = 10000,
                ConfigKey = "Custom_MQ_ItcClearBonusKey"
            });
            if (configRes.Code == 1)
            {
                mid_s = configRes.Data.ConfigValue;
            }
            if (string.IsNullOrEmpty(mid_s))
            {
                return;
            }

            var mallIDs = mid_s.Split(',').Select(o => long.Parse(o)).ToList();
            foreach (var mallid in mallIDs)
            {
                try
                {
                    var response = await ClearItcBonus(new CommonRequest
                    {
                        MallID = mallid
                    });

                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"积分清零失败：" + ex.ToString());
                }
            }
        }

        #region 会员资料
        /// <summary>
        /// 提交用户信息
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> PostUserInfo(PostUserInfoRequest request)
        {
            #region 解析请求的会员信息
            ITCUserInfo itcUser = null;
            try
            {
                itcUser = MergeUserInfo(request.mcSetting);
                if (itcUser == null)
                {
                    return new ContractModel.ResponseModel() { };
                }
            }
            catch
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            #endregion
            #region 获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.Mallid, UID = request.UID });
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                return new ResponseModel()
                {
                    Code = resUser.Code,
                    Message = resUser.Message,
                };
            }
            #endregion
            #region 获取会员信息
            var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.Mallid, UserID = request.UID });
            if (resCard.Code != CodeEnum.Success.GetValue())
            {
                return new ResponseModel()
                {
                    Code = resCard.Code,
                    Message = resCard.Message,
                };
            }
            #endregion
            #region 处理存入数据库的信息
            itcUser.UID = request.UID;
            itcUser.Mobile = resUser.Data.Mobile;
            itcUser.Status = AuditStatus.NotAudit;
            itcUser.CardNo = resCard.Data.CardNo;
            itcUser.MallID = request.Mallid;
            itcUser.CreateTime = DateTime.Now;
            await itcUserInfoRepostory.InsertAsync(itcUser);
            #endregion
            return new ResponseModel() { };
        }
        /// <summary>
        /// 转化数据
        /// </summary>
        /// <param name="userinfoStr"></param>
        public static ITCUserInfo MergeUserInfo(string userinfoStr)
        {
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
            //List<string> userinfolist = new List<string>();
            if (!string.IsNullOrWhiteSpace(userinfoStr))
            {

                JToken jodetail = JToken.Parse(userinfoStr);

                foreach (JProperty jp in jodetail)
                {
                    var k = jp.Name;
                    var v = jp.Value.ToString();
                    if (!userinfoDic.Keys.Contains(k))
                    {
                        userinfoDic.Add(k, v);
                    }
                }

            }
            if (userinfoDic.Count <= 0)
            {

                return null;
            }
            var userinfo = new ITCUserInfo();

            string temp = "";

            userinfo.UserName = userinfoDic.Keys.Contains(nameof(ITCUserInfo.UserName)) ? userinfoDic[nameof(ITCUserInfo.UserName)] : userinfo.UserName;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.Age)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.Age)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Age = null;
                }
                else
                {
                    int age = 0;
                    if (int.TryParse(temp, out age))
                    {
                        userinfo.Age = age;
                    }
                }
            }

            // userinfo.Gender = mallcardcmodel.Gender;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.Gender)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.Gender)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Gender = null;
                }
                else
                {
                    GenderType gender = 0;
                    if (GenderType.TryParse(temp, out gender))
                    {
                        userinfo.Gender = gender;
                    }
                }
            }
            //userinfoDic.Keys.Contains(nameof(UserInfo.Age)) ? userinfoDic[nameof(UserInfo.Age)] : userinfo.Age;
            //userinfo.Birthday = mallcardcmodel.Birthday;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.Birthday)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.Birthday)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Birthday = null;
                }
                else
                {
                    DateTime birthday;
                    if (DateTime.TryParse(temp, out birthday))
                    {
                        userinfo.Birthday = birthday;
                        //生日填写过的以生日为准计算年龄
                        var nowNum = 0;
                        var birNum = 0;
                        if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                            int.TryParse(birthday.ToString("yyyyMMdd"), out birNum))
                        {
                            userinfo.Age = (nowNum - birNum) / 10000;
                        }
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.ChildrenBirthday1)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.ChildrenBirthday1)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ChildrenBirthday1 = null;
                }
                else
                {
                    DateTime birthday;
                    if (DateTime.TryParse(temp, out birthday))
                    {
                        userinfo.ChildrenBirthday1 = birthday;
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.ChildrenBirthday2)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.ChildrenBirthday2)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ChildrenBirthday2 = null;
                }
                else
                {
                    DateTime birthday;
                    if (DateTime.TryParse(temp, out birthday))
                    {
                        userinfo.ChildrenBirthday2 = birthday;
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.ChildrenBirthday3)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.ChildrenBirthday3)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ChildrenBirthday3 = null;
                }
                else
                {
                    DateTime birthday;
                    if (DateTime.TryParse(temp, out birthday))
                    {
                        userinfo.ChildrenBirthday3 = birthday;
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.CredentialsType)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.CredentialsType)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.CredentialsType = CredentialsType.Nil;
                }
                else
                {
                    CredentialsType credentialsType = CredentialsType.Nil;
                    if (CredentialsType.TryParse(temp, out credentialsType))
                    {
                        userinfo.CredentialsType = credentialsType;
                    }
                }
            }

            userinfo.Credentials = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Credentials)) ? userinfoDic[nameof(ITCUserInfo.Credentials)] : userinfo.Credentials;
            userinfo.IDNum = userinfoDic.Keys.Contains(nameof(ITCUserInfo.IDNum)) ? userinfoDic[nameof(ITCUserInfo.IDNum)] : userinfo.IDNum;
            userinfo.Email = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Email)) ? userinfoDic[nameof(ITCUserInfo.Email)] : userinfo.Email;
            //userinfo.Education = mallcardcmodel.Education;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.Education)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.Education)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Education = null;
                }
                else
                {
                    Education education = Education.Secret;
                    if (Education.TryParse(temp, out education))
                    {
                        userinfo.Education = education;
                    }
                }
            }
            //userinfo.Marital = mallcardcmodel.Marital;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.Marital)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.Marital)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Marital = null;
                }
                else
                {
                    Marital marital = Marital.Secret;
                    if (Marital.TryParse(temp, out marital))
                    {
                        userinfo.Marital = marital;
                    }
                }
            }
            //userinfo.HasChildren = mallcardcmodel.HasChildren;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.HasChildren)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.HasChildren)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.HasChildren = null;
                }
                else
                {
                    HasChildren hasChildren = HasChildren.Secret;
                    if (HasChildren.TryParse(temp, out hasChildren))
                    {
                        userinfo.HasChildren = hasChildren;
                    }
                }
            }
            //userinfo.ChildrenCount = userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenCount)) ? userinfoDic[nameof(UserInfo.ChildrenCount)] : userinfo.ChildrenCount;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.ChildrenCount)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.ChildrenCount)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ChildrenCount = null;
                }
                else
                {
                    int childrenCount = 0;
                    if (int.TryParse(temp, out childrenCount))
                    {
                        userinfo.ChildrenCount = childrenCount;
                    }
                }
            }
            try
            {
                var provincialAreas = userinfoDic.Keys.Contains(nameof(ITCUserInfo.ProvincialAreas)) ? userinfoDic[nameof(ITCUserInfo.ProvincialAreas)] : userinfo.ProvincialAreas.ToString();
                userinfo.ProvincialAreas = provincialAreas;
            }
            catch { }
            userinfo.Address = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Address)) ? userinfoDic[nameof(ITCUserInfo.Address)] : userinfo.Address;
            userinfo.Business = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Business)) ? userinfoDic[nameof(ITCUserInfo.Business)] : userinfo.Business;
            //userinfo.Income = userinfoDic.Keys.Contains(nameof(UserInfo.Income)) ? userinfoDic[nameof(UserInfo.Income)] : userinfo.Income;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.Income)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.Income)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Income = null;
                }
                else
                {
                    Income income = 0;
                    if (Income.TryParse(temp, out income))
                    {
                        userinfo.Income = income;
                    }
                }
            }
            //userinfo.Conveyance = mallcardcmodel.Conveyance;

            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.Conveyance)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.Conveyance)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Conveyance = null;
                }
                else
                {
                    Conveyance conveyance = 0;
                    if (Conveyance.TryParse(temp, out conveyance))
                    {
                        userinfo.Conveyance = conveyance;
                    }
                }
            }
            userinfo.Wechat = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Wechat)) ? userinfoDic[nameof(ITCUserInfo.Wechat)] : userinfo.Wechat;
            userinfo.Reference = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Reference)) ? userinfoDic[nameof(ITCUserInfo.Reference)] : userinfo.Reference;
            userinfo.InviteCode = userinfoDic.Keys.Contains(nameof(ITCUserInfo.InviteCode)) ? userinfoDic[nameof(ITCUserInfo.InviteCode)] : userinfo.InviteCode;
            //userinfo.HobbyList = mallcardcmodel.HobbyList;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.HobbyList)))
            {
                var hobbyList = new List<Hobby>();
                temp = userinfoDic[nameof(ITCUserInfo.HobbyList)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.HobbyList = hobbyList;
                }
                else
                {
                    var arr = temp.Split(',').ToList();
                    if (arr != null && arr.Count > 0)
                    {
                        foreach (var a in arr)
                        {
                            Hobby hobby = 0;
                            if (Hobby.TryParse(a, out hobby))
                            {
                                hobbyList.Add(hobby);
                            }
                        }
                        userinfo.HobbyList = hobbyList;
                    }
                }
            }

            userinfo.ThirdCardNo = userinfoDic.Keys.Contains(nameof(ITCUserInfo.ThirdCardNo)) ? userinfoDic[nameof(ITCUserInfo.ThirdCardNo)] : userinfo.ThirdCardNo;
            // userinfo.IsPostal = mallcardcmodel.IsPostal;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.IsPostal)))
            {
                temp = userinfoDic[nameof(ITCUserInfo.IsPostal)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.IsPostal = null;
                }
                else
                {
                    if (temp == "1")
                    {
                        userinfo.IsPostal = true;
                    }
                    else if (temp == "0")
                    {
                        userinfo.IsPostal = false;
                    }
                }
            }
            //userinfo.FocusInfoList = mallcardcmodel.FocusInfoList;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.FocusInfoList)))
            {
                var focusInfoList = new List<FocusInfo>();
                temp = userinfoDic[nameof(ITCUserInfo.FocusInfoList)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.FocusInfoList = focusInfoList;
                }
                else
                {
                    var arr = temp.Split(',').ToList();
                    if (arr != null && arr.Count > 0)
                    {
                        foreach (var a in arr)
                        {
                            FocusInfo focusInfo = 0;
                            if (FocusInfo.TryParse(a, out focusInfo))
                            {
                                focusInfoList.Add(focusInfo);
                            }
                        }
                        userinfo.FocusInfoList = focusInfoList;
                    }
                }
            }
            //userinfo.AcceptInfoTypeList = mallcardcmodel.AcceptInfoTypeList;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.AcceptInfoTypeList)))
            {
                var acceptInfoTypeList = new List<AcceptInfoType>();
                temp = userinfoDic[nameof(ITCUserInfo.AcceptInfoTypeList)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                }
                else
                {
                    var arr = temp.Split(',').ToList();
                    if (arr != null && arr.Count > 0)
                    {
                        foreach (var a in arr)
                        {
                            AcceptInfoType acceptInfoType = 0;
                            if (AcceptInfoType.TryParse(a, out acceptInfoType))
                            {
                                acceptInfoTypeList.Add(acceptInfoType);
                            }
                        }
                        userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                    }
                }
            }
            //userinfo.ShoppingInterestList = mallcardcmodel.ShoppingInterestList;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.ShoppingInterestList)))
            {
                var shoppingInterestList = new List<ShoppingInterest>();
                temp = userinfoDic[nameof(ITCUserInfo.ShoppingInterestList)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ShoppingInterestList = shoppingInterestList;
                }
                else
                {
                    var arr = temp.Split(',').ToList();
                    if (arr != null && arr.Count > 0)
                    {
                        foreach (var a in arr)
                        {
                            ShoppingInterest shoppingInterest = 0;
                            if (ShoppingInterest.TryParse(a, out shoppingInterest))
                            {
                                shoppingInterestList.Add(shoppingInterest);
                            }
                        }
                        userinfo.ShoppingInterestList = shoppingInterestList;
                    }
                }
            }
            //userinfo.ActiveInterestList = mallcardcmodel.ActiveInterestList;
            if (userinfoDic.Keys.Contains(nameof(ITCUserInfo.ActiveInterestList)))
            {
                var activeInterestList = new List<ActiveInterest>();
                temp = userinfoDic[nameof(ITCUserInfo.ActiveInterestList)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ActiveInterestList = activeInterestList;
                }
                else
                {
                    var arr = temp.Split(',').ToList();
                    if (arr != null && arr.Count > 0)
                    {
                        foreach (var a in arr)
                        {
                            ActiveInterest activeInterest = 0;
                            if (ActiveInterest.TryParse(a, out activeInterest))
                            {
                                activeInterestList.Add(activeInterest);
                            }
                        }
                        userinfo.ActiveInterestList = activeInterestList;
                    }
                }
            }
            userinfo.CarNO = userinfoDic.Keys.Contains("CarNO") ? userinfoDic["CarNO"] : userinfo.CarNO;

            userinfo.Remark1 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark1)) ? userinfoDic[nameof(ITCUserInfo.Remark1)] : userinfo.Remark1;
            userinfo.Remark2 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark2)) ? userinfoDic[nameof(ITCUserInfo.Remark2)] : userinfo.Remark2;
            userinfo.Remark3 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark3)) ? userinfoDic[nameof(ITCUserInfo.Remark3)] : userinfo.Remark3;
            userinfo.Remark4 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark4)) ? userinfoDic[nameof(ITCUserInfo.Remark4)] : userinfo.Remark4;
            userinfo.Remark5 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark5)) ? userinfoDic[nameof(ITCUserInfo.Remark5)] : userinfo.Remark5;
            userinfo.Remark6 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark6)) ? userinfoDic[nameof(ITCUserInfo.Remark6)] : userinfo.Remark6;
            userinfo.Remark7 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark7)) ? userinfoDic[nameof(ITCUserInfo.Remark7)] : userinfo.Remark7;
            userinfo.Remark8 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark8)) ? userinfoDic[nameof(ITCUserInfo.Remark8)] : userinfo.Remark8;
            userinfo.Remark9 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark9)) ? userinfoDic[nameof(ITCUserInfo.Remark9)] : userinfo.Remark9;
            userinfo.Remark10 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark10)) ? userinfoDic[nameof(ITCUserInfo.Remark10)] : userinfo.Remark10;
            userinfo.Remark11 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark11)) ? userinfoDic[nameof(ITCUserInfo.Remark11)] : userinfo.Remark11;
            userinfo.Remark12 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark12)) ? userinfoDic[nameof(ITCUserInfo.Remark12)] : userinfo.Remark12;
            userinfo.Remark13 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark13)) ? userinfoDic[nameof(ITCUserInfo.Remark13)] : userinfo.Remark13;
            userinfo.Remark14 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark14)) ? userinfoDic[nameof(ITCUserInfo.Remark14)] : userinfo.Remark14;
            userinfo.Remark15 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark15)) ? userinfoDic[nameof(ITCUserInfo.Remark15)] : userinfo.Remark15;
            userinfo.Remark16 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark16)) ? userinfoDic[nameof(ITCUserInfo.Remark16)] : userinfo.Remark16;
            userinfo.Remark17 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark17)) ? userinfoDic[nameof(ITCUserInfo.Remark17)] : userinfo.Remark17;
            userinfo.Remark18 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark18)) ? userinfoDic[nameof(ITCUserInfo.Remark18)] : userinfo.Remark18;
            userinfo.Remark19 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark19)) ? userinfoDic[nameof(ITCUserInfo.Remark19)] : userinfo.Remark19;
            userinfo.Remark20 = userinfoDic.Keys.Contains(nameof(ITCUserInfo.Remark20)) ? userinfoDic[nameof(ITCUserInfo.Remark20)] : userinfo.Remark20;
            return userinfo;
        }
        /// <summary>
        ///判断是否提交过  返回1：未审核；2：审核通过,
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<int>> CheckPost(BaseMallIdRequest request, long UID)
        {
            #region 判断是否有审核通过的
            if (await itcUserInfoRepostory.ExistsAsync(x => x.IsDel == false && x.MallID == request.Mallid && x.UID == UID && x.Status == AuditStatus.AuditYes))
            {
                return new ContractModel.ResponseModel<int>()
                {
                    Data = AuditStatus.AuditYes.GetValue()
                };
            }
            #endregion

            #region 判断有审核中的
            if (await itcUserInfoRepostory.ExistsAsync(x => x.IsDel == false && x.MallID == request.Mallid && x.UID == UID && x.Status == AuditStatus.NotAudit))
            {
                return new ContractModel.ResponseModel<int>()
                {
                    Data = AuditStatus.NotAudit.GetValue()
                };
            }
            #endregion
            return new ContractModel.ResponseModel<int>()
            {
                Data = 0
            };
        }
        #endregion

        #region 升降级规则
        /// <summary>
        /// 升降级规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = cardRes.Code, Message = cardRes.Message };
            }

            #region 商场升降级规则

            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ClientUser.Service.ContractModel.GradeMarginConditionModelRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallCardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = mallCardRes.Code, Message = mallCardRes.Message };
            }

            if (mallCardRes.Data == null)
            {
                return new GetMallCardUpConditionResponse { Code = 1, Data = null, Message = mallCardRes.Message };
            }

            var upCondition = Mc.Util.ModelConverter.ConvertObject<Mc.ClientUser.Service.ContractModel.GradeMarginConditionModel, GetMallCardUpConditionModel>(mallCardRes.Data);
            if (mallCardRes.Data.GradeConditionList != null && mallCardRes.Data.GradeConditionList.Count > 0)
            {
                List<ContractModel.ITC.GradeConditionModel> conditionList = upCondition.GradeConditionList.Where(x => x.UpGradeTimeCondition != 3).ToList();
                var minCondition = conditionList.Where(x => x.ConditionValue == conditionList.Max(y => y.ConditionValue)).FirstOrDefault();
                if (minCondition != null)
                {
                    upCondition.ConditionSumValue = minCondition.ConditionSumValue;
                    upCondition.ConditionValue = minCondition.ConditionValue;
                    upCondition.CurrentConditionValue = minCondition.CurrentConditionValue;
                }
                foreach (ContractModel.ITC.GradeConditionModel cModel in upCondition.GradeConditionList)
                {
                    switch (cModel.UpGradeTimeCondition)
                    {
                        case 1:
                            cModel.UpGradeTimeConditionDes = "消费满";
                            break;
                        case 2:
                            cModel.UpGradeTimeConditionDes = "最近一年消费满";
                            break;
                        case 3:
                            cModel.UpGradeTimeConditionDes = "今日消费满";
                            break;
                        case 4:
                            cModel.UpGradeTimeConditionDes = "当月消费满";
                            break;
                        case 5:
                            cModel.UpGradeTimeConditionDes = "本财年内消费满";
                            break;
                        case 6:
                            cModel.UpGradeTimeConditionDes = "自办卡日起消费满";
                            break;
                        case 7:
                            cModel.UpGradeTimeConditionDes = "当前卡级内消费满";
                            break;
                        case 8:
                            cModel.UpGradeTimeConditionDes = "30日内消费满";
                            break;
                        case 9:
                            cModel.UpGradeTimeConditionDes = "90日内消费满";
                            break;
                        case 11:
                            cModel.UpGradeTimeConditionDes = "连续三个月内消费满";
                            break;
                        default:
                            cModel.UpGradeTimeConditionDes = "";
                            break;
                    }
                }
            }
            upCondition.CurrentMemberCardID = cardRes.Data.CardTypeID.HasValue ? cardRes.Data.CardTypeID.Value : mallCardRes.Data.CurrentMemberCardID;
            upCondition.CurrentMemberCardName = !string.IsNullOrEmpty(cardRes.Data.CardTitle) ? cardRes.Data.CardTitle : mallCardRes.Data.CurrentMemberCardName;
            #endregion


            #region 单笔消费规则

            var upgradeConfig = await upgradeConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (upgradeConfig != null && upgradeConfig.CommonPolicys != null && upCondition.MemberCardID > 0)
            {
                Entity.Upgrade.CommonPolicy commonPolicy = upgradeConfig.CommonPolicys.Where(e => e.NewCardType.ID == upCondition.MemberCardID).OrderByDescending(e => e.Amount).FirstOrDefault();
                //var graderecordRemark = $"单笔消费满RMB{commonPolicy.Amount}";
                if (commonPolicy != null)
                {
                    upCondition.SingleAmount = commonPolicy.Amount;
                }
            }
            #endregion

            return new GetMallCardUpConditionResponse
            {
                Code = 1,
                Data = upCondition
            };

            //return new GetMallCardUpConditionResponse { Code = 1, Data = null, Message = mallCardRes.Message };

        }


        #endregion


        #region 清零积分时间
        /// <summary>
        ///  清零积分时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetBounsClearTime(GetMallCardUpConditionRequest request)
        {

            // 当前是否存在清零积分的记录
            var itcMallCardInfo = await itcMallCardInfoRepo.GetAsync(o => o.MallID == request.MallID
                && o.UID == request.UID && !o.IsClear);
            if (itcMallCardInfo != null && itcMallCardInfo.ClearTime > DateTime.Now)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>()
                {
                    Data = itcMallCardInfo.ClearTime.ToString("yyyy-MM-dd")
                };
            }

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>()
            {
                Code = 0,
                Message = "不存在清零积分的记录"
            };
        }

        #endregion


        #region 获取商户消费凭证配置

        private static ITCShopConsumeVoucherRepository ShopConsumeVoucherRepository => RepositoryContainer.Resolve<ITCShopConsumeVoucherRepository>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<bool>> GetShopConsumeVoucher(ShopConsumeVoucherRequest request)
        {
            ContractModel.ResponseModel<bool> response = new ContractModel.ResponseModel<bool>()
            {
                Data = true,
                Code = 1
            };
            try
            {
                var consumeVouchers = await ShopConsumeVoucherRepository.GetShopConsumeVoucherByMallID(request.MallID, request.ShopID);
                if (consumeVouchers == null || !consumeVouchers.Any())
                {
                    response.Code = 1;
                    response.Data = false;
                    return response;
                }
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }
        #endregion

        const string ITC_CLEARBONUS_KEY = "Custom_MQ_ItcClearBonusKey";
        const long ITCMALLID = 11277;
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task itcSendClearBonusMessage()
        {
            long mallID = ITCMALLID;
            var time = DateTime.Now;
            var itcMallCards = await itcMallCardInfoRepo.GetListAsync(s => s.MallID == mallID && s.IsClear == false && !s.IsSendWeChatMsg && s.ClearTime < time.AddMonths(2));
            List<ExceptionLog> logs = new List<ExceptionLog>();
            ExceptionLog log = new ExceptionLog()
            {
                CreateTime = DateTime.Now,
                Exception = itcMallCards.Count.ToString(),
                MallID = mallID,
                Type = Enum.Logs.BusinessLogType.BusinessLog,
                TypeName = "ITC微信模板消息"
            };
            await exceptionLogRepo.InsertAsync(log);
            if (itcMallCards != null && itcMallCards.Any())
            {
                foreach (var itcMall in itcMallCards)
                {
                    var cardres = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                    {
                        MallID = itcMall.MallID,
                        UserID = itcMall.UID,
                        ISRealBonus = true
                    });
                    if (cardres.Code != 1 || cardres.Data == null)
                    {
                        continue;
                    }
                    var result = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    {
                        MallId = (int)itcMall.MallID,
                        UserId = itcMall.UID,
                        Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                        // 业务模块编号
                        BusinessModuleId = "point",
                        // 节点编号
                        BusinessNodeId = "PointExpireRemind",
                        Parameters = new Dictionary<string, string>
                        {
                            { "ExpireTime",itcMall.ClearTime.ToString("yyyy-MM-dd HH:mm:ss")},
                            { "ExpirePointTotal",cardres.Data.Bonus.ToString("F2")}
                        }
                    });
                    itcMall.IsSendWeChatMsg = true;
                    itcMall.SendTime = DateTime.Now;
                    await itcMallCardInfoRepo.UpdateOneAsync(s => s.ID == itcMall.ID, itcMall);
                }
            }
        }

        /// <summary>
        /// ITC客服台积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> IntegralBonus(SubMQConsumeBonus request)
        {
            var itcTicketBonusEntity = await iTCCsTicketBonusRepository.GetAsync(x => x.TradeID == request.TradeID && x.MallID == request.MallID);
            if (itcTicketBonusEntity != null && itcTicketBonusEntity.Status == Mc.Mall.Enum.PosTicketBonusStatus.Approving)
            {
                itcTicketBonusEntity.Bonus = request.Bonus;
                itcTicketBonusEntity.Status = Mc.Mall.Enum.PosTicketBonusStatus.Approved;
                await iTCCsTicketBonusRepository.UpdateOneAsync(x => x.ID == itcTicketBonusEntity.ID, itcTicketBonusEntity);
            }
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();

        }


        public static async Task<bool> saveIFCConsumeConfig(BaseMallIdUIDRequest request)
        {
            await IFCConsumeConfigRepository.InsertAsync(new IFCConsumeConfig()
            {
                MallID = request.Mallid,
                ID=request.UID,
                Rules = new List<Rule>()
            });
            return true;
        }
    }
}

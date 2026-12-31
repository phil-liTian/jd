using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.Mall.Entity;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.ClientUser.Enum;
using MongoDB.Driver;
using Mc.ClientUser.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using ResponseModel = Mc.ClientUser.Service.ContractModel.ResponseModel;
using ContractModel = Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Service.ContractModel.MPAPI;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// 会员接口
    /// </summary>
    public static class MemberService
    {
        #region 仓储 
        
        private static MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }


        private static RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }


        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static OperationLogRepo operationLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OperationLogRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        //public static UserTokenRepo userTokenRepo = new UserTokenRepo();

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }


        private static MemberTagRepo memberTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberTagRepo>();
            }
        }


        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }

        }


        private static ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }

        }


        #endregion

        #region 调整会员等级

        /// <summary>
        /// 修改会员等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeCardType(ChangeCardTypeRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID == 0 || request.ID == 0 || request.CardTypeID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }


            var mallcard = await mallCardRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.ID);//冻结也可以修改等级
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            if (mallcard.CardTypeID.HasValue && mallcard.CardTypeID.Value == request.CardTypeID)
            {
                res.Code = -1;
                res.Message = "当前等级已经是" + mallcard.CardTitle;
                return res;
            }
            object oldomcc = Newtonsoft.Json.JsonConvert.SerializeObject(mallcard);
            long? b_cardtypeid = mallcard.CardTypeID;
            string b_title = mallcard.CardTitle;


            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("MemberCardConfigID", request.CardTypeID.ToString());
            dict.Add("GraderecordRemark", request.Remark);
            dict.Add("GradeChangeType", ((int)GradeChangeType.ManualAdjust).ToString());
            //业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
            dict.Add("BusinessType", "3");
            //业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
            dict.Add("BusinessName", "MP后台");
            //业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
            dict.Add("BusinessParameter", "");
            ContractModel.UpdateMallCardRequest mallCardRequest = new ContractModel.UpdateMallCardRequest()
            {
                MallID = request.MallID,
                UID = mallcard.UID,
                Mobile = mallcard.Mobile,
                RefID_get = mallcard.RefID,
                CardNO_get = mallcard.CardNo,
                UpdterID = currentCMSUser.ID,
                Updator = currentCMSUser.Name,
                UpdateDic = dict
            };
            var updateMallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(mallCardRequest);
            if (updateMallCardRes.Code == 1)
            {
                var mCard = await mallCardRepo.GetAsync(t => t.ID == mallcard.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (mCard != null)
                {
                    object newomcc = Newtonsoft.Json.JsonConvert.SerializeObject(mCard);
                    await operationLogRepo.AddLog(request.MallID, currentCMSUser.ID, currentCMSUser.Name, "MallCard", 2, oldomcc, newomcc);
                }

                //消息中心信息变更埋点
                try
                {
                    MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                    {
                        //MallID = mallcard.MallID,
                        UserId = mallcard.UID
                    };
                    Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
                }
                catch { }

            }
            else
            {
                res.Code = updateMallCardRes.Code;
                res.Message = updateMallCardRes.Message;
            }
            return res;

        }
        #endregion

        #region 注销用户

        /// <summary>
        /// 注销用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> DoLoginOffUser(LoginOffMPRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            try
            {
                var user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status != Status.Deleted);
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }

                ContractModel.LoginOffRequest loginOffRequest = new ContractModel.LoginOffRequest()
                {
                    UserID = request.UserID,
                    MallID = request.MallID,
                    LoginOffType = (int)UserLoginOffType.LoginOff,
                    UserLoginOffWays = UserLoginOffWays.Mp,
                    Remarks = request.Remark,
                    Operator = currentCMSUser.Name,
                    OperatorID = currentCMSUser.ID
                };

                var logOffRes = await ClientUser.Service.Client.APIClient.GetInstance.LoginOffAsync(loginOffRequest);

                if (logOffRes.Code != 1)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = res.Message;
                    return res;
                }

                return res;

            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = ex.Message;
                return res;
            }

        }

        #endregion

        #region 冻结和启用用户
        /// <summary>
        /// 启用用户
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeEnabledStatus_User(UserChangeStatusMPRequest request,CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //根据ProjectType 查询，支持集团商场
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID) && t.Status == Status.Normal);
            if (projectConfig == null)
            {
                res.Code = CodeEnum.ConfigIsError.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var user = await userRepo.GetAsync(x => x.ID == request.UserID && x.ProjectType == projectConfig.ID);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, currentCMSUser.ID).Set(x => x.Updator, currentCMSUser.Name));
          

            ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
            {
                CreateTime = DateTime.Now,
                Remark = request.Remark,
                MallID = request.MallID,
                Updator = currentCMSUser.Name,
                UpdatorID = currentCMSUser.ID,
                UpdateStatus = Status.Normal,
                TableKeyID = user.ID,
                UserUpdateStatusType = UserUpdateStatusType.User
            };
            await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

            #region 用户冻结解冻发布订阅
            try
            {
                Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
                {
                    ProjectType = user.ProjectType,
                    MallID = user.MallID,
                    UserID = user.ID,
                    Mobile = user.Mobile,
                    UpdateStatus = Status.Normal,
                    UpdatorID = currentCMSUser.ID,
                    Updator = currentCMSUser.Name,
                    CreateTime = DateTime.Now,
                    Remark = request.Remark
                };
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
            }
            catch
            { }

            #endregion

            return res;
        }

        /// <summary>
        /// 冻结用户
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeDisabledStatus_User(UserChangeStatusMPRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //根据ProjectType 查询，支持集团商场
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID) && t.Status == Status.Normal);
            if (projectConfig == null)
            {
                res.Code = CodeEnum.ConfigIsError.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var user = await userRepo.GetAsync(x => x.ID == request.UserID && x.ProjectType == projectConfig.ID);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            try
            {
                Mc.ClientUser.Service.ContractModel.LoginOutRequest loginOutRequest = new ContractModel.LoginOutRequest();
                request.Header.Token = user.Token;
                request.MallID = user.MallID;
                request.UserID = user.ID;
                var logOutRes = await ClientUser.Service.Client.APIClient.GetInstance.LoginOutAsync(loginOutRequest);
            }
            catch
            {
            }

            await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, currentCMSUser.ID).Set(x => x.Updator, currentCMSUser.Name));
           

            ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
            {
                CreateTime = DateTime.Now,
                Remark = request.Remark,
                MallID = user.MallID,
                Updator = currentCMSUser.Name,
                UpdatorID = currentCMSUser.ID,
                UpdateStatus = Status.Freezed,
                TableKeyID = user.ID,
                UserUpdateStatusType = UserUpdateStatusType.User
            };
            await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

            #region 用户冻结解冻发布订阅
            try
            {
                Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
                {
                    ProjectType = user.ProjectType,
                    MallID = user.MallID,
                    UserID = user.ID,
                    Mobile = user.Mobile,
                    UpdateStatus = Status.Freezed,
                    UpdatorID = currentCMSUser.ID,
                    Updator = currentCMSUser.Name,
                    CreateTime = DateTime.Now,
                    Remark = request.Remark
                };
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserCS), "usertopic.userchangestatus." + mqUserCS.MallID, "usertopic");
            }
            catch
            { }

            #endregion

            return res;
        }
        #endregion

        #region 修改手机号

        /// <summary>
        /// 发送短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> PostSendCode(PostSendCodeRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                ContractModel.ChangeUserMobileRequest checkRequest = new ContractModel.ChangeUserMobileRequest
                {
                    MallID = request.MallID,
                    UID = request.UserID,
                    Mobile = request.Mobile,
                    Updator = currentCMSUser.Name,
                    UpdatorID = currentCMSUser.ID
                };
                var response = await ClientUser.Service.Client.APIClient.GetInstance.ChangeUserMobileCheckAsync(checkRequest);
                if (response != null)
                {
                    if (response.Code == 1)
                    {
                        ContractModel.SendSMSCodeRequest request1 = new ContractModel.SendSMSCodeRequest
                        {
                            MallID = request.MallID,
                            Mobile = request.Mobile,
                            GraphicType = 1,
                            Scene = MobileType.UpdatePhone,
                            SMSType = SMSType.ChangeMobile
                        };
                        var response1 = await ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(request1);
                        if (response1 != null)
                        {
                            if (response1.Code == 1)
                            {
                                return res;
                            }
                            else
                            {
                                res.Code = CodeEnum.Error.GetValue();
                                res.Message = response1.Message;
                                return res;
                            }
                        }
                        else
                        {
                            res.Code = CodeEnum.Error.GetValue();
                            res.Message = "操作失败，请重试！";
                            return res;
                        }
                    }
                    else
                    {
                        res.Code = CodeEnum.Error.GetValue();
                        res.Message = response.Message;
                        return res;
                    }
                }
                else
                {
                    res.Code = CodeEnum.Error.GetValue();
                    res.Message = "操作失败，请重试！";
                    return res;
                }
            }
            else
            {
                res.Code = CodeEnum.UserMobileNotExist.GetValue();
                res.Message = CodeEnum.UserMobileNotExist.GetDesc();
                return res;
            }
        }

        /// <summary>
        /// 修改手机号
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> PostChangeMobile(PostChangeMobileRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                //var mconfig = await mallConfigRepo.GetAsync(x => x.MallID == MallID, t => new { t.IsAllowChangeMobile });
                //if (mconfig == null || (mconfig != null && !mconfig.IsAllowChangeMobile))
                //{
                //    return Json(new { success = false, err = "暂不支持更换手机号，如需更换手机号，请先打开允许更换手机号的开关！" });
                //}
                ContractModel.ChangeUserMobileRequest checkRequest = new ContractModel.ChangeUserMobileRequest
                {
                    MallID = request.MallID,
                    UID = request.UserID,
                    Mobile = request.Mobile,
                    Updator = currentCMSUser.Name,
                    UpdatorID = currentCMSUser.ID
                };
                var response = await ClientUser.Service.Client.APIClient.GetInstance.ChangeUserMobileCheckAsync(checkRequest);
                if (response != null)
                {
                    if (response.Code == 1)
                    {
                        ContractModel.VerSMSCodeRequest request1 = new ContractModel.VerSMSCodeRequest
                        {
                            MallID = request.MallID,
                            SMSType = SMSType.ChangeMobile,
                            Mobile = request.Mobile,
                            Scene = MobileType.UpdatePhone,
                            VCode = request.VCode
                        };
                        var response1 = await ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(request1);
                        if (response1 != null)
                        {
                            if (response1.Code == 1)
                            {
                                ContractModel.ChangeUserMobileRequest request2 = new ContractModel.ChangeUserMobileRequest
                                {
                                    MallID = request.MallID,
                                    Mobile = request.Mobile,
                                    UID = request.UserID,
                                    Updator = currentCMSUser.Name,
                                    UpdatorID = currentCMSUser.ID
                                };
                                var response2 = await ClientUser.Service.Client.APIClient.GetInstance.ChangeUserMobileAsync(request2);
                                if (response2 != null)
                                {
                                    if (response2.Code == 1)
                                    {
                                        return res;
                                    }
                                    else
                                    {
                                        res.Code = CodeEnum.Error.GetValue();
                                        res.Message = response2.Message;
                                        return res;
                                    }
                                }
                                else
                                {
                                    res.Code = CodeEnum.Error.GetValue();
                                    res.Message = "操作失败，请重试！";
                                    return res;
                                }
                            }
                            else
                            {
                                res.Code = CodeEnum.Error.GetValue();
                                res.Message = response1.Message;
                                return res;
                            }
                        }
                        else
                        {
                            res.Code = CodeEnum.Error.GetValue();
                            res.Message = "操作失败，请重试！";
                            return res;
                        }
                    }
                    else
                    {
                        res.Code = CodeEnum.Error.GetValue();
                        res.Message = response.Message;
                        return res;
                    }
                }
                else
                {
                    res.Code = CodeEnum.Error.GetValue();
                    res.Message = "操作失败，请重试！";
                    return res;
                }

            }
            else
            {
                res.Code = CodeEnum.UserMobileNotExist.GetValue();
                res.Message = CodeEnum.UserMobileNotExist.GetDesc();
                return res;
            }
        }


        #endregion

        #region 用户资料编辑
        /// <summary>
        /// 获取用户资料(编辑)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserInfoEditGetResponse> UserInfoEdit(UserInfoEditGetRequest request)
        {
            UserInfoEditGetResponse res=new UserInfoEditGetResponse() { Data=new UserInfoEditGetModel() };
            res.Data.OpenID = "";
            long myuserID;
            var user = new User();
            user.MallID = request.MallID;
            var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(user.MallID) && s.Status != Status.Deleted);
            if (projectconfigObj != null)
            {
                user = await userRepo.GetAsync(x => projectconfigObj.IDList.Contains(x.MallID) && x.ID == request.UserID); //冻结也可以修改会员
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }

                if (user != null)
                {
                    var userinfo = await userInfoRepo.GetAsync(x => x.UID == user.ID);
                    if (userinfo != null)
                    {
                        if (userinfo.Birthday.HasValue)
                        {
                            //生日填写过的以生日为准计算年龄
                            var nowNum = 0;
                            var birNum = 0;
                            if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                                int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                            {
                                userinfo.Age = (nowNum - birNum) / 10000;
                            }
                        }
                        //出生年份有值的以出生年份为准计算年龄
                        if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
                        {
                            var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                            userinfo.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
                        }

                        res.Data.UserInfo = ModelConverter.ConvertObject<UserInfo, UserInfoV2CModel>(userinfo);
                    }
                  
                    var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == user.MallID && x.UserID == user.ID && x.Status == Status.Normal && x.SNSEnum == SNSType.WeiXin);
                    //usersnsinfolist.Where(x=>x.UserID==sc.ID).OrderByDescending(x=>x.UpdateTime).Select(x=>x.OauthID).FirstOrDefault();
                    res.Data.OpenID = usersnsinfolist.OrderByDescending(x => x.UpdateTime).Select(x => x.OauthID).FirstOrDefault();
                }

                var provinceList = await regionRepo.GetListAsync(x => x.Depth == 1 && x.Status == 1);
                if (provinceList?.Count > 0)
                {
                    res.Data.ProvinceList = ModelConverter.ConvertObject<List<Region>, List<RegionMPModel>>(provinceList);
                }

                var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == request.MallID);
                res.Data.MallCardSetting = ModelConverter.ConvertObject<MallCardSetting, MallCardSettingCModel>(mallCardSetting);
                res.Data.User = ModelConverter.ConvertObject<User, UserCModel> (user);

                //会员标签
                var membertaglist = await memberTagRepo.GetListAsync(x => x.MallID == request.MallID && x.IsDel == false);
                res.Data.MembertagList = ModelConverter.ConvertObject<List<MemberTag>, List<MemberTagCModel>>(membertaglist);

                //会员卡等级列表
                var mccList = await memberCardConfigRepo.GetList(request.MallID);
                if (mccList != null)
                {
                    res.Data.MccList= ModelConverter.ConvertObject<List<MemberCardConfig>, List<MemberCardConfigModel>>(mccList);
                }

                //其它信息
                List<string> cardSettingNames = new List<string>();
                if (mallCardSetting != null && mallCardSetting.RequiredFieldsList != null && mallCardSetting.RequiredFieldsList.Count > 0)
                {
                    cardSettingNames.AddRange(mallCardSetting.RequiredFieldsList.Select(o => o.Name));
                }
                if (mallCardSetting != null && mallCardSetting.ProfileFieldsList != null && mallCardSetting.ProfileFieldsList.Count > 0)
                {
                    cardSettingNames.AddRange(mallCardSetting.ProfileFieldsList.Select(o => o.Name));
                }

                var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
                if (mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
                {
                    var noMallCardSettings = mallcardfieldssettinglist.Where(o => !cardSettingNames.Contains(o.Name)).OrderBy(o => o.Sort).ToList();
                    if (noMallCardSettings != null && noMallCardSettings.Count > 0)
                    {
                        foreach (var item in noMallCardSettings)
                        {
                            if (item.Type == 0)
                                item.Type = MallCardFieldsType.Text;
                        }
                    }

                    res.Data.NoMallCardSettings = ModelConverter.ConvertObject<List<MallCardFieldsSetting>, List<MallCardFieldsSettingCModel>>(noMallCardSettings); 
                }
            }

            return res;
        }

        /// <summary>
        /// 编辑用户资料
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> PostUserInfoEdit(PostUserInfoEditRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (!string.IsNullOrEmpty(request.PostData))
            {
                try
                {
                    ContractModel.UserPostRequestV2 postRequestV2 = new ContractModel.UserPostRequestV2();
                    postRequestV2.UserPostCModel = new ContractModel.UserPostCModel();
                    postRequestV2.UserPostCModel.ID = request.UserID;
                    postRequestV2.UserPostCModel.MallID = request.MallID;
                    postRequestV2.UserPostCModel.Mobile = request.Mobile;
                    postRequestV2.UserPostCModel.DataSource = DataSource.ManagementBackstage;
                    postRequestV2.UserInfo = request.PostData;
                    postRequestV2.UserPostCModel.UpdatorID = currentCMSUser.ID;
                    postRequestV2.UserPostCModel.Updator = currentCMSUser.Name;
                    postRequestV2.ModifySource = 1;
                    try
                    {
                        var postUserRes = ClientUser.Service.Client.APIClient.GetInstance.PostUser(postRequestV2);

                        if (postUserRes.Code == 1)
                        {
                            object newomcc = Newtonsoft.Json.JsonConvert.SerializeObject(postRequestV2.UserInfo);
                            await operationLogRepo.AddLog(request.MallID, currentCMSUser.ID, currentCMSUser.Name, "UserInfo", 2, "", newomcc);
                            
                            return res;
                        }
                        else
                        {
                            res.Code = CodeEnum.Error.GetValue();
                            res.Message = postUserRes.Message;
                            return res;
                        }
                    }
                    catch (Exception ex)
                    {
                        res.Code = CodeEnum.Error.GetValue();
                        res.Message = ex.Message;
                        return res;
                    }
                }
                catch (Exception ex)
                {
                    res.Code = CodeEnum.Error.GetValue();
                    res.Message = "数据错误";
                    return res;
                }
            }
            else
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = "数据错误";
                return res;
            }
        }

        /// <summary>
        /// 用户资料修改记录明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.GetUserInfoChangeItemsResponse> UserInfoChangeHistoryDetail(UserInfoChangeHistoryDetailRequest request)
        {
            ContractModel.GetUserInfoChangeItemsResponse response =
                 new ContractModel.GetUserInfoChangeItemsResponse();

            if (request.MallID <= 0 || request.UserID <= 0 || request.HistoryID <= 0)
            {
                return response;
            }

            response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserInfoChangeItemsAsync(new ContractModel.GetUserInfoChangeItemsRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                HistoryID = request.HistoryID,
                PageSize = 100
            });

            return response;

        }

        #endregion

        #region 注销会员

        public static async Task<ResponseModel> DoLoginOffMallCard(LoginOffMallCardMPRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                var mallCard = await mallCardRepo.GetAsync(t => t.ID == request.MallCardID && t.MallID == request.MallID && t.Status != Status.Deleted);
                if (mallCard == null)
                {
                    res.Code = CodeEnum.MallCardIsNull.GetValue();
                    res.Message = CodeEnum.MallCardIsNull.GetDesc();
                    return res;
                }

                ContractModel.LoginOffMallCardRequest loginOffMallCardRequest = new ContractModel.LoginOffMallCardRequest()
                {
                    MallCardID = request.MallCardID,
                    MallID = request.MallID,
                    Remarks = request.Remark,
                    Operator = currentCMSUser.Name,
                    OperatorID = currentCMSUser.ID
                };

                var logOffRes = await ClientUser.Service.Client.APIClient.GetInstance.LoginOffMallCardAsync(loginOffMallCardRequest);

                if (logOffRes.Code != 1)
                {
                    res.Code = CodeEnum.Error.GetValue();
                    res.Message = logOffRes.Message;
                    return res;
                }

                return res;

            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = ex.Message;
                return res;
            }

        }

        #endregion

        #region 会员启用和禁用

        /// <summary>
        /// 启用会员
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeEnabledStatus_Member(MemberChangeStatusMPRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();

            var mallCard = await mallCardRepo.GetAsync(x => x.ID == request.MallCardID && x.MallID == request.MallID);
            DateTime curentTime = DateTime.Now;
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(g => g.ID == mallCard.MallID && g.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var objyz = await mallCardRepo.GetAsync(x => x.MallID == mallCard.MallID && x.Mobile == mallCard.Mobile && x.IsBindUser == true && x.Status == Status.Normal);
            if (objyz != null)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "已存在相同手机号码的会员";
                return res;
            }

            //通知线下
            var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
            var crmType = await userContext.CRMType(mallCard.MallID);
            mallCard.Status = Status.Normal;
            mallCard.UpdateTime = curentTime;
            mallCard.UpdatorID = currentCMSUser.ID;
            mallCard.Updator = currentCMSUser.Name;
            var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", request.Remark, null, null, status: Status.Normal, false);
            if (response.DStatus != 1)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = response.Message;
                return res;
            }

            //解冻会员的同时解冻用户
            await userRepo.FindOneAndUpdateAsync(x => x.ID == mallCard.UID && x.Status == Status.Freezed, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, currentCMSUser.ID).Set(x => x.Updator, currentCMSUser.Name));

            //CRMSaas3.0有修改会员状态发布订阅
            if (crmType != 6)
            {
                List<MallCard> mallCardList = new List<MallCard>();
                //会员池
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                {
                    mallCardList.Add(mallCard);
                }
                else
                {
                    //查询这个子集团下UID+CardNo+RefID+IsBindUser与当前会员卡相同的冻结状态下的会员卡集合
                    mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.CardNo == mallCard.CardNo && t.RefID == mallCard.RefID && t.IsBindUser == true && t.Status == Status.Freezed, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.Mobile, t.RefID, t.CardNo });
                }
                foreach (MallCard mallCardItem in mallCardList)
                {
                    await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, currentCMSUser.ID).Set(x => x.Updator, currentCMSUser.Name));

                    await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                    {
                        Remark = request.Remark,
                        TableKeyID = mallCardItem.ID,
                        //MallCardID = mallCardItem.ID,
                        MallID = mallCardItem.MallID,
                        CreateTime = curentTime,
                        UpdateStatus = Status.Normal,
                        Updator = currentCMSUser.Name,
                        UpdatorID = currentCMSUser.ID,
                        UserUpdateStatusType = UserUpdateStatusType.MallCard,
                        //UserID = mallCardItem.UID,
                        Desc = ""
                    });

                    #region 会员冻结解冻发布订阅
                    try
                    {
                        Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
                        {
                            MallID = mallCardItem.MallID,
                            UserID = mallCardItem.UID,
                            Mobile = mallCardItem.Mobile,
                            CardNo = mallCardItem.CardNo,
                            RefID = mallCardItem.RefID,
                            UpdateStatus = Status.Normal,
                            UpdatorID = currentCMSUser.ID,
                            Updator = currentCMSUser.Name,
                            CreateTime = curentTime,
                            Remark = request.Remark
                        };
                        MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
                    }
                    catch
                    { }

                    #endregion
                }
            }

            //推送口碑
            ContractModel.MallCardNotifyRequest nodifyRequest = new ContractModel.MallCardNotifyRequest
            {
                MallID = mallCard.MallID,
                UserID = mallCard.UID,
                Act = 1
            };
            try
            {
                await ClientUser.Service.Client.APIClient.GetInstance.MallCardNotifyAsync(nodifyRequest);
            }
            catch { }

            return res;
        }

        /// <summary>
        /// 禁用会员
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeDisabledStatus_Member(MemberChangeStatusMPRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();

            var mallCard = await mallCardRepo.GetAsync(x => x.ID == request.MallCardID && x.MallID == request.MallID);
            DateTime curentTime = DateTime.Now;
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(g => g.ID == mallCard.MallID && g.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            // 通知线下
            var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
            var crmType = await userContext.CRMType(mallCard.MallID);
            mallCard.Status = Status.Freezed;
            mallCard.UpdateTime = curentTime;
            mallCard.UpdatorID = currentCMSUser.ID;
            mallCard.Updator = currentCMSUser.Name;
            var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", request.Remark, null, null, status: Status.Freezed, false);
            if (response.DStatus != 1)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = response.Message;
                return res;
            }

            //CRMSaas3.0有修改会员状态发布订阅
            if (crmType != 6)
            {
                List<MallCard> mallCardList = new List<MallCard>();
                //会员池
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                {
                    mallCardList.Add(mallCard);
                }
                else
                {
                    //查询这个子集团下UID+CardNo+RefID+IsBindUser与当前会员卡相同的正常状态下的会员卡集合
                    mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.CardNo == mallCard.CardNo && t.RefID == mallCard.RefID && t.IsBindUser == true && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.Mobile, t.RefID, t.CardNo });
                }

                foreach (MallCard mallCardItem in mallCardList)
                {
                    await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, mallCardItem.ID).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, currentCMSUser.ID).Set(x => x.Updator, currentCMSUser.Name));
                    await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                    {
                        Remark = request.Remark,
                        TableKeyID = mallCardItem.ID,
                        MallID = mallCardItem.MallID,
                        CreateTime = curentTime,
                        UpdateStatus = Status.Freezed,
                        Updator = currentCMSUser.Name,
                        UpdatorID = currentCMSUser.ID,
                        UserUpdateStatusType = UserUpdateStatusType.MallCard,
                        Desc = ""
                    });

                    #region 会员冻结解冻发布订阅
                    try
                    {
                        Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
                        {
                            MallID = mallCardItem.MallID,
                            UserID = mallCardItem.UID,
                            Mobile = mallCardItem.Mobile,
                            CardNo = mallCardItem.CardNo,
                            RefID = mallCardItem.RefID,
                            UpdateStatus = Status.Freezed,
                            UpdatorID = currentCMSUser.ID,
                            Updator = currentCMSUser.Name,
                            CreateTime = curentTime,
                            Remark = request.Remark
                        };
                        MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
                    }
                    catch
                    { }

                    #endregion
                }
            }

            if (mallCard.IsBindUser)
            {
                //推送口碑
                ContractModel.MallCardNotifyRequest nodifyRequest = new ContractModel.MallCardNotifyRequest
                {
                    MallID = mallCard.MallID,
                    UserID = mallCard.UID,
                    Act = 3
                };
                try
                {
                    await ClientUser.Service.Client.APIClient.GetInstance.MallCardNotifyAsync(nodifyRequest);
                }
                catch { }
            }


            return res;
        }

        #endregion
    }
}

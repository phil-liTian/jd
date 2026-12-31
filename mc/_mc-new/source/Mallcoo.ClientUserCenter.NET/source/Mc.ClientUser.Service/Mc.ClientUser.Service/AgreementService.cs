using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    public static class AgreementService
    {
        #region 仓储
        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static UserAgreementConfigRepo userAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfigRepo>();
            }
        }
        private static UserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementRepo>();
            }
        }
        private static UserAgreementConfirmationRepo userAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfirmationRepo>();
            }
        }
        private static GroupUserAgreementConfigRepo groupUserAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfigRepo>();
            }
        }
        private static GroupUserAgreementRepo groupUserAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementRepo>();
            }
        }
        private static GroupUserAgreementConfirmationRepo groupUserAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfirmationRepo>();
            }
        }
        #endregion


        /// <summary>
        /// 用户协议缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> agreementConfigOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, GetUserAgreementConfigModel> agreementConfigDict = new ConcurrentDictionary<long, GetUserAgreementConfigModel>();

        /// <summary>
        /// 用户协议缓存修改
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="model"></param>
        private static void updAgreementConfigDict(long mallID, GetUserAgreementConfigModel model)
        {
            if (agreementConfigOutTimeDict.ContainsKey(mallID))
            {
                agreementConfigOutTimeDict.TryRemove(mallID, out _);
            }

            if (agreementConfigDict.ContainsKey(mallID))
            {
                agreementConfigDict.TryRemove(mallID, out _);
            }

            agreementConfigOutTimeDict.TryAdd(mallID, DateTime.Now.AddMinutes(10));
            agreementConfigDict.TryAdd(mallID, model);
        }

        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserAgreementConfigResponse> GetUserAgreementConfig(GetUserAgreementConfigRequest request)
        {
            GetUserAgreementConfigResponse res = new GetUserAgreementConfigResponse();
            res.Data = new GetUserAgreementConfigModel();
            res.Data.UserAgreement = new UserAgreementModel();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (agreementConfigOutTimeDict.ContainsKey(request.MallID)
                && agreementConfigOutTimeDict[request.MallID] > DateTime.Now
                && agreementConfigDict.ContainsKey(request.MallID))
            {
                res.Data = agreementConfigDict[request.MallID];
                return res;
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig != null)
            {
                if (userAgreementConfig.IsUseGroupUserAgreement)
                {
                    var mall = await mallrepo.GetAsync(t => t.ID == request.MallID && t.Status == Mall.Enum.Status.Normal);
                    if (mall == null)
                    {
                        res.Code = CodeEnum.MallNotExist.GetValue();
                        res.Message = CodeEnum.MallNotExist.GetDesc();
                        return res;
                    }

                    // 填充集团用户协议配置
                    var groupUserAgreementConfig = await groupUserAgreementConfigRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
                    if (groupUserAgreementConfig != null)
                    {
                        res.Data = ModelConverter.ConvertObject<GroupUserAgreementConfig, GetUserAgreementConfigModel>(groupUserAgreementConfig);
                    }
                    res.Data.MallID = request.MallID;

                    // 填充集团用户协议
                    var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
                    if (groupUserAgreement != null)
                    {
                        res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementModel>(groupUserAgreement);
                    }

                    updAgreementConfigDict(request.MallID, res.Data);
                    // 使用集团层用户协议，直接返回
                    return res;
                }
                else
                {
                    res.Data = ModelConverter.ConvertObject<UserAgreementConfig, GetUserAgreementConfigModel>(userAgreementConfig);
                }
            }

            var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
            if (userAgreement != null)
            {
                res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementModel>(userAgreement);
            }

            updAgreementConfigDict(request.MallID, res.Data);
            return res;
        }

        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckUserAgreementConfirmResponse> CheckUserAgreementConfirm(CheckUserAgreementConfirmRequest request)
        {
            CheckUserAgreementConfirmResponse res = new CheckUserAgreementConfirmResponse();
            res.Data = new CheckUserAgreementConfirmModel();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null || !userAgreementConfig.IsOpenUserAgreement)
            {
                return res;
            }

            var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
            if (userAgreement == null)
            {
                return res;
            }

            var userAC = await userAgreementConfirmationRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.UserAgreementID == userAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userAC == null && userAgreement.IsForcedConfirmation)
            {
                res.Data.IsNeedConfirmation = true;
                res.Data.UserAgreement = new UserAgreementModel();
                res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementModel>(userAgreement);
            }
            return res;
        }

        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UserAgreementConfirm(UserAgreementConfirmRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null || !userAgreementConfig.IsOpenUserAgreement)
            {
                return res;
            }

            //开启集团用户协议
            if (userAgreementConfig.IsUseGroupUserAgreement)
            {
                var mall = await mallrepo.GetAsync(t => t.ID == request.MallID);
                if (mall == null)
                {
                    res.Code = CodeEnum.MallNotExist.GetValue();
                    res.Message = CodeEnum.MallNotExist.GetDesc();
                }
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
                //开启集团用户协议，但又查不到，则去商场用户协议
                if (groupUserAgreement != null)
                {
                    var groupUserAC = await groupUserAgreementConfirmationRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UserID == request.UserID && t.UserAgreementID == groupUserAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                    if (groupUserAC == null)
                    {
                        var groupUserAgreementConfirmation = new GroupUserAgreementConfirmation()
                        {
                            GroupID = mall.GroupID.Value,
                            UserID = request.UserID,
                            UserAgreementID = groupUserAgreement.ID,
                            AgreementType = groupUserAgreement.AgreementShowType
                        };
                        await groupUserAgreementConfirmationRepo.InsertAsync(groupUserAgreementConfirmation);
                    }
                }

                return res;
            }

            var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
            if (userAgreement == null)
            {
                return res;
            }

            var userAC = await userAgreementConfirmationRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.UserAgreementID == userAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userAC == null)
            {
                //await userAgreementConfirmationRepo.InsertAsync(new UserAgreementConfirmation()
                //{
                //    MallID=request.MallID,
                //    UserID=request.UserID,
                //    UserAgreementID=userAgreement.ID,
                //});

                var userAgreementConfirmation = new UserAgreementConfirmation()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    UserAgreementID = userAgreement.ID,
                    AgreementType = userAgreement.AgreementShowType
                };

                await userAgreementConfirmationRepo.InsertAsync(userAgreementConfirmation);
                #region 用户协议确认事件订阅
                Mc.ClientUser.Business.UserBusniess.SendUserAgreementConfirmMQ(userAgreement.MallID, request.UserID, userAgreement.ID, userAgreement.AgreementVersionName, userAgreementConfirmation.CreateTime);
                #endregion
            }
            return res;
        }
    }
}

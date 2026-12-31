
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.EBService.Model;
using MongoDB.Bson;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Business.MQPublish;
using MallCoo.Framework.MongoDB;
using Org.BouncyCastle.Asn1.X509.Qualified;
using Org.BouncyCastle.Asn1.Ocsp;
using Mc.ClientUser.Entity.Task;
using NPOI.SS.Formula.Functions;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 招商定制服务
    /// </summary>
    public static class ZsskService
    {
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static MallRepo mallRego
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }

        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }

        /// <summary>
        /// userid保持一致(saas和pass)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CreateUserForPassResponse> CreateUserForPass(CreateUserForPassRequest request)
        {
            CreateUserForPassResponse res = new CreateUserForPassResponse();
            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            res.Data = new CreateUserForPassCModel();
            //判断user数据是否存在
            string key = string.Format("{0}{1}", projectConfig.ID, request.Mobile);
            var isexis = await UniqueIndexCache.Instance.Exist(1, key);
            if (isexis)
            {
                res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }
            var hasuser = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == request.Mobile && (t.Status == Mall.Enum.Status.Normal || t.Status == Status.Freezed), readPreference: ReadPreference.PrimaryPreferred);
            if (hasuser != null)
            {
                res.Data.UserID = hasuser.ID;
                return res;
            }

            var userid = await userRepo.CreateIncIDAsync();
            User user = new User() { ID = userid, ProjectType = projectConfig.ID, MallID = request.MallID, Mobile = request.Mobile };
            user.MallcooNo = await autoIncrementedRepo.GetIncValue(user.MallID, "User", "MallcooNo");
            user.NickName = UserBusniess.GetUserDefaultNickName(user.Mobile);
            user.Avatar = CommonBLL.DefaultAvatar;
            user.MobileVerStatus = MobileVerStatus.Authenticated;

            await userRepo.InsertAsync(user, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

          
            //生成userinfo
            var hasuserinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID && t.Status == Status.Normal);
            if (hasuserinfo == null)
            {
                var userinfo = new UserInfo();
                userinfo.UID = user.ID;
                userinfo.ProjectType = user.ProjectType;
                userinfo.MallID = user.MallID;
                await userInfoRepo.InsertAsync(userinfo);
            }

            res.Data.UserID = user.ID;
            return res;
        }

        public static async Task<ResponseModel> MemberCardSync(MallCardUpdateTaskRequest request)
        {
            ResponseModel res = new ResponseModel();
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.CardRefID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                List<long> listMallIdList = new List<long>();
                var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
                if (projectConfig != null && projectConfig.IDList != null && projectConfig.IDList.Count > 0)
                {
                    listMallIdList = projectConfig.IDList;
                }
                if (listMallIdList?.Count > 0)
                {
                    var listMallCard= await mallcardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.RefID == request.CardRefID 
                                && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
                    if(listMallCard!=null && listMallCard.Count > 0)
                    {
                        mallcard = listMallCard.LastOrDefault();
                    }    
                }
            }
            
            if (mallcard == null)
            {
                res.Code = -1;
                res.Message = "线上会员不存在";
                return res;
            }

            #region 触发会员同步
            await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = mallcard.MallID, UserID = mallcard.UID });
            #endregion

            return res;
        }
    }
}

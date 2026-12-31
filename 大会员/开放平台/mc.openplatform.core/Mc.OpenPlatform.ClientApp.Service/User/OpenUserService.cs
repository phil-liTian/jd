using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using UserModelV1 = Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using UserModelV2 = Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Model;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using System;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.User
{
    /// <summary>
    /// OpenUserService
    /// </summary>
    public class OpenUserService
    {
        #region 实例化

        /// <summary>
        /// 开放平台关联用户信息-异步仓储
        /// </summary>
        private static OpenUserRepositoryAsync ouRepAsync
        {
            get { return RepositoryContainer.Resolve<OpenUserRepositoryAsync>(); }
        }

        /// <summary>
        /// Ticket表-异步仓储
        /// </summary>
        private static OAuthTempTicketRepositoryAsync oattRepAsync
        {
            get { return RepositoryContainer.Resolve<OAuthTempTicketRepositoryAsync>(); }
        }

        #endregion


        /// <summary>
        /// 获取OpenUser ，单日48000
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="projectID"></param>
        /// <param name="devID"></param>
        /// <returns></returns>
        public async Task<UserModelV1.OpenUserModel> GetOpenUser(long userID, long projectID, long devID)
        {
            UserModelV1.OpenUserModel openUser = null;

            if (userID > 0)
            {
                var user = await ouRepAsync.GetUser(userID, projectID, devID);
                if (user == null)
                {
                    //创建OpenUser
                    user = new OpenUser()
                    {
                        CreateTime = DateTime.Now,
                        ProjectID = projectID,
                        DeveloperInfoID = devID,
                        Type = UserType.SP_Lapp,
                        UserID = userID,
                        OpenUserID = Mc.Util.GUDIHelper.GetBy16()
                    };

                    user = await ouRepAsync.AddOpenUser(user);
                }

                openUser = new UserModelV1.OpenUserModel()
                {
                    OpenUserID = user.OpenUserID
                };
            }

            return openUser;
        }

        /// <summary>
        /// 获取OpenUser ，单日36000
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="projectID"></param>
        /// <param name="devID"></param>
        /// <returns></returns>
        public async Task<UserModelV2.OpenUserModel> GetOpenUserWithTicket(long userID, long projectID, long devID)
        {
            UserModelV2.OpenUserModel openUser = null;

            if (userID > 0)
            {
                var user = await ouRepAsync.GetUser(userID, projectID, devID);
                if (user == null)
                {
                    //创建OpenUser
                    user = new OpenUser()
                    {
                        CreateTime = DateTime.Now,
                        ProjectID = projectID,
                        DeveloperInfoID = devID,
                        Type = UserType.SP_Lapp,
                        UserID = userID,
                        OpenUserID = Mc.Util.GUDIHelper.GetBy16()
                    };

                    user = await ouRepAsync.AddOpenUser(user);
                }


                #region 创建Ticket

                var oatt = new OAuthTempTicket();
                oatt.CreateTime = DateTime.Now;
                oatt.ProjectID = projectID;
                oatt.Ticket = Mc.Util.GUDIHelper.GetBy16();
                oatt.Type = UserType.SP_Lapp;
                oatt.UpdateTime = oatt.CreateTime;
                oatt.UserID = userID;
                oatt.DeveloperInfoID = devID;
                oatt.UpdateTime = oatt.CreateTime;//
                oatt.ID = oatt.Ticket + oatt.UserID.ToString();//
                //新增Ticket
                await oattRepAsync.InsertAsync(oatt);

                #endregion

                openUser = new UserModelV2.OpenUserModel()
                {
                    OpenUserID = user.OpenUserID,
                    Ticket = oatt.Ticket
                };
            }

            return openUser;
        }

    }
}

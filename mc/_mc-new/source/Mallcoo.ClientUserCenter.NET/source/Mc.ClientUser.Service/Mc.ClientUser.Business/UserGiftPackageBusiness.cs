using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public static class UserGiftPackageBusiness
    {
        private static UserGiftPackageRepo userGiftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserGiftPackageRepo>();
            }
        }
        private static GroupUserGiftPackageRepo groupUserGiftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserGiftPackageRepo>();
            }
        }

        private static GiftPackageRepo giftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftPackageRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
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
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }


        /// <summary>
        /// 赠送大礼包
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="giftPackageType">礼包类型</param>
        /// <returns></returns>
        public static async Task<bool> GiveGiftPackage(long mallID, long userID, Mall.Enum.GiftPackageType giftPackageType)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Mall.Enum.Status.Normal);
            if (mall == null)
            {
                return false;
            }
            var giftpackage = await giftPackageRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.GiftPackageType == giftPackageType);
            if (giftpackage != null && giftpackage.IsOpenPackage && giftpackage.StartDate < DateTime.Now && giftpackage.EndDate > DateTime.Now)
            {
                if (Mall.Enum.GiftPackageType.Register == giftPackageType)
                {
                    if (giftpackage.GetCondition == Mall.Enum.GetCondition.OpeningCard)
                    {
                        var userContext = await ThirdPartContext.GetUserHelper(mallID);
                        var mallcard = await userContext.GetMallCard(mallID, userID: userID);
                        // var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

                        if (mallcard != null)
                        {
                            UserGiftPackage hisory = null;
                            #region New
                            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));

                            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);

                            GroupUserGiftPackage groupusergiftpackage = null;

                            if ((Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.CloudSingleMall || (Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.ThirdCRM)
                            {

                                //先根据UserID获取
                                hisory = await userGiftPackageRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                //获取不到再根据手机号获取
                                if (hisory == null)
                                {
                                    hisory = await userGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                }
                                if (hisory == null)
                                {
                                    UserGiftPackage usergiftpackage = new UserGiftPackage()
                                    {
                                        MallID = mallID,
                                        UserID = userID,
                                        GiftPackageID = giftpackage.ID,
                                        GiftPackageName = "新人大礼包",
                                        GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                        GiftPackageRefID = giftpackage.PID,
                                        Mobile = mallcard.Mobile
                                    };
                                    await userGiftPackageRepo.InsertAsync(usergiftpackage);
                                    GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                                    {
                                        ProjectType = projectConfig != null ? projectConfig.ID : 0,
                                        UserID = userID,
                                        GiftPackageID = giftpackage.ID,
                                        GiftPackageName = "新人大礼包",
                                        GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                        GiftPackageRefID = giftpackage.PID,
                                        Mobile = mallcard.Mobile,
                                        GroupID = mall.GroupID,
                                        SubGroupID = mall.SubGroupID
                                    };
                                    await groupUserGiftPackageRepo.InsertAsync(newgugp);
                                }
                            }
                            else
                            {
                                long businessPoolID = 0;
                                if ((Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM2 || (Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM)
                                {
                                    //先根据UserID获取
                                    groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.UserID == userID && t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    //获取不到再根据手机号获取
                                    if (groupusergiftpackage == null)
                                    {
                                        groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    }
                                }
                                else if ((Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM3 || (Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM3)
                                {
                                    var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);

                                    businessPoolID = userBusinessBonusPool.ID;
                                    //先根据UserID获取
                                    groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.UserID == userID && t.GroupID == mall.GroupID && t.BusinessPoolID == businessPoolID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    //获取不到再根据手机号获取
                                    if (groupusergiftpackage == null)
                                    {
                                        groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.GroupID == mall.GroupID && t.BusinessPoolID == businessPoolID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    }
                                }
                                if (groupusergiftpackage == null)
                                {
                                    //先根据UserID获取
                                    hisory = await userGiftPackageRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    //获取不到再根据手机号获取
                                    if (hisory == null)
                                    {
                                        hisory = await userGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    }
                                    if (hisory == null)
                                    {
                                        UserGiftPackage usergiftpackage = new UserGiftPackage()
                                        {
                                            MallID = mallID,
                                            UserID = userID,
                                            GiftPackageID = giftpackage.ID,
                                            GiftPackageName = "新人大礼包",
                                            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                            GiftPackageRefID = giftpackage.PID,
                                            Mobile = mallcard.Mobile
                                        };
                                        await userGiftPackageRepo.InsertAsync(usergiftpackage);
                                        GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                                        {
                                            ProjectType = projectConfig != null ? projectConfig.ID : 0,
                                            UserID = userID,
                                            GiftPackageID = giftpackage.ID,
                                            GiftPackageName = "新人大礼包",
                                            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                            GiftPackageRefID = giftpackage.PID,
                                            Mobile = mallcard.Mobile,
                                            GroupID = mall.GroupID,
                                            SubGroupID = mall.SubGroupID,
                                            BusinessPoolID = businessPoolID


                                        };
                                        await groupUserGiftPackageRepo.InsertAsync(newgugp);
                                    }
                                }

                            }
                            #endregion
                            #region Old
                            //var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                            //if (projectConfig != null && projectConfig.IsGroupMember)
                            //{
                            //    var groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.ProjectType == projectConfig.ID && (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                            //    if (groupusergiftpackage == null)
                            //    {
                            //        hisory = await userGiftPackageRepo.GetAsync(t => (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                            //        if (hisory == null)
                            //        {
                            //            UserGiftPackage usergiftpackage = new UserGiftPackage()
                            //            {
                            //                MallID = mallID,
                            //                UserID = userID,
                            //                GiftPackageID = giftpackage.ID,
                            //                GiftPackageName = "新人大礼包",
                            //                GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //                GiftPackageRefID = giftpackage.PID,
                            //                Mobile = mallcard.Mobile
                            //            };
                            //            await userGiftPackageRepo.InsertAsync(usergiftpackage);
                            //            GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                            //            {
                            //                ProjectType = projectConfig.ID,
                            //                UserID = userID,
                            //                GiftPackageID = giftpackage.ID,
                            //                GiftPackageName = "新人大礼包",
                            //                GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //                GiftPackageRefID = giftpackage.PID,
                            //                Mobile = mallcard.Mobile
                            //            };
                            //            await groupUserGiftPackageRepo.InsertAsync(newgugp);
                            //        }

                            //    }
                            //}
                            //else
                            //{
                            //    hisory = await userGiftPackageRepo.GetAsync(t => (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                            //    if (hisory == null)
                            //    {
                            //        UserGiftPackage usergiftpackage = new UserGiftPackage()
                            //        {
                            //            MallID = mallID,
                            //            UserID = userID,
                            //            GiftPackageID = giftpackage.ID,
                            //            GiftPackageName = "新人大礼包",
                            //            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //            GiftPackageRefID = giftpackage.PID,
                            //            Mobile = mallcard.Mobile
                            //        };
                            //        await userGiftPackageRepo.InsertAsync(usergiftpackage);
                            //        GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                            //        {
                            //            ProjectType = projectConfig.ID,
                            //            UserID = userID,
                            //            GiftPackageID = giftpackage.ID,
                            //            GiftPackageName = "新人大礼包",
                            //            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //            GiftPackageRefID = giftpackage.PID,
                            //            Mobile = mallcard.Mobile
                            //        };
                            //        await groupUserGiftPackageRepo.InsertAsync(newgugp);
                            //    }
                            //}
                            #endregion

                            return true;
                        }
                    }
                    else if (giftpackage.GetCondition == Mall.Enum.GetCondition.OpenCardAndVerifyMobile)
                    {
                        //UserGiftPackage hisory = null;
                        var mallcard = await mallCardRepo.GetAsync(t => t.UID == userID && t.MallID == mallID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        var user = await userRepo.GetAsync(t => t.ID == userID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (mallcard != null && user != null && user.MobileVerStatus == Mall.Enum.MobileVerStatus.Authenticated)
                        {
                            UserGiftPackage hisory = null;
                            #region New
                            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);

                            GroupUserGiftPackage groupusergiftpackage = null;

                            if ((Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.CloudSingleMall || (Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.ThirdCRM)
                            {
                                //先根据UserID获取
                                hisory = await userGiftPackageRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                //获取不到再根据手机号获取
                                if (hisory == null)
                                {
                                    hisory = await userGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                }
                                if (hisory == null)
                                {
                                    UserGiftPackage usergiftpackage = new UserGiftPackage()
                                    {
                                        MallID = mallID,
                                        UserID = userID,
                                        GiftPackageID = giftpackage.ID,
                                        GiftPackageName = "新人大礼包",
                                        GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                        GiftPackageRefID = giftpackage.PID,
                                        Mobile = mallcard.Mobile
                                    };
                                    await userGiftPackageRepo.InsertAsync(usergiftpackage);
                                    GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                                    {
                                        ProjectType = projectConfig != null ? projectConfig.ID : 0,
                                        UserID = userID,
                                        GiftPackageID = giftpackage.ID,
                                        GiftPackageName = "新人大礼包",
                                        GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                        GiftPackageRefID = giftpackage.PID,
                                        Mobile = mallcard.Mobile,
                                        GroupID = mall.GroupID,
                                        SubGroupID = mall.SubGroupID
                                    };
                                    await groupUserGiftPackageRepo.InsertAsync(newgugp);
                                }
                            }
                            else
                            {
                                long businessPoolID = 0;
                                if ((Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM2 || (Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM)
                                {
                                    //先根据UserID获取
                                    groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.UserID == userID && t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    //获取不到再根据手机号获取
                                    if (groupusergiftpackage == null)
                                    {
                                        groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    }
                                }
                                else if ((Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM3 || (Mall.Enum.CRMType)mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM3)
                                {
                                    var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);

                                    businessPoolID = userBusinessBonusPool.ID;
                                    //先根据UserID获取
                                    groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.UserID == userID && t.GroupID == mall.GroupID && t.BusinessPoolID == businessPoolID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    //获取不到再根据手机号获取
                                    if (groupusergiftpackage == null)
                                    {
                                        groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.GroupID == mall.GroupID && t.BusinessPoolID == businessPoolID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    }
                                }
                                if (groupusergiftpackage == null)
                                {
                                    //先根据UserID获取
                                    hisory = await userGiftPackageRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    //获取不到再根据手机号获取
                                    if (hisory == null)
                                    {
                                        hisory = await userGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                                    }
                                    if (hisory == null)
                                    {
                                        UserGiftPackage usergiftpackage = new UserGiftPackage()
                                        {
                                            MallID = mallID,
                                            UserID = userID,
                                            GiftPackageID = giftpackage.ID,
                                            GiftPackageName = "新人大礼包",
                                            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                            GiftPackageRefID = giftpackage.PID,
                                            Mobile = mallcard.Mobile
                                        };
                                        await userGiftPackageRepo.InsertAsync(usergiftpackage);
                                        GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                                        {
                                            ProjectType = projectConfig != null ? projectConfig.ID : 0,
                                            UserID = userID,
                                            GiftPackageID = giftpackage.ID,
                                            GiftPackageName = "新人大礼包",
                                            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                                            GiftPackageRefID = giftpackage.PID,
                                            Mobile = mallcard.Mobile,
                                            GroupID = mall.GroupID,
                                            SubGroupID = mall.SubGroupID,
                                            BusinessPoolID = businessPoolID
                                        };
                                        await groupUserGiftPackageRepo.InsertAsync(newgugp);
                                    }

                                }
                            }

                            #endregion
                            #region Old
                            //var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                            //if (projectConfig != null && projectConfig.IsGroupMember)
                            //{
                            //    var groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.ProjectType == projectConfig.ID && (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                            //    if (groupusergiftpackage == null)
                            //    {
                            //        var hisory = await userGiftPackageRepo.GetAsync(t => (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                            //        if (hisory == null)
                            //        {

                            //            UserGiftPackage usergiftpackage = new UserGiftPackage()
                            //            {
                            //                MallID = mallID,
                            //                UserID = userID,
                            //                GiftPackageID = giftpackage.ID,
                            //                GiftPackageName = "新人大礼包",
                            //                GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //                GiftPackageRefID = giftpackage.PID,
                            //                Mobile = mallcard.Mobile
                            //            };

                            //            await userGiftPackageRepo.InsertAsync(usergiftpackage);
                            //            GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                            //            {
                            //                ProjectType = projectConfig.ID,
                            //                UserID = userID,
                            //                GiftPackageID = giftpackage.ID,
                            //                GiftPackageName = "新人大礼包",
                            //                GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //                GiftPackageRefID = giftpackage.PID,
                            //                Mobile = mallcard.Mobile
                            //            };
                            //            await groupUserGiftPackageRepo.InsertAsync(newgugp);
                            //        }
                            //    }
                            //}
                            //else
                            //{
                            //    var hisory = await userGiftPackageRepo.GetAsync(t => (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.Register);
                            //    if (hisory == null)
                            //    {

                            //        UserGiftPackage usergiftpackage = new UserGiftPackage()
                            //        {
                            //            MallID = mallID,
                            //            UserID = userID,
                            //            GiftPackageID = giftpackage.ID,
                            //            GiftPackageName = "新人大礼包",
                            //            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //            GiftPackageRefID = giftpackage.PID,
                            //            Mobile = mallcard.Mobile
                            //        };

                            //        await userGiftPackageRepo.InsertAsync(usergiftpackage);
                            //        GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                            //        {
                            //            ProjectType = projectConfig.ID,
                            //            UserID = userID,
                            //            GiftPackageID = giftpackage.ID,
                            //            GiftPackageName = "新人大礼包",
                            //            GiftPackageType = Mall.Enum.GiftPackageType.Register,
                            //            GiftPackageRefID = giftpackage.PID,
                            //            Mobile = mallcard.Mobile
                            //        };
                            //        await groupUserGiftPackageRepo.InsertAsync(newgugp);
                            //    }
                            //}
                            #endregion
                            return true;
                        }
                    }
                }
                else if (Mall.Enum.GiftPackageType.PerfectData == giftPackageType)
                {
                    var userContext = await ThirdPartContext.GetUserHelper(mallID);
                    var mallcard = await userContext.GetMallCard(mallID, userID: userID);

                    if (mallcard != null)
                    {
                        #region New
                        var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                        if (mall.GroupID.HasValue && mall.SubGroupID.HasValue)
                        {
                            //先根据UserID获取
                            var groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.UserID == userID && t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                            //获取不到再根据手机号获取
                            if (groupusergiftpackage == null)
                            {
                                groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                            }
                            if (groupusergiftpackage == null)
                            {
                                //先根据UserID获取
                                var hisory = await userGiftPackageRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                                //获取不到再根据手机号获取
                                if (hisory == null)
                                {
                                    hisory = await userGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                                }
                                if (hisory == null)
                                {
                                    UserGiftPackage usergiftpackage = new UserGiftPackage()
                                    {
                                        MallID = mallID,
                                        UserID = userID,
                                        GiftPackageID = giftpackage.ID,
                                        GiftPackageName = "完善个人资料大礼包",
                                        GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                                        GiftPackageRefID = giftpackage.PID,
                                        Mobile = mallcard.Mobile
                                    };

                                    await userGiftPackageRepo.InsertAsync(usergiftpackage);
                                    GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                                    {
                                        ProjectType = projectConfig != null ? projectConfig.ID : 0,
                                        UserID = userID,
                                        GiftPackageID = giftpackage.ID,
                                        GiftPackageName = "完善个人资料大礼包",
                                        GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                                        GiftPackageRefID = giftpackage.PID,
                                        Mobile = mallcard.Mobile,
                                        GroupID = mall.GroupID,
                                        SubGroupID = mall.SubGroupID
                                    };
                                    await groupUserGiftPackageRepo.InsertAsync(newgugp);
                                }
                            }
                        }
                        else
                        {
                            //先根据UserID获取
                            var hisory = await userGiftPackageRepo.GetAsync(t => t.UserID == userID && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                            //获取不到再根据手机号获取
                            if (hisory == null)
                            {
                                hisory = await userGiftPackageRepo.GetAsync(t => t.Mobile == mallcard.Mobile && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                            }
                            if (hisory == null)
                            {
                                UserGiftPackage usergiftpackage = new UserGiftPackage()
                                {
                                    MallID = mallID,
                                    UserID = userID,
                                    GiftPackageID = giftpackage.ID,
                                    GiftPackageName = "完善个人资料大礼包",
                                    GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                                    GiftPackageRefID = giftpackage.PID,
                                    Mobile = mallcard.Mobile
                                };

                                await userGiftPackageRepo.InsertAsync(usergiftpackage);
                                GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                                {
                                    ProjectType = projectConfig != null ? projectConfig.ID : 0,
                                    UserID = userID,
                                    GiftPackageID = giftpackage.ID,
                                    GiftPackageName = "完善个人资料大礼包",
                                    GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                                    GiftPackageRefID = giftpackage.PID,
                                    Mobile = mallcard.Mobile,
                                    GroupID = mall.GroupID,
                                    SubGroupID = mall.SubGroupID
                                };
                                await groupUserGiftPackageRepo.InsertAsync(newgugp);
                            }
                        }
                        #endregion
                        #region Old
                        //if (projectConfig != null && projectConfig.IsGroupMember)
                        //{
                        //    var groupusergiftpackage = await groupUserGiftPackageRepo.GetAsync(t => t.ProjectType == projectConfig.ID && (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                        //    if (groupusergiftpackage == null)
                        //    {
                        //        var hisory = await userGiftPackageRepo.GetAsync(t => (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                        //        if (hisory == null)
                        //        {
                        //            UserGiftPackage usergiftpackage = new UserGiftPackage()
                        //            {
                        //                MallID = mallID,
                        //                UserID = userID,
                        //                GiftPackageID = giftpackage.ID,
                        //                GiftPackageName = "完善个人资料大礼包",
                        //                GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                        //                GiftPackageRefID = giftpackage.PID,
                        //                Mobile = mallcard.Mobile
                        //            };

                        //            await userGiftPackageRepo.InsertAsync(usergiftpackage);
                        //            GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                        //            {
                        //                ProjectType = projectConfig.ID,
                        //                UserID = userID,
                        //                GiftPackageID = giftpackage.ID,
                        //                GiftPackageName = "完善个人资料大礼包",
                        //                GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                        //                GiftPackageRefID = giftpackage.PID,
                        //                Mobile = mallcard.Mobile
                        //            };
                        //            await groupUserGiftPackageRepo.InsertAsync(newgugp);
                        //        }
                        //    }
                        //}
                        //else
                        //{
                        //    var hisory = await userGiftPackageRepo.GetAsync(t => (t.UserID == userID || t.Mobile == mallcard.Mobile) && t.MallID == mallID && t.GiftPackageType == Mall.Enum.GiftPackageType.PerfectData);
                        //    if (hisory == null)
                        //    {
                        //        UserGiftPackage usergiftpackage = new UserGiftPackage()
                        //        {
                        //            MallID = mallID,
                        //            UserID = userID,
                        //            GiftPackageID = giftpackage.ID,
                        //            GiftPackageName = "完善个人资料大礼包",
                        //            GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                        //            GiftPackageRefID = giftpackage.PID,
                        //            Mobile = mallcard.Mobile
                        //        };

                        //        await userGiftPackageRepo.InsertAsync(usergiftpackage);
                        //        GroupUserGiftPackage newgugp = new GroupUserGiftPackage()
                        //        {
                        //            ProjectType = projectConfig.ID,
                        //            UserID = userID,
                        //            GiftPackageID = giftpackage.ID,
                        //            GiftPackageName = "完善个人资料大礼包",
                        //            GiftPackageType = Mall.Enum.GiftPackageType.PerfectData,
                        //            GiftPackageRefID = giftpackage.PID,
                        //            Mobile = mallcard.Mobile
                        //        };
                        //        await groupUserGiftPackageRepo.InsertAsync(newgugp);
                        //    }
                        //}
                        #endregion
                        return true;
                    }
                }
            }
            return false;
        }
    }
}

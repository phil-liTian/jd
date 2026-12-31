using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business.PageBuildV2;
using Mc.Mall.MP.Business.PageBuildV2.ViewModel;
using Mc.Mall.MP.Business.Utils;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Group;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.Mall.MP.Business
{
    public class MallRegApplyBusiness
    {
        private MallRepo mallRepo = new MallRepo();
        private MallConfigRepo mallConfigRepo = new MallConfigRepo();
        private ProjectConfigRepo projectConfigRepo = new ProjectConfigRepo();
        private MallGroupRepo mallGroupRepo = new MallGroupRepo();
        private MallSubGroupRepo mallSubGroupRepo = new MallSubGroupRepo();
        private MallApplyRepo mallApplyRepo = new MallApplyRepo();
        private PageNewEditionMallRepo newEditionPageRepo = new PageNewEditionMallRepo();
        private MaintenanceBusiness maintenanceBiz = new MaintenanceBusiness();
        private ReturnBonusRuleRepo returnBonusRuleRepo = new ReturnBonusRuleRepo();
        private MallQAFastReplyRepo mallQAFastReplyRepo = new MallQAFastReplyRepo();
        private QuickReplyRepo quickReplyRepo = new QuickReplyRepo();
        private MemberTagRepo memberTagRepo = new MemberTagRepo();
        private PromotionCategoryRepo promotionCategoryRepo = new PromotionCategoryRepo();
        private UserBusinessPoolRepo userBusinessPoolRepo = new UserBusinessPoolRepo();

        #region 自助积分  自助指南,初始化的数据
        public const string BonusGuideConst = @"<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<span style=""font-family:'Arial Negreta', 'Arial Normal', Arial;font-weight: 700;"">拍照积分指南</span>
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	请将收银小票保持平整，点击本商场微信公众号或商场手机APP的【拍照积分】按钮，将小票拍摄完整清晰并上传，即可完成拍照积分。
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	您在拍照的时候，至少要拍完整如下红框内的内容，否则将无法积分
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<img src=""//i1.mallcoo.cn//mc/64794fd5-e44f-4a51-8520-56ffb591c091_500x1_3_0_0.png"" alt="""" />
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	不能正常积分？
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	1.使用拍照积分功能时，请将收银小票保持平整，拍摄时保证小票拍摄完整，消费金额等消费信息清晰可见。
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	2.点击本页的【拍照积分】按钮，页面无反应？
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	<br />
	
</p>
<p style=""margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;"">
	Tips：用微信客户端首页的扫一扫扫描二维码进入自助积分，或者将微信更新至6.2版本以上。
</p>            ";
        #endregion

        /// <summary>
        /// 新建商场初始化
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pageJsonSettingsV2"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> MallInit(bool isTest, long mid, long mallapplyID, PageJsonSettings pageJsonSettingsV2, long updatorID, string updator)
        {
            var mallapply = await mallApplyRepo.GetAsync(t => t.ID == mallapplyID, readPreference: ReadPreference.PrimaryPreferred);
            var mall = await mallRepo.GetAsync(x => x.ID == mid, readPreference: ReadPreference.PrimaryPreferred);

            //MallGroup mallGroup = new MallGroup();
            //初始化数据
            #region 增加ProjectConfig实体
            //long projId = await projectConfigRepo.CreateIncIDAsync();

            if (isTest)
            {
                if (mall != null)
                {
                    Mc.Mall.Entity.ProjectConfig proj = new Mc.Mall.Entity.ProjectConfig()
                    {
                        //ID = projId,
                        Name = mall.Name,
                        //Logo = mall.Logo,
                        IDList = new List<long>() { mall.ID },
                        //Category = Mc.Mall.Enum.AppCategory.MallApp
                        CreatorID = mall.CreatorID,
                        Creator = mall.Creator,
                        UpdatorID = mall.CreatorID,
                        Updator = mall.Creator
                    };
                    await projectConfigRepo.InsertAsync(proj);
                    await mallGroupRepo.GetMallGroup(proj);

                    //cache
                    try
                    {
                        await Mc.Common.Cache.CommonCache.Instance.SetAsync(mall.ID, Common.Cache.CommonCache.CommonCacheEnum.ProjectID, proj.ID.ToString());
                    }
                    catch { }
                }
            }
            else
            {

                //mall = await mallRepo.GetAsync(x => x.ID == mid);//重新取一遍拉最新数据
                mall.MainID = mallapply.MainID;
                mall.PrivateCRMMallID = mallapply.PrivateCRMMallID.HasValue ? mallapply.PrivateCRMMallID.Value : 0;
                if (mallapply.ProjectType == 1)//单项目
                {
                    if (mallapply.GroupCRMType == CRMType.PrivateGroupCRM2)
                    {
                        mall.PrivateCRMMallID = mallapply.PrivateCRMMallID.HasValue ? mallapply.PrivateCRMMallID.Value : 0;

                    }
                    else if (mallapply.GroupCRMType == CRMType.PrivateGroupCRM3)
                    {
                        mall.PrivateCRMMallID = mallapply.PrivateCRMMallID.HasValue ? mallapply.PrivateCRMMallID.Value : 0;
                        mallapply.GroupBonusType = GroupBonusType.SingleGroupBonus;
                    }
                    else if (mallapply.GroupCRMType == CRMType.ThirdCRM)
                    {
                        mall.PrivateCRMMallID = mallapply.PrivateCRMMallID.HasValue ? mallapply.PrivateCRMMallID.Value : 0;
                    }


                    if (mall != null)
                    {
                        Mc.Mall.Entity.ProjectConfig proj = new Mc.Mall.Entity.ProjectConfig()
                        {
                            Name = mall.Name,
                            IDList = new List<long>() { mall.ID },
                            CreatorID = mall.CreatorID,
                            Creator = mall.Creator,
                            UpdatorID = mall.CreatorID,
                            Updator = mall.Creator
                        };
                        await projectConfigRepo.InsertAsync(proj);
                        var groupCRMType = mallapply.GroupCRMType.HasValue ? mallapply.GroupCRMType.Value : CRMType.UnKnown;
                        var mallGroup = await mallGroupRepo.InitMallGroup(proj, mall.Name, mallapply.ProjectType, mallapply.GroupBonusType, mallapply.PrivateCRMGroupID, groupCRMType, mallapply.Desc);
                        mall.GroupID = mallGroup.ID;
                        //新增会员积分池
                        UserBusinessPool userBusinessPool = new UserBusinessPool()
                        {
                            GroupID = mallGroup.ID,
                            BusinessType = BusinessType.MemberBonusPool,
                            Name = mall.Name,
                            Status = Status.Normal,
                            IDList = new List<long>() { mall.ID }

                        };
                        await userBusinessPoolRepo.InsertAsync(userBusinessPool);
                        //子集团绑定会员积分池
                        await mallSubGroupRepo.FindOneAndUpdateAsync(t => t.GroupID == mallGroup.ID, x => x.Set(t => t.BusinessPoolID, userBusinessPool.ID));

                    }

                }
                else if (mallapply.ProjectType == 2)//集团项目
                {
                    if (mallapply.GroupID.HasValue && mallapply.GroupID == -1) //创建集团
                    {
                        if (mall != null)
                        {
                            Mc.Mall.Entity.ProjectConfig proj = new Mc.Mall.Entity.ProjectConfig()
                            {
                                Name = mallapply.AddGroupName,
                                IDList = new List<long>() { mall.ID },
                                CreatorID = mall.CreatorID,
                                Creator = mall.Creator,
                                UpdatorID = mall.CreatorID,
                                Updator = mall.Creator
                            };
                            await projectConfigRepo.InsertAsync(proj);
                            var groupCRMType = mallapply.GroupCRMType.HasValue ? mallapply.GroupCRMType.Value : CRMType.UnKnown;
                            var mallGroup = await mallGroupRepo.InitMallGroup(proj, mallapply.AddGroupName, mallapply.ProjectType, mallapply.GroupBonusType, mallapply.PrivateCRMGroupID, groupCRMType, mallapply.Desc);

                            if (mallapply.GroupCRMType == CRMType.PrivateGroupCRM3)
                            {
                                if (mallapply.GroupBonusType == GroupBonusType.AllGroupBonus || mallapply.GroupBonusType == GroupBonusType.SingleGroupBonus)
                                {
                                    //新增会员积分池
                                    UserBusinessPool userBusinessPool1 = new UserBusinessPool()
                                    {
                                        GroupID = mallGroup.ID,
                                        BusinessType = BusinessType.MemberBonusPool,
                                        Name = mallapply.UserBusinessMemberBonusPoolName,
                                        Status = Status.Normal,
                                        IDList = new List<long>() { mall.ID }

                                    };
                                    await userBusinessPoolRepo.InsertAsync(userBusinessPool1);
                                    //子集团绑定会员积分池
                                    await mallSubGroupRepo.FindOneAndUpdateAsync(t => t.GroupID == mallGroup.ID, x => x.Set(t => t.BusinessPoolID, userBusinessPool1.ID));

                                }
                                else if (mallapply.GroupBonusType == GroupBonusType.PartGroupBonus)
                                {
                                    if (mallapply.BusinessPoolType.HasValue && mallapply.BusinessPoolType == 1)
                                    {
                                        //新增会员积分池
                                        UserBusinessPool userBusinessPool1 = new UserBusinessPool()
                                        {
                                            GroupID = mallGroup.ID,
                                            BusinessType = BusinessType.MemberBonusPool,
                                            Name = mallapply.UserBusinessMemberBonusPoolName,
                                            Status = Status.Normal,
                                            IDList = new List<long>() { mall.ID }

                                        };
                                        await userBusinessPoolRepo.InsertAsync(userBusinessPool1);
                                        //子集团绑定会员积分池
                                        await mallSubGroupRepo.FindOneAndUpdateAsync(t => t.GroupID == mallGroup.ID, x => x.Set(t => t.BusinessPoolID, userBusinessPool1.ID));
                                    }
                                    else if (mallapply.BusinessPoolType.HasValue && mallapply.BusinessPoolType == 2)
                                    {
                                        //新增会员池
                                        UserBusinessPool userBusinessPool1 = new UserBusinessPool()
                                        {
                                            GroupID = mallGroup.ID,
                                            BusinessType = BusinessType.MemberPool,
                                            Name = mallapply.UserBusinessMemberPoolName,
                                            Status = Status.Normal,
                                            IDList = new List<long>() { mall.ID }

                                        };
                                        await userBusinessPoolRepo.InsertAsync(userBusinessPool1);
                                        //子集团绑定会员积分池
                                        await mallSubGroupRepo.FindOneAndUpdateAsync(t => t.GroupID == mallGroup.ID, x => x.Set(t => t.BusinessPoolID, userBusinessPool1.ID));

                                        //新增积分池
                                        UserBusinessPool userBusinessPool2 = new UserBusinessPool()
                                        {
                                            GroupID = mallGroup.ID,
                                            BusinessType = BusinessType.BonusPool,
                                            Name = mallapply.UserBusinessBonusPoolName,
                                            Status = Status.Normal,
                                            IDList = new List<long>() { mall.ID }

                                        };
                                        await userBusinessPoolRepo.InsertAsync(userBusinessPool2);

                                    }
                                }

                            }
                            else
                            {
                                //新增会员积分池
                                UserBusinessPool userBusinessPool = new UserBusinessPool()
                                {
                                    GroupID = mallGroup.ID,
                                    BusinessType = BusinessType.MemberBonusPool,
                                    Name = mallapply.UserBusinessMemberBonusPoolName,
                                    Status = Status.Normal,
                                    IDList = new List<long>() { mall.ID }

                                };
                                await userBusinessPoolRepo.InsertAsync(userBusinessPool);
                                //子集团绑定会员积分池
                                await mallSubGroupRepo.FindOneAndUpdateAsync(t => t.GroupID == mallGroup.ID, x => x.Set(t => t.BusinessPoolID, userBusinessPool.ID));
                            }

                        }

                    }
                    else if (mallapply.GroupID.HasValue && mallapply.GroupID != -1)//选择集团
                    {
                        //商场绑定选择的集团ID
                        var selectMallGroup = await mallGroupRepo.GetAsync(t => t.ID == mallapply.GroupID);
                        if (selectMallGroup != null && selectMallGroup.ID > 0)
                        {
                            await mallRepo.UpdateOneAsync(t => t.ID == mall.ID, x => x.Set(t => t.GroupID, mallapply.GroupID).Set(t => t.GroupName, selectMallGroup.Name));
                        }
                        var mallSubGroup = await mallSubGroupRepo.GetAsync(t => t.GroupID == mallapply.GroupID);
                        //商场绑定选择的集团的子集团
                        //if (mallSubGroup!=null && mallSubGroup.ID > 0 ) 
                        //{
                        //    await mallRepo.UpdateOneAsync(t => t.ID == mall.ID, x => x.Set(t => t.SubGroupID, mallSubGroup.ID).Set(t => t.SubGroupName, mallSubGroup.Name));
                        //}

                        if (selectMallGroup != null && selectMallGroup.ID > 0)
                        {
                            //选择的集团关联该商场
                            var projectConfig = await projectConfigRepo.GetAsync(t => t.ID == selectMallGroup.ProjectConfigID);
                            if (projectConfig != null && projectConfig.ID > 0)
                            {
                                var idList = projectConfig.IDList;
                                idList.Add(mall.ID);
                                await projectConfigRepo.UpdateOneAsync(t => t.ID == projectConfig.ID, x => x.Set(t => t.IDList, idList));
                            }

                            if (selectMallGroup.CRMType == CRMType.CloudGroupCRM)
                            {
                                if (mallapply.UserBusinessMemberBonusPoolID.HasValue)
                                {
                                    await InitUserBusinessPool(mallapply.UserBusinessMemberBonusPoolID.Value, mall.ID);
                                }

                            }
                            else if (selectMallGroup.CRMType == CRMType.PrivateGroupCRM2)
                            {
                                if (mallapply.UserBusinessMemberBonusPoolID.HasValue)//选择会员积分池
                                {
                                    await InitUserBusinessPool(mallapply.UserBusinessMemberBonusPoolID.Value, mall.ID);
                                }
                                if (mallapply.PrivateCRMGroupID.HasValue) //填写CRM项目ID
                                {
                                    await mallGroupRepo.UpdateOneAsync(t => t.ID == selectMallGroup.ID, x => x.Set(t => t.PrivateCRMGroupID, mallapply.PrivateCRMGroupID));
                                }

                            }
                            else if (selectMallGroup.CRMType == CRMType.PrivateGroupCRM3)
                            {
                                if (selectMallGroup.GroupBonusType == GroupBonusType.AllGroupBonus)
                                {
                                    if (mallapply.UserBusinessMemberBonusPoolID.HasValue)//选择会员积分池
                                    {
                                        await InitUserBusinessPool(mallapply.UserBusinessMemberBonusPoolID.Value, mall.ID);
                                    }
                                    if (mallapply.PrivateCRMGroupID.HasValue) //填写CRM项目ID
                                    {
                                        await mallGroupRepo.UpdateOneAsync(t => t.ID == selectMallGroup.ID, x => x.Set(t => t.PrivateCRMGroupID, mallapply.PrivateCRMGroupID));
                                    }

                                }
                                else if (selectMallGroup.GroupBonusType == GroupBonusType.PartGroupBonus)
                                {
                                    if (mallapply.MemberBonusOrMemberPoolID.HasValue)
                                    {
                                        var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.ID == mallapply.MemberBonusOrMemberPoolID);
                                        if (userBusinessPool != null && userBusinessPool.ID > 0)
                                        {
                                            if (userBusinessPool.BusinessType == BusinessType.MemberBonusPool)
                                            {
                                                await InitUserBusinessPool(mallapply.MemberBonusOrMemberPoolID.Value, mall.ID);//会员积分池
                                                if (mallapply.PrivateCRMGroupID.HasValue) //填写CRM项目ID
                                                {
                                                    await mallGroupRepo.UpdateOneAsync(t => t.ID == selectMallGroup.ID, x => x.Set(t => t.PrivateCRMGroupID, mallapply.PrivateCRMGroupID));
                                                }

                                            }
                                            else if (userBusinessPool.BusinessType == BusinessType.MemberPool)
                                            {
                                                await InitUserBusinessPool(mallapply.MemberBonusOrMemberPoolID.Value, mall.ID);//会员池
                                                if (mallapply.PrivateCRMGroupID.HasValue) //填写CRM项目ID
                                                {
                                                    await mallGroupRepo.UpdateOneAsync(t => t.ID == selectMallGroup.ID, x => x.Set(t => t.PrivateCRMGroupID, mallapply.PrivateCRMGroupID));
                                                }
                                                if (mallapply.UserBusinessBonusPoolID.HasValue)
                                                {
                                                    await InitUserBusinessPool(mallapply.UserBusinessBonusPoolID.Value, mall.ID, false);//积分池
                                                }

                                            }
                                        }
                                    }
                                }
                                else if (selectMallGroup.GroupBonusType == GroupBonusType.SingleGroupBonus)
                                {
                                    //新增会员积分池
                                    UserBusinessPool userBusinessPool = new UserBusinessPool()
                                    {
                                        GroupID = selectMallGroup.ID,
                                        BusinessType = BusinessType.MemberBonusPool,
                                        Name = mall.Name,
                                        Status = Status.Normal,
                                        IDList = new List<long>() { mall.ID }

                                    };
                                    await userBusinessPoolRepo.InsertAsync(userBusinessPool);
                                    //子集团绑定会员积分池
                                    await mallSubGroupRepo.FindOneAndUpdateAsync(t => t.GroupID == selectMallGroup.ID, x => x.Set(t => t.BusinessPoolID, userBusinessPool.ID));


                                    if (mallapply.PrivateCRMGroupID.HasValue) //填写CRM项目ID
                                    {
                                        await mallGroupRepo.UpdateOneAsync(t => t.ID == selectMallGroup.ID, x => x.Set(t => t.PrivateCRMGroupID, mallapply.PrivateCRMGroupID));
                                    }
                                }


                            }
                            else if (selectMallGroup.CRMType == CRMType.ThirdCRM)
                            {
                                if (mallapply.UserBusinessMemberBonusPoolID.HasValue)//选择会员积分池
                                {
                                    await InitUserBusinessPool(mallapply.UserBusinessMemberBonusPoolID.Value, mall.ID);
                                }
                                if (mallapply.PrivateCRMGroupID.HasValue) //填写CRM项目ID
                                {
                                    await mallGroupRepo.UpdateOneAsync(t => t.ID == selectMallGroup.ID, x => x.Set(t => t.PrivateCRMGroupID, mallapply.PrivateCRMGroupID));
                                }
                            }
                        }

                    }

                }

                //存入主系统ID、私有化CRM商场id
                await mallRepo.UpdateOneAsync(t => t.ID == mall.ID, x => x.Set(t => t.MainID, mall.MainID).Set(t => t.PrivateCRMMallID, mall.PrivateCRMMallID));
                //await mallRepo.UpdateOneAsync(t => t.ID == mall.ID, mall);

            }
            #endregion



            #region 初始化活动、优惠的根分类
            if (mall != null)
            {
                try
                {
                    await InitPromotionCategoryRoot(mall, PromotionUsedForType.Promotion, updatorID, updator);
                    await InitPromotionCategoryRoot(mall, PromotionUsedForType.Activity, updatorID, updator);
                }
                catch { }
            }
            #endregion

            try
            {

                #region 初始化MemberCardConfigInit数据
                Mc.ClientUser.Service.ContractModel.MemberCardConfigInitRequest request_mc = new Mc.ClientUser.Service.ContractModel.MemberCardConfigInitRequest();
                request_mc.MallID = mid;
                Mc.ClientUser.Service.ContractModel.MemberCardConfigInitResponse reponse_mc = Mc.ClientUser.Service.Client.APIClient.GetInstance.InitMemberCardConfig(request_mc);
                #endregion
                #region 初始化页面配置数据
                //首页配置
                string logoSrc = Web.Util.ImageUtility.GetPhotoByUrl(mall.Logo, 1, 60, Web.Util.PhotoResizeTypeEnum.HeightBase, imageQuality: 80);
                await PageTemplateDataHelper.InitMallPage(PlatForm.WeiXin, Enum.PageBuild.PageType.IndexPage, WebConfig.EnvironmentType, mid, mall.Name, logoSrc, updatorID, updator, pageJsonSettingsV2);
                //个人中心配置
                await PageTemplateDataHelper.InitMallPage(PlatForm.WeiXin, Enum.PageBuild.PageType.UCPage, WebConfig.EnvironmentType, mid, mall.Name, logoSrc, updatorID, updator, pageJsonSettingsV2);
                // 增加新版本数据
                await newEditionPageRepo.ModifyUpGrade(mallID: mid);

                #endregion
                #region 初始化退货退积分配置(ReturnBonusRule)数据
                if (mall != null)
                {
                    await InitReturnBonusRule(mall, updatorID, updator);
                }

                #endregion
                #region 初始化意见反馈快捷回复（MallQAFastReply）数据
                if (mall != null)
                {
                    await InitMallQAFastReply(mall, updatorID, updator);
                }
                #endregion
                #region 拍照积分快捷回复
                if (mall != null)
                {
                    await InitPosTicketBonusFastReply(mall.ID);
                }
                #endregion
                #region 会员标签
                if (mall != null)
                {
                    await InitMemberTag(mall.ID);
                }
                #endregion
                #region 初始化MallCardSetting数据
                Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest request = new Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest();
                request.MallID = mid;
                if (!isTest)
                {
                    if (mallapply != null && mallapply.ProjectType == 2 && mallapply.GroupID.HasValue && mallapply.GroupID != -1)
                    {
                        //商场绑定选择的集团ID
                        var selectMallGroup = await mallGroupRepo.GetAsync(t => t.ID == mallapply.GroupID);
                        request.CRMType = selectMallGroup != null ? (int)selectMallGroup.CRMType : 0;
                    }
                    else
                    {
                        request.CRMType = mallapply != null && mallapply.GroupCRMType.HasValue ? (int)mallapply.GroupCRMType : 0;
                    }

                }
                Mc.ClientUser.Service.ContractModel.MallCardSettingResponse reponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.InitMallCardSetting(request);
                if (reponse_mc.Code == 1 && reponse.Code == 1)
                {
                    //await mallRepo.UpdateOneAsync(x => x.ID == mid, t => t.Set(x => x.Status, Enum.Status.Normal).Set(x => x.CustomerManager, param.CustomerManager));
                    if (!isTest)
                    {//测试不进维保；
                        #region 增加维保数据
                        try
                        {
                            #region 增加维保记录
                            var findMaintenanceEn = await maintenanceBiz.GetByMallID(mallId: mid);
                            if (findMaintenanceEn == null)
                            {
                                var maintenanceEn = new Maintenance();
                                maintenanceEn.Address = mall.Address;
                                maintenanceEn.City = mall.City;
                                maintenanceEn.Creater = updator;
                                maintenanceEn.CreaterID = updatorID;
                                maintenanceEn.CreateTime = DateTime.Now;
                                maintenanceEn.ExecuteTime = 0;
                                maintenanceEn.IsEmergencyDelay = false;
                                maintenanceEn.IsForcedDisuse = false;
                                maintenanceEn.MallID = mid;
                                maintenanceEn.MallName = mall.Name;
                                maintenanceEn.AreaID = mall.SignAreaID.HasValue ? mall.SignAreaID.Value : 0;
                                //maintenanceEn.OnlineTime = DateTime.Now;
                                maintenanceEn.Status = MaintenanceStatus.None;
                                maintenanceEn.MallStatus = Status.Normal;
                                maintenanceEn.MallType = mall.MallType;
                                await maintenanceBiz.MaintenanceAdd(maintenanceEn);
                            }
                            #endregion
                        }
                        catch
                        {

                        }
                        #endregion
                    }

                    return new Tuple<bool, string>(true, "");

                }
                else
                {
                    return new Tuple<bool, string>(false, "初始化失败" + reponse_mc.Message + ";" + reponse.Message);
                }
                #endregion

            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, "初始化异常:" + ex.Message + ";");
            }

        }

        /// <summary>
        /// 新建商场初始化（pms调用）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pageJsonSettingsV2"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> MallInit2(long mid, PageJsonSettings pageJsonSettingsV2, bool isTest, int crmType, long updatorID, string updator)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == mid, readPreference: ReadPreference.PrimaryPreferred);
            if (mall == null)
            {
                return new Tuple<bool, string>(false, "初始化异常:商场不存在");
            }
            #region 初始化会员积分池/子集团
            //  单项目集团：需要创建出默认的一个会员积分池,
            //  集团项目：
            //      如果会员积分模式是全集团会员积分通，找到集团下的任意一个会员积分池，与这个商场建立关系
            //      如果会员积分模式是单项目会员积分同，需要创建独立的会员积分池
            //  当集团的CRM类型为CRM2.0时，还需要要创建子集团
            if (mall.GroupID != null && mall.GroupID > 0)
            {
                var group = await mallGroupRepo.GetAsync(mall.GroupID.Value);
                if (group != null)
                {
                    //新建会员积分池子集团
                    if (group.ProjectType == 1 || (group.ProjectType == 2 && group.GroupBonusType == GroupBonusType.SingleGroupBonus))
                    {
                        var pool = new UserBusinessPool
                        {
                            IDList = new List<long> { mall.ID },
                            Name = mall.Name,
                            GroupID = group.ID,
                            BusinessType = BusinessType.MemberBonusPool,
                            Creator = updator,
                            CreatorID = updatorID,
                            CreateTime = DateTime.Now,
                            Status = Status.Normal,
                            Updator = updator,
                            UpdateTime = DateTime.Now,
                            UpdatorID = updatorID
                        };
                        await userBusinessPoolRepo.InsertAsync(pool);
                        mall.BonusPoolID = pool.ID;
                        mall.MemberPoolID = pool.ID;

                        if (group.CRMType == CRMType.CloudGroupCRM || group.CRMType == CRMType.PrivateGroupCRM2)
                        {
                            var subGrpoup = new MallSubGroup
                            {
                                GroupID = group.ID,
                                GroupName = group.Name,
                                Address = mall.Address,
                                Logo = mall.Logo,
                                Name = mall.Name,
                                Telphone = mall.Telphone,
                                ENName = mall.ENName,
                                Desc = mall.Desc,
                                City = mall.City,
                                District = mall.District,
                                Creator = updator,
                                CreatorID = updatorID,
                                Updator = updator,
                                UpdatorID = updatorID,
                                BusinessPoolID = pool.ID,
                                ProjectConfigID = group.ProjectConfigID
                            };
                            await mallSubGroupRepo.InsertAsync(subGrpoup);
                            mall.SubGroupID = subGrpoup.ID;
                            mall.SubGroupName = subGrpoup.Name;
                        }
                    }

                    //商场建立会员积分池子集团关系
                    if (group.ProjectType == 2 && group.GroupBonusType == GroupBonusType.AllGroupBonus)
                    {
                        var pool = await userBusinessPoolRepo.GetAsync(x => x.GroupID == mall.GroupID && x.Status == Status.Normal);
                        if (pool != null)
                        {
                            mall.BonusPoolID = pool.ID;
                            mall.MemberPoolID = pool.ID;

                            if (pool.IDList == null)
                            {
                                pool.IDList = new List<long>();
                            }
                            pool.IDList.Add(mall.ID);
                            pool.IDList.Distinct();
                            await userBusinessPoolRepo.UpdateOneAsync(x => x.ID == pool.ID, UserBusinessPoolRepo.Update.Set(x => x.IDList, pool.IDList));

                            var subGroup = await mallSubGroupRepo.GetAsync(x => x.GroupID == mall.GroupID && x.BusinessPoolID == pool.ID && x.Status == Status.Normal);
                            if (subGroup != null)
                            {
                                mall.SubGroupID = subGroup.ID;
                                mall.SubGroupName = subGroup.Name;
                            }
                        }
                    }
                    await mallRepo.UpdateOneAsync(x => x.ID == mall.ID, mall);
                }

            }

            #endregion

            #region 初始化卡券配置
            await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.OperatingCouponConfigAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.OperatingCouponConfigParam
            {
                IsVerifyPhone = false,
                IsWXAPN = false,
                IsWXCoupon = false,
                MallID = mid,
                TypeList = new List<int>()
            });
            #endregion

            #region 初始化MallConfig
            MallConfig mc = new MallConfig();
            mc.MallID = mid;
            mc.ProductModuleList = new List<ProductModule>();
            mc.HasPasswordForVerify = false;
            mc.PasswordForVerify = string.Empty;
            mc.IsSupWebNavi = false;
            mc.IsHaveMapRoute = false;
            mc.BonusGuide = BonusGuideConst;
            mc.IsUserInfo = false;
            mc.IsScanBonus = true;
            mc.IsPhotoBonus = true;
            mc.GuideCopy = "";
            await mallConfigRepo.InsertAsync(mc);
            #endregion

            #region 初始化活动、优惠的根分类
            await InitPromotionCategoryRoot(mall, PromotionUsedForType.Promotion, updatorID, updator);
            await InitPromotionCategoryRoot(mall, PromotionUsedForType.Activity, updatorID, updator);
            #endregion

            #region 初始化页面配置数据
            //首页配置
            string logoSrc = Web.Util.ImageUtility.GetPhotoByUrl(mall.Logo, 1, 60, Web.Util.PhotoResizeTypeEnum.HeightBase, imageQuality: 80);
            await PageTemplateDataHelper.InitMallPage(PlatForm.WeiXin, Enum.PageBuild.PageType.IndexPage, WebConfig.EnvironmentType, mid, mall.Name, logoSrc, updatorID, updator, pageJsonSettingsV2);
            //个人中心配置
            await PageTemplateDataHelper.InitMallPage(PlatForm.WeiXin, Enum.PageBuild.PageType.UCPage, WebConfig.EnvironmentType, mid, mall.Name, logoSrc, updatorID, updator, pageJsonSettingsV2);
            // 增加新版本数据
            await newEditionPageRepo.ModifyUpGrade(mid);
            #endregion

            #region 初始化退货退积分配置(ReturnBonusRule)数据
            await InitReturnBonusRule(mall, updatorID, updator);
            #endregion

            #region 初始化意见反馈快捷回复（MallQAFastReply）数据
            await InitMallQAFastReply(mall, updatorID, updator);
            #endregion

            #region 拍照积分快捷回复
            await InitPosTicketBonusFastReply(mall.ID);

            #endregion

            #region 会员标签
            await InitMemberTag(mall.ID);
            #endregion

            #region 初始化MemberCardConfigInit数据
            Mc.ClientUser.Service.ContractModel.MemberCardConfigInitRequest request_mc = new Mc.ClientUser.Service.ContractModel.MemberCardConfigInitRequest();
            request_mc.MallID = mid;
            Mc.ClientUser.Service.ContractModel.MemberCardConfigInitResponse reponse_mc = Mc.ClientUser.Service.Client.APIClient.GetInstance.InitMemberCardConfig(request_mc);
            #endregion

            #region 初始化MallCardSetting数据
            Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest request = new Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest();
            request.MallID = mid;
            request.CRMType = crmType;
            Mc.ClientUser.Service.ContractModel.MallCardSettingResponse reponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.InitMallCardSetting(request);
            if (reponse_mc.Code == 1 && reponse.Code == 1)
            {
                #region 增加维保记录
                if (!isTest)
                {
                    var findMaintenanceEn = await maintenanceBiz.GetByMallID(mid);
                    if (findMaintenanceEn == null)
                    {
                        var maintenanceEn = new Maintenance();
                        maintenanceEn.Address = mall.Address;
                        maintenanceEn.City = mall.City;
                        maintenanceEn.Creater = updator;
                        maintenanceEn.CreaterID = updatorID;
                        maintenanceEn.CreateTime = DateTime.Now;
                        maintenanceEn.ExecuteTime = 0;
                        maintenanceEn.IsEmergencyDelay = false;
                        maintenanceEn.IsForcedDisuse = false;
                        maintenanceEn.MallID = mid;
                        maintenanceEn.MallName = mall.Name;
                        maintenanceEn.AreaID = mall.SignAreaID.HasValue ? mall.SignAreaID.Value : 0;
                        maintenanceEn.Status = MaintenanceStatus.None;
                        maintenanceEn.MallStatus = Status.Normal;
                        maintenanceEn.MallType = mall.MallType;
                        await maintenanceBiz.MaintenanceAdd(maintenanceEn);
                    }

                }
                #endregion

                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, "初始化失败" + reponse_mc.Message + ";" + reponse.Message);
            }
            #endregion

        }

        #region 初始化活动、优惠的根分类
        /// <summary>
        /// 初始化活动、优惠根分类
        /// </summary>
        private async Task InitPromotionCategoryRoot(Mc.Mall.Entity.Mall mall, PromotionUsedForType usedForType, long updatorID, string updator)
        {
            var now = DateTime.Now;
            string name = usedForType == PromotionUsedForType.Promotion ? "优惠分类" : "活动分类";
            var model = new PromotionCategory()
            {
                MallID = mall.ID,
                MallName = mall.Name,
                ParentID = -1,
                Name = name,
                Photo = "sp_mall/6f/98/1d/ea-0d2a-45b7-b278-e01f993ec7ec.jpg",
                UsedForType = usedForType,
                CreateTime = now,
                CreatorID = updatorID,
                Creator = updator,
                UpdateTime = now,
                UpdatorID = updatorID,
                Updator = updator
            };
            await promotionCategoryRepo.InsertAsync(model);
        }
        #endregion

        #region 初始化退货退积分规则
        private async Task InitReturnBonusRule(Mc.Mall.Entity.Mall mall, long updatorID, string updator)
        {
            Mc.ClientUser.Entity.Bonus.ReturnBonusRule entity = new ClientUser.Entity.Bonus.ReturnBonusRule()
            {
                MallID = mall.ID,
                CreatorID = updatorID,
                Creator = updator,
                UpdatorID = updatorID,
                Updator = updator
            };

            await returnBonusRuleRepo.InsertAsync(entity);
        }
        #endregion

        #region 初始化意见反馈快捷回复
        private async Task InitMallQAFastReply(Mc.Mall.Entity.Mall mall, long updatorID, string updator)
        {
            List<MallQAFastReply> list = new List<MallQAFastReply>();

            list.Add(new MallQAFastReply()
            {
                MallID = mall.ID,
                Name = "稍后联系",
                Content = "您好，稍后我们将联系您，请您保持电话畅通！",
                CreatorID = updatorID,
                Creator = updator,
                UpdatorID = updatorID,
                Updator = updator,
                IsDel = false
            });
            list.Add(new MallQAFastReply()
            {
                MallID = mall.ID,
                Name = "投诉反馈",
                Content = "您好，您反馈的问题已收到，会尽快核实并处理，对于给您造成的困扰，我们深表歉意！",
                CreatorID = updatorID,
                Creator = updator,
                UpdatorID = updatorID,
                Updator = updator,
                IsDel = false
            });
            list.Add(new MallQAFastReply()
            {
                MallID = mall.ID,
                Name = "建议反馈",
                Content = "您好，您的建议已收到，会反馈给相关部门，非常感谢您！",
                CreatorID = updatorID,
                Creator = updator,
                UpdatorID = updatorID,
                Updator = updator,
                IsDel = false
            });
            list.Add(new MallQAFastReply()
            {
                MallID = mall.ID,
                Name = "联系客服",
                Content = "您好，您可以拨打我们的客服电话",
                CreatorID = updatorID,
                Creator = updator,
                UpdatorID = updatorID,
                Updator = updator,
                IsDel = false
            });

            await mallQAFastReplyRepo.InsertBatchAsync(list);
        }
        #endregion

        #region 初始化拍照积分快捷回复
        private async Task InitPosTicketBonusFastReply(long mid)
        {
            List<QuickReply> list = new List<QuickReply>();
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "信息不全",
                ReplyContent = "请上传完整小票！",
            });
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "重复积分",
                ReplyContent = "该小票已积过分了，感谢您的消费！",
            });
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "拍摄不清",
                ReplyContent = "请上传完整、清晰的小票！",
            });
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "不参与积分",
                ReplyContent = "该商户不参与积分，感谢您的消费！",
            });
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "已过有效期",
                ReplyContent = "有效期为30天，请在有效期内及时积分！",
            });
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "非商场单据",
                ReplyContent = "此小票非本商场单据，无法积分！",
            });
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "小票有误",
                ReplyContent = "请上传正确的小票信息，并保证小票信息完整清晰！",
            });
            list.Add(new QuickReply
            {
                MallID = mid,
                ReplyType = "不足送积分",
                ReplyContent = "您的消费金额还不足以送积分，感谢您的消费！",
            });
            await quickReplyRepo.InsertBatchAsync(list);
        }
        #endregion

        #region 初始化会员标签
        private async Task InitMemberTag(long mid)
        {
            List<MemberTag> list = new List<MemberTag>();
            list.Add(new MemberTag
            {
                MallID = mid,
                TagName = "剁手达人",
                Content = "月均消费1万块以上"
            });
            list.Add(new MemberTag
            {
                MallID = mid,
                TagName = "网红买手",
                Content = "网红KOL"
            });
            list.Add(new MemberTag
            {
                MallID = mid,
                TagName = "政府官员",
                Content = "政府官员人士"
            });
            list.Add(new MemberTag
            {
                MallID = mid,
                TagName = "业界大佬",
                Content = "业界重要人士"
            });
            list.Add(new MemberTag
            {
                MallID = mid,
                TagName = "员工家属",
                Content = "员工家属"
            });
            list.Add(new MemberTag
            {
                MallID = mid,
                TagName = "羊毛党",
                Content = "只在搞活动时才会消费"
            });
            list.Add(new MemberTag
            {
                MallID = mid,
                TagName = "活动达人",
                Content = "热衷于参加活动"
            });
            await memberTagRepo.InsertBatchAsync(list);
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="poolID"></param>
        /// <param name="mid"></param>
        /// <param name="isMember">是否是会员池或会员积分池；积分池为false</param>
        /// <returns></returns>
        private async Task InitUserBusinessPool(long poolID, long mid, bool isMember = true)
        {

            var BusinessPool = await userBusinessPoolRepo.GetAsync(t => t.ID == poolID);
            BusinessPool.IDList.Add(mid);

            await userBusinessPoolRepo.UpdateOneAsync(t => t.ID == BusinessPool.ID, BusinessPool);

            if (isMember) //积分池不处理
            {
                var mallSubGroup = await mallSubGroupRepo.GetAsync(t => t.BusinessPoolID == poolID, readPreference: ReadPreference.PrimaryPreferred);
                if (mallSubGroup != null && mallSubGroup.ID > 0)
                {
                    await mallRepo.UpdateOneAsync(t => t.ID == mid, x => x.Set(t => t.SubGroupID, mallSubGroup.ID).Set(t => t.SubGroupName, mallSubGroup.Name));
                }
            }


        }
    }
}

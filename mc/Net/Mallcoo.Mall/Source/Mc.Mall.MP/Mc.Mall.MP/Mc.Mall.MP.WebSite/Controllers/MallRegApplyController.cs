using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using MongoDB.Bson;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository.Group;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Mc.Mall.MP.WebSite.Models;
using MongoDB.Driver;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class MallRegApplyController : BaseController
    {
        private SPRegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPRegionRepo>();
            }
        }

        private MallApplyRepo mallApplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallApplyRepo>();
            }
        }

        private AuditHistoryRepo auditHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AuditHistoryRepo>();
            }
        }
        //CMSUserRepo cmsUserRepo = MongoDB.Repository.RepositoryContainer.Resolve<CMSUserRepo>();
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private ReturnBonusRuleRepo returnBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusRuleRepo>();
            }
        }

        private OperationLogRepo operationLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OperationLogRepo>();
            }
        }

        private PromotionCategoryRepo promotionCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionCategoryRepo>();
            }
        }

        private MallQAFastReplyRepo mallQAFastReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallQAFastReplyRepo>();
            }
        }

        public static QuickReplyRepo quickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<QuickReplyRepo>();
            }
        }

        public static MemberTagRepo memberTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberTagRepo>();
            }
        }

        /// <summary>
        /// 判断页面管理版本
        /// </summary>
        private PageNewEditionMallRepo newEditionPageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageNewEditionMallRepo>();
            }
        }

        public static MallGroupRepo mallGroupRepo => RepositoryContainer.Resolve<MallGroupRepo>();

        /// <summary>
        /// 维保记录
        /// </summary>
        private MaintenanceBusiness maintenanceBiz = new MaintenanceBusiness();
        private BasicDataRepo basicDataRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BasicDataRepo>();
            }
        }
        private MallRegApplyBusiness mallRegApplyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<MallRegApplyBusiness>();
            }
        }
        private UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }

        #region 商场申请列表
        [CheckPermission(PermissionList.MallRegApplyList)]
        public async Task<ActionResult> List()
        {
            ViewBag.CityList = await regionRepo.GetListAsync(x => x.Depth == 2, null, u => u.Depth, SortType.Ascending);
            return View();
        }

        [CheckPermission(PermissionList.MallRegApplyList)]
        public async Task<ActionResult> ListView(ApplyState? applystate, string mallname, DateTime? begintime, DateTime? endtime, string mallcity, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            ViewBag.list = await mallApplyRepo.GetList(applystate, mallname, begintime, endtime, mallcity, pageIndex, pageSize);
            int count = await mallApplyRepo.GetCount(applystate, mallname, begintime, endtime, mallcity);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View();
        }
        #endregion

        #region 新建商场
        [CheckPermission(PermissionList.MallRegApplyEdit)]
        public async Task<ActionResult> ApplyInfoEdit(long? id)
        {
            if (id.HasValue)
            {
                var mallApplyEn = await mallApplyRepo.GetAsync(x => x.ID == id.Value);
                #region 兼容之前没有省份的数据
                if (mallApplyEn.MallProvinceID < 1 && !string.IsNullOrEmpty(mallApplyEn.MallDistrict))
                {
                    #region 说明是老数据存储的名称 2020-04-15 更改为存储ID 
                    //第一步通过最后一级的名称 查询对应ID
                    var regionEn = await regionRepo.GetByName(name: mallApplyEn.MallDistrict);
                    if (regionEn != null)
                    {
                        mallApplyEn.MallDistrictID = regionEn.ID;
                        mallApplyEn.MallCityID = regionEn.ParentID;
                        var result = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListBySubsetID(new Service.ContractModel.RegionRequest() { ID = regionEn.ID });
                        if (result.Code == 1 && result.Data != null && result.Data.Count > 0)
                        {
                            // 找到市的数据
                            var findCityEn = result.Data.Find(x => x.ID == regionEn.ParentID);
                            if (findCityEn != null)
                            {
                                mallApplyEn.MallProvinceID = findCityEn.ParentID;
                            }
                        }
                    }
                    #endregion
                }
                if (mallApplyEn.CompanyProvinceID < 1 && !string.IsNullOrEmpty(mallApplyEn.CompanyDistrict))
                {
                    #region 老数据存储的是名称
                    //第一步通过最后一级的名称 查询对应ID
                    var regionEn = await regionRepo.GetByName(name: mallApplyEn.CompanyDistrict);
                    if (regionEn != null)
                    {
                        mallApplyEn.CompanyDistrictID = regionEn.ID;
                        mallApplyEn.CompanyCityID = regionEn.ParentID;
                        //通过子集ID查询所有的所属父级
                        var result = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListBySubsetID(new Service.ContractModel.RegionRequest() { ID = regionEn.ID });
                        if (result.Code == 1 && result.Data != null && result.Data.Count > 0)
                        {
                            // 找到市的数据
                            var findCityEn = result.Data.Find(x => x.ID == regionEn.ParentID);
                            if (findCityEn != null)
                            {
                                //市的父级就是省级
                                mallApplyEn.CompanyProvinceID = findCityEn.ParentID;
                            }
                        }

                    }
                    #endregion
                }
                #endregion

                ViewBag.MallApply = mallApplyEn;
                ViewBag.hisList = await auditHistoryRepo.GetListAsync(x => x.MallApplyID == id.Value);
            }
            ViewBag.CityList = await regionRepo.GetListAsync(x => x.Depth == 2 && x.Status == 1, null, u => u.Depth, SortType.Ascending);
            ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1 && x.Status == 1, null, u => u.Depth, SortType.Ascending);
            return View();
        }

        /// <summary>
        /// 创建商场工单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallRegApplyEdit)]
        public async Task<ActionResult> ApplyInfoEditV2(long? id)
        {
            if (id.HasValue)
            {
                var mallApplyEn = await mallApplyRepo.GetAsync(x => x.ID == id.Value);
                #region 兼容之前没有省份的数据
                if (mallApplyEn.MallProvinceID < 1 && !string.IsNullOrEmpty(mallApplyEn.MallDistrict))
                {
                    #region 说明是老数据存储的名称 2020-04-15 更改为存储ID 
                    //第一步通过最后一级的名称 查询对应ID
                    var regionEn = await regionRepo.GetByName(name: mallApplyEn.MallDistrict);
                    if (regionEn != null)
                    {
                        mallApplyEn.MallDistrictID = regionEn.ID;
                        mallApplyEn.MallCityID = regionEn.ParentID;
                        var result = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListBySubsetID(new Service.ContractModel.RegionRequest() { ID = regionEn.ID });
                        if (result.Code == 1 && result.Data != null && result.Data.Count > 0)
                        {
                            // 找到市的数据
                            var findCityEn = result.Data.Find(x => x.ID == regionEn.ParentID);
                            if (findCityEn != null)
                            {
                                mallApplyEn.MallProvinceID = findCityEn.ParentID;
                            }
                        }
                    }
                    #endregion
                }
                if (mallApplyEn.CompanyProvinceID < 1 && !string.IsNullOrEmpty(mallApplyEn.CompanyDistrict))
                {
                    #region 老数据存储的是名称
                    //第一步通过最后一级的名称 查询对应ID
                    var regionEn = await regionRepo.GetByName(name: mallApplyEn.CompanyDistrict);
                    if (regionEn != null)
                    {
                        mallApplyEn.CompanyDistrictID = regionEn.ID;
                        mallApplyEn.CompanyCityID = regionEn.ParentID;
                        //通过子集ID查询所有的所属父级
                        var result = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListBySubsetID(new Service.ContractModel.RegionRequest() { ID = regionEn.ID });
                        if (result.Code == 1 && result.Data != null && result.Data.Count > 0)
                        {
                            // 找到市的数据
                            var findCityEn = result.Data.Find(x => x.ID == regionEn.ParentID);
                            if (findCityEn != null)
                            {
                                //市的父级就是省级
                                mallApplyEn.CompanyProvinceID = findCityEn.ParentID;
                            }
                        }

                    }
                    #endregion
                }
                #endregion

                ViewBag.MallApply = mallApplyEn;
                ViewBag.hisList = await auditHistoryRepo.GetListAsync(x => x.MallApplyID == id.Value);
            }
            ViewBag.AreaList = await basicDataRepo.GetBasicDataList("1");
            ViewBag.CityAreaList = await basicDataRepo.GetBasicDataList("12");
            ViewBag.ProjectTypeList = await basicDataRepo.GetBasicDataList("13");
            ViewBag.ProjectLevelList = await basicDataRepo.GetBasicDataList("14");
            ViewBag.ProductList = await basicDataRepo.GetBasicDataList("16");

            ViewBag.CityList = await regionRepo.GetListAsync(x => x.Depth == 2 && x.Status == 1, null, u => u.Depth, SortType.Ascending);
            ViewBag.ProvinceList = await regionRepo.GetListAsync(x => x.Depth == 1 && x.Status == 1, null, u => u.Depth, SortType.Ascending);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.MallRegApplyEdit)]
        public async Task<JsonResult> SaveApplyInfo(string data)
        {
            try
            {
                DateTime now = DateTime.Now;
                MallApply apply = JsonConvert.DeserializeObject<MallApply>(data, settings);

                if (apply == null)
                {
                    return JsonResult(new { success = false, err = "保存申请信息失败，提交信息有误！" });
                }
                else if (apply.ID == 0)//cms后台新建即申请
                {
                    //1.创建商场
                    Entity.Mall mall = new Entity.Mall();
                    mall.MallType = apply.MallType;
                    mall.Name = apply.MallName;
                    mall.ENName = apply.MallEnName;
                    mall.City = apply.MallCity;
                    mall.CityID = apply.MallCityID;
                    mall.ProvinceID = apply.MallProvinceID;
                    mall.Province = apply.MallProvince;
                    mall.Address = apply.MallAddress;
                    mall.Location = apply.Location;
                    mall.MapZoom = apply.MapZoom;
                    mall.District = apply.MallDistrict;
                    mall.DistrictID = apply.MallDistrictID;
                    mall.Telphone = apply.MallTelphone;
                    mall.Logo = apply.Logo;

                    mall.SignAreaID = apply.SignAreaID;
                    mall.SignAreaName = apply.SignAreaName;
                    mall.SignCityAreaID = apply.SignCityAreaID;
                    mall.SignCityAreaName = apply.SignCityAreaName;
                    mall.ProjectTypeID = apply.ProjectTypeID;
                    mall.ProjectTypeName = apply.ProjectTypeName;
                    mall.ProjectLevelID = apply.ProjectLevelID;
                    mall.ProjectLevelName = apply.ProjectLevelName;
                    mall.Products = apply.Products;
                    mall.ProductDesc = apply.ProductDesc;
                    mall.BusinessManager = apply.BusinessManager;
                    mall.Manager = apply.Manager;
                    mall.ManagerPosition = apply.ManagerPosition;
                    mall.ManagerMobile = apply.ManagerMobile;
                    mall.ManagerEmail = apply.ManagerEmail;
                    mall.Contacts = apply.Contacts;
                    mall.ContactsPosition = apply.ContactsPosition;
                    mall.ContactsMobile = apply.ContactsMobile;
                    mall.ContactsEmail = apply.ContactsEmail;

                    mall.CreatorID = Identity.CMSUser.ID;
                    mall.Creator = Identity.CMSUser.Name;
                    mall.Status = apply.MallType== 2 ? Enum.Status.Normal : Enum.Status.Deleted;//测试环境无需审核
                    await mallRepo.InsertAsync(mall);

                    if (apply.MallType == 1) //正式的需要走申请
                    {
                        //2.创建商场申请表
                        apply.MallID = mall.ID;
                        apply.ApplyState = ApplyState.UnReview;
                        apply.ApplyTime = now;
                        apply.Applyer = Identity.CMSUser.Name;
                        apply.ApplyerID = Identity.CMSUser.ID;
                        await mallApplyRepo.InsertAsync(apply);

                    }else if (apply.MallType == 2) 
                    {
                        
                        //初始化数据
                        var  res = await mallRegApplyBusiness.MallInit(true,mall.ID, apply.ID, WebConfig.PageJsonSettingsV2, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        if (res.Item1)
                        {
                            await mallRepo.UpdateOneAsync(x => x.ID == mall.ID, t => t.Set(x => x.Status, Enum.Status.Normal));
                        }
                        else {
                            return JsonResult(new { success = false, mid = mall.ID, err = res.Item2 });
                        }
                        
                    }

                    ServiceConfig.cityList = null;//城市清空
                    return JsonResult(new { success = true, mid = mall.ID, err = "" });
                }
                else//保存编辑信息
                {
                    var mallapply = await mallApplyRepo.GetAsync(x => x.ID == apply.ID);
                    if (mallapply != null)
                    {
                        var oldomcc = mallapply.ToBsonDocument();
                        mallapply.ApplyState = mallapply.ApplyState == ApplyState.Reject? ApplyState.UnReview: mallapply.ApplyState;
                        mallapply.MallType = apply.MallType;
                        mallapply.MallName = apply.MallName;
                        mallapply.MallEnName = apply.MallEnName;
                        mallapply.MallCity = apply.MallCity;
                        mallapply.MallAddress = apply.MallAddress;
                        mallapply.MallDistrict = apply.MallDistrict;

                        mallapply.MallProvinceID = apply.MallProvinceID;
                        mallapply.MallProvince = apply.MallProvince;
                        mallapply.MallCityID = apply.MallCityID;
                        mallapply.MallDistrictID = apply.MallDistrictID;

                        mallapply.Location = apply.Location;
                        mallapply.MapZoom = apply.MapZoom;
                        mallapply.Logo = apply.Logo;
                        mallapply.MallTelphone = apply.MallTelphone;
                        mallapply.MallCMSTelphone = apply.MallCMSTelphone;
                        mallapply.CompanyName = apply.CompanyName;
                        mallapply.CompanyCity = apply.CompanyCity;
                        mallapply.CompanyAddress = apply.CompanyAddress;
                        mallapply.CompanyDistrict = apply.CompanyDistrict;
                        mallapply.CompanyTelphone = apply.CompanyTelphone;

                        mallapply.CompanyProvinceID = apply.CompanyProvinceID;
                        mallapply.CompanyCityID = apply.CompanyCityID;
                        mallapply.CompanyDistrictID = apply.CompanyDistrictID;

                        mallapply.CompanyEmail = apply.CompanyEmail;
                        mallapply.CompanyContact = apply.CompanyContact;
                        mallapply.CompanyQQ = apply.CompanyQQ;
                        mallapply.Contract = apply.Contract;
                        mallapply.Remark = apply.Remark;

                        mallapply.SignAreaID = apply.SignAreaID;
                        mallapply.SignAreaName = apply.SignAreaName;
                        mallapply.SignCityAreaID = apply.SignCityAreaID;
                        mallapply.SignCityAreaName = apply.SignCityAreaName;
                        mallapply.ProjectTypeID = apply.ProjectTypeID;
                        mallapply.ProjectTypeName = apply.ProjectTypeName;
                        mallapply.ProjectLevelID = apply.ProjectLevelID;
                        mallapply.ProjectLevelName = apply.ProjectLevelName;
                        mallapply.Products = apply.Products;
                        mallapply.ProductDesc = apply.ProductDesc;
                        mallapply.BusinessManager = apply.BusinessManager;
                        mallapply.Manager = apply.Manager;
                        mallapply.ManagerPosition = apply.ManagerPosition;
                        mallapply.ManagerMobile = apply.ManagerMobile;
                        mallapply.ManagerEmail = apply.ManagerEmail;
                        mallapply.Contacts = apply.Contacts;
                        mallapply.ContactsPosition = apply.ContactsPosition;
                        mallapply.ContactsMobile = apply.ContactsMobile;
                        mallapply.ContactsEmail = apply.ContactsEmail;

                        mallapply.UpdateTime = now;
                        mallapply.UpdatorID = Identity.CMSUser.ID;
                        mallapply.Updator = Identity.CMSUser.Name;
                        await mallApplyRepo.UpdateAsync(x => x.ID == apply.ID, mallapply, oldomcc);

                        var mall = await mallRepo.GetAsync(x => x.ID == mallapply.MallID);
                        var oldmall = mall.ToBsonDocument();
                        mall.MallType = apply.MallType;
                        mall.Name = apply.MallName;
                        mall.ENName = apply.MallEnName;
                        mall.City = apply.MallCity;
                        mall.CityID = apply.MallCityID;
                        mall.Address = apply.MallAddress;
                        mall.District = apply.MallDistrict;
                        mall.DistrictID = apply.MallDistrictID;
                        mall.Province = apply.MallProvince;
                        mall.ProvinceID = apply.MallProvinceID;
                        mall.Telphone = apply.MallTelphone;
                        mall.Logo = apply.Logo;
                        mall.Location = apply.Location;

                        mall.SignAreaID = apply.SignAreaID;
                        mall.SignAreaName = apply.SignAreaName;
                        mall.SignCityAreaID = apply.SignCityAreaID;
                        mall.SignCityAreaName = apply.SignCityAreaName;
                        mall.ProjectTypeID = apply.ProjectTypeID;
                        mall.ProjectTypeName = apply.ProjectTypeName;
                        mall.ProjectLevelID = apply.ProjectLevelID;
                        mall.ProjectLevelName = apply.ProjectLevelName;
                        mall.Products = apply.Products;
                        mall.ProductDesc = apply.ProductDesc;
                        mall.BusinessManager = apply.BusinessManager;
                        mall.Manager = apply.Manager;
                        mall.ManagerPosition = apply.ManagerPosition;
                        mall.ManagerMobile = apply.ManagerMobile;
                        mall.ManagerEmail = apply.ManagerEmail;
                        mall.Contacts = apply.Contacts;
                        mall.ContactsPosition = apply.ContactsPosition;
                        mall.ContactsMobile = apply.ContactsMobile;
                        mall.ContactsEmail = apply.ContactsEmail;

                        await mallRepo.UpdateAsync(x => x.ID == mall.ID, mall, oldmall);
                        ServiceConfig.cityList = null;//城市清空
                        return JsonResult(new { success = true, mid = mallapply.MallID, err = "" });
                    }
                    else
                    {
                        return JsonResult(new { success = false, err = "未找到记录，保存失败！" });
                    }

                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = "异常：" + ex.Message });
            }


        }

        #endregion

        #region 审核商场
        [CheckPermission(PermissionList.MallRegApplyAudit)]
        public async Task<ActionResult> AuditInfoEdit(long? id)
        {
            if (id.HasValue)
            {
                ViewBag.MallApply = await mallApplyRepo.GetAsync(x => x.ID == id.Value);
                ViewBag.hisList = await auditHistoryRepo.GetListAsync(x => x.MallApplyID == id.Value);
            }
            ViewBag.username = Identity.CMSUser.Name;
            return View();
        }

        public async Task<ActionResult> AuditInfoEditV2(long? id)
        {
            if (id.HasValue)
            {
                ViewBag.MallApply = await mallApplyRepo.GetAsync(x => x.ID == id.Value);
                ViewBag.hisList = await auditHistoryRepo.GetListAsync(x => x.MallApplyID == id.Value);
            }
            ViewBag.username = Identity.CMSUser.Name;
            ViewBag.AreaList = await basicDataRepo.GetBasicDataList("1");
            ViewBag.CityAreaList = await basicDataRepo.GetBasicDataList("12");
            ViewBag.ProductList = await basicDataRepo.GetBasicDataList("16");
            var mallGroupList = await mallGroupRepo.GetListAsync(t=>t.Status == Status.Normal && t.ProjectType == 2);
            //mallGroupList = mallGroupList.Where(t=>t.GroupCRMType!= GroupCRMType.UnKnown).ToList();
            ViewBag.mallGroupList = mallGroupList;
            ViewBag.UserBusinessPoolList = await userBusinessPoolRepo.GetListAsync(t=>t.Status == Status.Normal);

            return View();
        }

        [IgnoreCheckMall]
        public async Task<JsonResult> SaveAuditInfo(long mid, string auditAdvice, ApplyState applyState, AuditInfoRequest param)
        {
            var mallapply = await mallApplyRepo.GetAsync(x => x.MallID == mid);
            if (mallapply == null)
            {
                return JsonResult(new { success = false, err = "未找到相关数据！" });
            }
            var oldmall = mallapply.ToBsonDocument();
            mallapply.AuditerID = Identity.CMSUser.ID;
            mallapply.Auditer = Identity.CMSUser.Name;
            mallapply.AuditTime = DateTime.Now;
            mallapply.ApplyState = applyState;
            if (applyState == ApplyState.SaleManagerReviewed)
            {
                mallapply.AreaID = param.AreaID;
                mallapply.AreaName = param.AreaName;
                mallapply.CityAreaID = param.CityAreaID;
                mallapply.CityAreaName = param.CityAreaName;
            }
            else if (applyState == ApplyState.ProjectReviewed)
            {
                mallapply.ProjectManager = param.ProjectManager;
            } 
            else if (applyState == ApplyState.Pass) 
            {
                mallapply.CustomerManager = param.CustomerManager;
            }
            await mallApplyRepo.UpdateAsync(x => x.MallID == mid, mallapply, oldmall);

            AuditHistory auditHistory = new AuditHistory();
            auditHistory.MallApplyID = mallapply.ID;
            auditHistory.ApplyState = applyState;
            auditHistory.AuditAdvice = auditAdvice;
            auditHistory.Auditer = Identity.CMSUser.Name;
            auditHistory.AuditerID = Identity.CMSUser.ID;
            auditHistory.AuditTime = DateTime.Now;
            await auditHistoryRepo.InsertAsync(auditHistory);


            if (applyState == ApplyState.ProjectReviewed || applyState == ApplyState.Pass)
            {

                var entity = new MallApply();
                entity.ID = mallapply.ID;
                entity.Desc = param.Desc;
                entity.MainID = param.MainID;
                entity.ProjectType = param.ProjectType;
                if (param.ProjectType == 1)
                {
                    if (param.GroupCRMType == CRMType.UnKnown)
                    {
                        return JsonResult(new { success = false, err = "请选择集团CRM类型" });
                    }
                    if (param.GroupCRMType == CRMType.PrivateGroupCRM2 || param.GroupCRMType == CRMType.PrivateGroupCRM3)
                    {
                        entity.PrivateCRMMallID = param.PrivateCRMMallID;
                        entity.PrivateCRMGroupID = param.PrivateCRMGroupID;
                    }
                    else if (param.GroupCRMType == CRMType.ThirdCRM)
                    {
                        entity.PrivateCRMMallID = param.PrivateCRMMallID;
                    }
                    entity.GroupCRMType = param.GroupCRMType;
                }
                else if (param.ProjectType == 2)
                {
                    if (!param.GroupID.HasValue)
                    {
                        return JsonResult(new { success = false, err = "请选择所属集团" });
                    }
                    entity.GroupID = param.GroupID;
                    if (param.GroupID == -1)//创建集团
                    {
                        if (string.IsNullOrEmpty(param.AddGroupName))
                        {
                            return JsonResult(new { success = false, err = "请输入创建的集团名称" });
                        }
                        var mallGroup = await mallGroupRepo.GetAsync(t => t.Name == param.AddGroupName);
                        if (mallGroup != null && mallGroup.ID > 0)
                        {
                            return JsonResult(new { success = false, err = "集团名称重复" });
                        }
                        entity.AddGroupName = param.AddGroupName;
                        if (param.GroupCRMType == CRMType.CloudGroupCRM)
                        {
                            entity.UserBusinessMemberBonusPoolName = param.UserBusinessMemberBonusPoolName;
                        }
                        else if (param.GroupCRMType == CRMType.PrivateGroupCRM2)
                        {
                            entity.UserBusinessMemberBonusPoolName = param.UserBusinessMemberBonusPoolName;
                            entity.PrivateCRMMallID = param.PrivateCRMMallID;
                            entity.PrivateCRMGroupID = param.PrivateCRMGroupID;
                        }
                        else if (param.GroupCRMType == CRMType.PrivateGroupCRM3)
                        {
                            entity.GroupBonusType = param.GroupBonusType;
                            if (param.GroupBonusType == GroupBonusType.AllGroupBonus)
                            {
                                entity.UserBusinessMemberBonusPoolName = param.UserBusinessMemberBonusPoolName;
                                entity.PrivateCRMMallID = param.PrivateCRMMallID;
                            }
                            else if (param.GroupBonusType == GroupBonusType.PartGroupBonus)
                            {
                                if (!param.BusinessPoolType.HasValue)
                                {
                                    return JsonResult(new { success = false, err = "请选择业务池类型 " });
                                }
                                entity.BusinessPoolType = param.BusinessPoolType;
                                if (param.BusinessPoolType == 1)
                                {
                                    entity.UserBusinessMemberBonusPoolName = param.UserBusinessMemberBonusPoolName;
                                    entity.PrivateCRMMallID = param.PrivateCRMMallID;
                                }
                                else if (param.BusinessPoolType == 2)
                                {
                                    entity.UserBusinessMemberPoolName = param.UserBusinessMemberPoolName;
                                    entity.UserBusinessBonusPoolName = param.UserBusinessBonusPoolName;
                                    entity.PrivateCRMMallID = param.PrivateCRMMallID;
                                }

                            }
                            else if (param.GroupBonusType == GroupBonusType.SingleGroupBonus)
                            {
                                entity.UserBusinessMemberBonusPoolName = param.UserBusinessMemberBonusPoolName;
                                entity.PrivateCRMMallID = param.PrivateCRMMallID;
                            }
                            entity.PrivateCRMGroupID = param.PrivateCRMGroupID;

                        }
                        else if (param.GroupCRMType == CRMType.ThirdCRM)
                        {
                            entity.UserBusinessMemberBonusPoolName = param.UserBusinessMemberBonusPoolName;
                            entity.PrivateCRMMallID = param.PrivateCRMMallID;
                        }

                        entity.GroupCRMType = param.GroupCRMType;

                    }
                    else
                    {//选择集团
                        var mallGroup = await mallGroupRepo.GetAsync(t => t.ID == param.GroupID);
                        if (mallGroup != null && mallGroup.ID > 0)
                        {
                            if (mallGroup.CRMType == CRMType.CloudGroupCRM)//云集团
                            {
                                entity.UserBusinessMemberBonusPoolID = param.UserBusinessMemberBonusPoolID;
                            }
                            else if (mallGroup.CRMType == CRMType.PrivateGroupCRM2)//私有化集团2.0
                            {
                                entity.UserBusinessMemberBonusPoolID = param.UserBusinessMemberBonusPoolID;
                                entity.PrivateCRMMallID = param.PrivateCRMMallID;
                            }
                            else if (mallGroup.CRMType == CRMType.PrivateGroupCRM3)//私有化集团3.0
                            {
                                if (mallGroup.GroupBonusType == GroupBonusType.AllGroupBonus)
                                {
                                    entity.UserBusinessMemberBonusPoolID = param.UserBusinessMemberBonusPoolID;
                                    entity.PrivateCRMMallID = param.PrivateCRMMallID;
                                }
                                else if (mallGroup.GroupBonusType == GroupBonusType.PartGroupBonus)
                                {
                                    if (param.MemberBonusOrMemberPoolID.HasValue)
                                    {
                                        var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.ID == param.MemberBonusOrMemberPoolID);
                                        if (userBusinessPool != null && userBusinessPool.ID > 0)
                                        {
                                            if (userBusinessPool.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool)
                                            {
                                                entity.MemberBonusOrMemberPoolID = param.MemberBonusOrMemberPoolID;
                                                entity.PrivateCRMMallID = param.PrivateCRMMallID;
                                            }
                                            else if (userBusinessPool.BusinessType == ClientUser.Enum.BusinessType.MemberPool)
                                            {
                                                entity.MemberBonusOrMemberPoolID = param.MemberBonusOrMemberPoolID;
                                                entity.UserBusinessBonusPoolID = param.UserBusinessBonusPoolID;
                                                entity.PrivateCRMMallID = param.PrivateCRMMallID;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        return JsonResult(new { success = false, err = "请选择会员池(会员积分池)" });
                                    }

                                }
                                else if (mallGroup.GroupBonusType == GroupBonusType.SingleGroupBonus)
                                {
                                    entity.PrivateCRMMallID = param.PrivateCRMMallID;
                                }
                            }
                            else if (mallGroup.CRMType == CRMType.ThirdCRM) //第三方CRM
                            {
                                entity.UserBusinessMemberBonusPoolID = param.UserBusinessMemberBonusPoolID;
                                entity.PrivateCRMMallID = param.PrivateCRMMallID;
                            }
                        }

                    }

                }
                else
                {
                    return JsonResult(new { success = false, err = "请选择项目类型" });
                }

                await mallApplyRepo.ModifyProjectInfo(entity.ID, entity);
            }


            if (applyState == ApplyState.Pass)
            {

                var res = await mallRegApplyBusiness.MallInit(false,mid, mallapply.ID,WebConfig.PageJsonSettingsV2, Identity.CMSUser.ID, Identity.CMSUser.Name);
                if (res.Item1)
                {
                    await mallRepo.UpdateOneAsync(x => x.ID == mid, t => t.Set(x => x.Status, Enum.Status.Normal).Set(x => x.CustomerManager, param.CustomerManager));
                }
                else 
                {
                    return JsonResult(new { success = false, err = res.Item2 });
                }
                

            }
            else if (applyState == ApplyState.SaleManagerReviewed)
            {
                await mallRepo.UpdateOneAsync(x => x.ID == mid, t => t.Set(x => x.AreaID, param.AreaID).Set(x => x.AreaName, param.AreaName).Set(x => x.CityAreaID, param.CityAreaID).Set(x => x.CityAreaName, param.CityAreaName));

            } else if (applyState == ApplyState.ProjectReviewed) 
            {
                await mallRepo.UpdateOneAsync(x => x.ID == mid, t => t.Set(x => x.ProjectManager, param.ProjectManager));
            }

            return JsonResult(new { success = true, err = "" });
        }

        [HttpPost]
        public async Task<JsonResult> GetMallApply(long id) {

            var mallApply = await mallApplyRepo.GetAsync(t=>t.ID == id);
            if (mallApply!=null && mallApply.ID>0 && mallApply.GroupID.HasValue && mallApply.GroupID>0) {
                var group = await mallGroupRepo.GetAsync(t=>t.ID == mallApply.GroupID);
                if (group!=null && group.ID>0) {
                    mallApply.GroupIDType = group.CRMType;
                    mallApply.GroupIDBonusType = group.GroupBonusType;
                }
            }
            return JsonResult(new { success = true, mallApply = mallApply, err = "" });
        }

        /// <summary>
        /// 获取集团对应的会员积分池列表
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> getUserBusinessPoolByGroupID(long groupID)
        {
            var userBusinessPoolList = await userBusinessPoolRepo.GetListAsync(t=>t.GroupID == groupID);
      
            return JsonResult(new { success = true, userBusinessPoolList = userBusinessPoolList, err = "" });
        }
        #endregion
    }
}

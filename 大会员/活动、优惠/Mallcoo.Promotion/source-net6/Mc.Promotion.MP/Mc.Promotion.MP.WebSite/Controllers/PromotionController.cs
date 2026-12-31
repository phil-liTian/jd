using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.MP.Business;
using Mc.Promotion.MP.Repository;
using System.Web;
using Mc.Promotion.MP.WebSite.Filter;
using Mc.Promotion.MP.WebSite.Util;
using Mc.PromotionMPl.ViewModel;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Newtonsoft.Json;
using static ICSharpCode.SharpZipLib.Zip.ExtendedUnixData;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.ClientUser.Service.ContractModel;
using Mc.Promotion.MP.Repository.MPHui;
using ActEntity = Mc.Promotion.ActivityEntity.Promotion;
using ActCategoryEntity = Mc.Promotion.ActivityEntity.PromotionCategory;
using Mc.Promotion.MP.Repositor;
using Mc.Promotion.MP.WebSite.Models;
using Mc.Mall.Entity.Common;
using Mc.Mall.Entity.Activity;

namespace Mc.Promotion.MP.WebSite.Controllers
{
    public class PromotionController : BaseController
    {
        #region 仓储与构造
        /// <summary>
        /// 分类
        /// </summary>
        private PromotionCategoryRepo cgRepo;
        /// <summary>
        /// 优惠
        /// </summary>
        private PromotionRepo promotionRepo;
        /// <summary>
        /// 活动场次
        /// </summary>
        private PromotionSessionRepo promotionSessionRepo;
        /// <summary>
        /// 活动场次
        /// </summary>
        private ActivityCycleSessionRepo activityCycleSessionRepo;
        /// <summary>
        /// 消息通知任务
        /// </summary>
        private ActivityNoticeRepo activityNoticeRepo;
        /// <summary>
        /// 获取活动与优惠标签
        /// </summary>
        private ActivityInfoRepo activityInfoRepo;
        /// <summary>
        /// 获取活动Or优惠券相关数据
        /// </summary>
        private ActivityCouponTaskRepo actCouponTaskRepo;
        /// <summary>
        /// 优惠领取记录
        /// </summary>
        private PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo;
        /// <summary>
        /// 导数据仓储
        /// </summary>
        private ExportExcelRepo exportExcelRepo;
        private MallConfigRepo mallConfigRepo;
        private PromotionSignFieldRepo promotionSignFieldRepo;
        private BasicDictRepo basicDictRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public PromotionController(PromotionCategoryRepo cgRepo, ActivityNoticeRepo activityNoticeRepo, PromotionRepo promotionRepo, ActivityInfoRepo activityInfoRepo,
            ActivityCouponTaskRepo actCouponTaskRepo, PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo, ExportExcelRepo exportExcelRepo,
            MallConfigRepo mallConfigRepo, PromotionSignFieldRepo promotionSignFieldRepo, BasicDictRepo basicDictRepo, PromotionSessionRepo promotionSessionRepo, ActivityCycleSessionRepo activityCycleSessionRepo)
        {
            this.cgRepo = cgRepo;
            this.activityNoticeRepo = activityNoticeRepo;
            this.promotionRepo = promotionRepo;
            this.activityInfoRepo = activityInfoRepo;
            this.actCouponTaskRepo = actCouponTaskRepo;
            this.promotionUserReceiveDetailRepo = promotionUserReceiveDetailRepo;
            this.exportExcelRepo = exportExcelRepo;
            this.mallConfigRepo = mallConfigRepo;
            this.promotionSignFieldRepo = promotionSignFieldRepo;
            this.basicDictRepo = basicDictRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.activityCycleSessionRepo = activityCycleSessionRepo;
        }
        #endregion

        #region 活动、优惠分类

        #region 活动分类管理
        /// <summary>
        /// 活动分类列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionCategoryList)]
        [HttpGet]
        public ActionResult ActivityCategoryList()
        {
            ViewBag.usedForType = PromotionUsedForType.Activity;

            return View("PromotionCategoryList");
        }
        #endregion

        #region 优惠分类管理

        #region 分类列表
        /// <summary>
        /// 优惠分类列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.DiscountCategoryList, PermissionList.PromotionCategoryList)]
        [HttpGet]
        public ActionResult PromotionCategoryList()
        {
            ViewBag.usedForType = PromotionUsedForType.Promotion;

            return View();
        }

        /// <summary>
        /// 获取分类列表（用于编辑活动、优惠时）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetPromotionCategoryList(long mallID, PromotionUsedForType usedForType)
        {
            try
            {
                var list = await cgRepo.GetList(mallID, usedForType, false);

                return Json(new { success = true, err = "", data = list, dataL1 = list.Where(t => t.Level == 1).ToList(), dataL2 = list.Where(t => t.Level == 2).ToList() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         
        /// 获取分类列表用于展现jstreeGetPromotionCategoryList
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetPromotionCategoryList_JSTree(long mallID, PromotionUsedForType usedForType)
        {
            try
            {
                var list = await cgRepo.GetList(mallID, usedForType);

                //根节点
                var root = list.FirstOrDefault(t => t.ParentID == -1);
                long rootID = 0;
                string rootString = usedForType == PromotionUsedForType.Activity ? "活动分类" : "优惠分类";
                if (root == null && list.Count > 0)
                {
                    return Json(new { success = false, err = "存在分类但是没有顶级分类，请检查数据" });
                }
                else if (root != null)
                {//有根节点
                    rootID = root.ID;
                    rootString = root.Name;
                }

                List<JSTreeNode> jsTree = new List<JSTreeNode>();
                JSTreeNode rootNode = new JSTreeNode()
                {
                    id = rootID.ToString(),
                    text = rootString,
                    icon = "root",
                    children = new List<JSTreeNode>()
                };
                jsTree.Add(rootNode);


                var nodeListL1 = list.Where(t => t.ParentID == rootID).OrderBy(o => o.Rank).ToList();
                foreach (var cg in nodeListL1)
                {
                    //根节点的子节点
                    var L1 = new JSTreeNode()
                    {
                        id = cg.ID.ToString(),
                        text = cg.Name,
                        url = "true",
                        icon = cg.NotShowInList ? "onetree active-icon fa fa-eye-slash" : "onetree",
                        children = new List<JSTreeNode>()
                    };
                    rootNode.children.Add(L1);

                    //一级节点的子节点
                    var nodeListL2 = list.Where(t => t.ParentID == long.Parse(L1.id)).OrderBy(o => o.Rank).ToList();
                    foreach (var cg2 in nodeListL2)
                    {
                        L1.children.Add(new JSTreeNode()
                        {
                            id = cg2.ID.ToString(),
                            text = cg2.Name,
                            icon = cg2.NotShowInList ? "twotree active-icon fa fa-eye-slash" : "twotree",
                            children = new List<JSTreeNode>()
                        });
                    }
                }

                return Json(new { success = true, err = "", data = jsTree });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 获取分类详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetPromotionCategory(long id, long mallID)
        {
            try
            {
                var model = await cgRepo.GetAsync(id);
                if (model == null)
                {
                    return Json(new { success = false, err = "找不到分类详情" });
                }
                else if (model.MallID != mallID)
                {
                    return Json(new { success = false, err = "商场与分类不匹配" });
                }
                else
                {
                    if (!IsCanOperate(mallID))
                    {
                        return Json(new { success = false, err = "用户没有权限" });
                    }
                    var _preTime = "";
                    if (model.SendTimeType == 1)
                    {
                        _preTime = model.PreTime.HasValue ? model.PreTime.Value.ToString("HH:mm:ss") : "";
                    }
                    return Json(new { success = true, err = "", data = model, pretime = _preTime });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = "异常：" + ex.Message });
            }
        }
        #endregion

        #region 分类编辑
        /// <summary>
        /// 自定义活动分类-新增、编辑
        /// </summary>
        /// <param name="nextID">下节点ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionCategoryEdit, PermissionList.DiscountCategoryEdit)]
        [HttpPost]
        public async Task<JsonResult> DoPromotionCategoryEdit(string postData, long? nextID, long mallID)
        {
            var flag = false;
            if (!IsCanOperate(mallID))
            {
                return Json(new { success = false, err = "用户没有权限" });
            }

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<ActCategoryEntity>(postData, settings);
                    if (string.IsNullOrWhiteSpace(model.Name))
                    {
                        return Json(new { success = false, err = "分类名称不能为空" });
                    }
                    if (model.MallID != mallID)
                    {
                        return Json(new { success = false, err = "分类不属于当前商场" });
                    }
                    var isExists = await cgRepo.IsExistsName(model,model.ParentID);
                    if (isExists)
                    {
                        return Json(new { success = false, err = "该分类同级已经存在，不能重复添加" });
                    }

                    if (model.ParentID == -1 && model.Photo == "")
                    {//根节点头图为必填
                        return Json(new { success = false, err = "根分类头图为必填" });
                    }
                    if (model.ParentID == -1)
                    {
                        model.PhotoHeight = model.PhotoHeight == 0 ? 750 : model.PhotoHeight;
                        model.PhotoWidth = model.PhotoWidth == 0 ? 340 : model.PhotoWidth;
                        model.MidPhotoForListHeight = model.MidPhotoForListHeight == 0 ? 370 : model.MidPhotoForListHeight;
                        model.MidPhotoForListWidth = model.MidPhotoForListWidth == 0 ? 230 : model.MidPhotoForListWidth;
                    }
                    else
                    {
                        model.PhotoHeight = 0;
                        model.PhotoWidth = 0;
                        model.MidPhotoForListHeight = 0;
                        model.MidPhotoForListWidth = 0;
                        model.IsSupportMerchantCreation = false;
                        model.IsOpenMerchantReview = false;
                    }

                    if (model.SendTimeType == 1)
                    {
                        model.PreHours = 0;
                    }
                    else
                    {
                        model.PreDays = 0;
                        model.PreTime = null;
                    }
                    //编辑
                    if (model.ID > 0)
                    {
                        var promotionCategory = await cgRepo.GetAsync(model.ID);
                        var oldomcc = promotionCategory.ToBsonDocument();

                        #region 修改分类 判断是否为活动 且推送时间是否变更
                        if (promotionCategory.ParentID == -1 && promotionCategory.UsedForType == PromotionUsedForType.Activity)
                        {
                            if (promotionCategory.SendTimeType != model.SendTimeType || promotionCategory.PreDays != model.PreDays ||
                               promotionCategory.PreTime != model.PreTime || promotionCategory.PreHours != model.PreHours)
                            {
                                #region 有变动则存储变动记录
                                //第一步查询是否存在数据
                                var timeLong = GetTimeLong();
                                var notice = await activityNoticeRepo.GetNotice(mallID: promotionCategory.MallID, executeTimeDay: timeLong);
                                if (notice == null || notice.ID < 1)
                                {
                                    var noticeEn = new ActivityNotice()
                                    {
                                        MallID = promotionCategory.MallID,
                                        FirstSendTimeType = promotionCategory.SendTimeType,
                                        FirstPreDays = promotionCategory.PreDays,
                                        FirstPreTime = promotionCategory.PreTime,
                                        FirstPreHours = promotionCategory.PreHours,
                                        SendTimeType = model.SendTimeType,
                                        PreDays = model.PreDays,
                                        PreTime = model.PreTime,
                                        PreHours = model.PreHours,
                                        ExecuteStatus = 1,
                                        ExecuteTimeDay = timeLong,
                                        CreateTime = DateTime.Now
                                    };
                                    await activityNoticeRepo.InsertAsync(entity: noticeEn);
                                }
                                else
                                {
                                    var noticeEn = new ActivityNotice()
                                    {

                                        ID = notice.ID,
                                        SendTimeType = model.SendTimeType,
                                        PreDays = model.PreDays,
                                        PreTime = model.PreTime,
                                        PreHours = model.PreHours
                                    };
                                    await activityNoticeRepo.ModifyNotice(noticeEn);
                                }
                                #endregion
                            }
                        }
                        #endregion

                        promotionCategory.Name = model.Name;
                        promotionCategory.NotShowInList = model.NotShowInList;
                        //promotionCategory.IsSmallType = model.IsSmallType;
                        promotionCategory.PromotionDisplayStyle = model.PromotionDisplayStyle.HasValue ? model.PromotionDisplayStyle : null;
                        promotionCategory.TypeIcon = model.TypeIcon;
                        promotionCategory.Photo = model.Photo;
                        promotionCategory.Level = model.Level;
                        promotionCategory.Rank = model.Rank;
                        promotionCategory.IsNotShowInHome = model.IsNotShowInHome;
                        promotionCategory.PhotoWidth = model.PhotoWidth;
                        promotionCategory.PhotoHeight = model.PhotoHeight;
                        promotionCategory.MidPhotoForListWidth = model.MidPhotoForListWidth;
                        promotionCategory.MidPhotoForListHeight = model.MidPhotoForListHeight;
                        promotionCategory.IsLookBackShow = model.IsLookBackShow;
                        promotionCategory.IsOpenActFilterTag = model.IsOpenActFilterTag;
                        promotionCategory.CalendarBGImg = model.CalendarBGImg;
                        promotionCategory.UpdateTime = DateTime.Now;
                        promotionCategory.UpdatorID = Identity.CMSUser.ID;
                        promotionCategory.Updator = Identity.CMSUser.Name;
                        promotionCategory.SendTimeType = model.SendTimeType;
                        promotionCategory.SendTimeType = model.SendTimeType;
                        promotionCategory.PreHours = model.PreHours;
                        promotionCategory.PreTime = model.PreTime;
                        promotionCategory.PreDays = model.PreDays;
                        promotionCategory.IsSupportBilling = model.IsSupportBilling;
                        promotionCategory.GoodsClassifyNo = model.GoodsClassifyNo;
                        promotionCategory.GoodsNo = model.GoodsNo;
                        promotionCategory.GoodsName = model.GoodsName;
                        promotionCategory.GoodsRate = model.GoodsRate;
                        promotionCategory.NormsName = model.NormsName;
                        promotionCategory.Unit = model.Unit;
                        promotionCategory.IsAntiBrushing = model.IsAntiBrushing;
                        promotionCategory.IsEnableSliderVerification = model.IsEnableSliderVerification;
                        promotionCategory.IsSupportMerchantCreation = model.IsSupportMerchantCreation;
                        promotionCategory.IsOpenMerchantReview = model.IsOpenMerchantReview;

                        await cgRepo.UpdateAsync(t => t.ID == promotionCategory.ID, promotionCategory, oldomcc);
                        flag = true;
                    }
                    else
                    {
                        #region 检查
                        if (model.ParentID == -1)
                        {//创建根节点
                            model.Level = 0;
                        }
                        else
                        {//非根节点
                            var parent = await cgRepo.GetAsync(model.ParentID);
                            //目标父节点的子分类数量，
                            var childrenCount = await cgRepo.GetChildrenCount(model.MallID, model.UsedForType, model.ParentID);

                            if (parent == null)
                            {
                                return Json(new { success = flag, err = "操作取消，找不到上级分类：" + model.ParentID.ToString() + "！" });
                            }

                            //if (parent.Level == 0 && childrenCount >= 4)
                            //{//目标父节点为根节点
                            //    return Json(new { success = flag, err = "操作取消，至多建立四个一级分类！" });
                            //}
                            else if (parent.Level == 1 && childrenCount >= 10)
                            {//目标父节点为一级分类
                                return Json(new { success = flag, err = "操作取消，一级分类下至多建立10个二级分类！" });
                            }
                            else if (parent.Level >= 2)
                            {
                                return Json(new { success = flag, err = "操作取消，没有三级及以上分类！" });
                            }
                            model.Level = parent.Level + 1;
                        }

                        #endregion

                        //新增记录
                        model.Rank = await GetRankByNextNode(model, nextID);
                        model.CreateTime = DateTime.Now;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;

                        await cgRepo.InsertAsync(model);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 下节点在同一级时，占用下节点的排序，同级后面的排序都加1；下节点不在同一级时，则取同级最大排序加1；
        /// 新增分类或移动分类时调用，编辑时不需要
        /// </summary>
        /// <param name="model">当前节点</param>
        /// <param name="nextID">下节点ID</param>
        /// <returns></returns>
        public async Task<int> GetRankByNextNode(ActCategoryEntity model, long? nextID)
        {
            if (model.ParentID == -1)
            {//根节点
                return 0;
            }
            else if (!nextID.HasValue)
            {//没有下节点，取同级最大排序加1
                return await cgRepo.GetNewMaxRank(model.MallID, model.UsedForType, model.ParentID);
            }
            else
            {
                var next = await cgRepo.GetAsync(nextID.Value);
                if (model.ParentID == next.ParentID)
                {//同级：占用下节点的排序，同级后面的排序都加1
                    //同级后面的排序都加1
                    await cgRepo.ForwardRank(model.MallID, model.UsedForType, model.ParentID, next.Rank);

                    //占用下节点的排序
                    return next.Rank;
                }
                else
                {//不同级：取同级最大排序加1
                    return await cgRepo.GetNewMaxRank(model.MallID, model.UsedForType, model.ParentID);
                }

            }
        }
        #endregion
        #region 分类删除
        /// <summary>
        /// 自定义活动分类-删除
        /// </summary>
        /// <param name="shopID"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionCategoryEdit, PermissionList.DiscountCategoryEdit)]
        public async Task<ActionResult> PromotionCategoryDelete(long id, long mallID)
        {
            var flag = false;
            if (!IsCanOperate(mallID))
            {
                return Json(new { success = false, err = "用户没有权限" });
            }
            try
            {
                if (id > 0)
                {
                    var promotionCategory = await cgRepo.GetAsync(id);
                    if (promotionCategory.Status == Mc.Mall.Enum.Status.Deleted)
                    {
                        return Json(new { success = flag, err = "当前分类在此之前已经删除！" });
                    }
                    if (promotionCategory.MallID != mallID)
                    {
                        return Json(new { success = flag, err = "分类不属于当前商场！" });
                    }
                    var oldomcc = promotionCategory.ToBsonDocument();

                    ////权限判断(当前用户是否有权操作该商家)
                    //if (CheckMallPermission(promotionCategory.MallID))
                    //{
                    //该自定义分类已经被使用，不允许删除。

                    //当前分类下有子分类，请先删除子分类！
                    var isParent = await cgRepo.IsParent(promotionCategory.MallID, id);
                    if (isParent)
                    {
                        return Json(new { success = flag, err = "当前分类下有子分类，请先删除子分类！" });
                    }

                    promotionCategory.Status = Mc.Mall.Enum.Status.Deleted;
                    promotionCategory.UpdateTime = DateTime.Now;
                    promotionCategory.UpdatorID = Identity.CMSUser.ID;
                    promotionCategory.Updator = Identity.CMSUser.Name;

                    await cgRepo.UpdateAsync(t => t.ID == promotionCategory.ID, promotionCategory, oldomcc);
                    flag = true;
                    //}
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion
        #region 分类移动
        /// <summary>
        /// 变更活动分类父级
        /// </summary>
        /// <param name="shopID"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionCategoryEdit, PermissionList.DiscountCategoryEdit)]
        public async Task<ActionResult> PromotionCategoryUpdateParent(long id, long parentID, long position, long? nextID)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await cgRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();

                    //权限判断(当前用户是否有权操作该商家)
                    //if (CheckMallPermission(model.MallID))
                    //{
                    #region 检查
                    //非叶子节点不能变更父节点（最多两级）
                    var hasChildren = await cgRepo.IsParent(model.MallID, id);
                    if (hasChildren)
                    {
                        return Json(new { success = flag, err = "操作取消，当前分类下有子分类！" });
                    }

                    //最多两级
                    var parentCategory = await cgRepo.GetAsync(parentID);
                    if (parentCategory.Level >= 2)
                    {
                        return Json(new { success = flag, err = "操作取消，分类最多两级（不含根节点）！" });
                    }

                    //目标父节点的子分类数量，
                    var childrenCount = await cgRepo.GetChildrenCount(model.MallID, model.UsedForType, parentID);
                    //目标父节点为根节点，只有4个一级分类
                    //if (parentCategory.ParentID == -1 && childrenCount>=4)
                    //{
                    //    return Json(new { success = flag, err = "操作取消，至多建立四个一级分类！" });
                    //}
                    //目标父节点为一级节点，则只有10个二级分类
                    if (parentCategory.Level == 1 && childrenCount >= 10)
                    {
                        return Json(new { success = flag, err = "操作取消，一级分类下至多建立10个二级分类！" });
                    }
                    #endregion

                    model.ParentID = parentID;//注意不要与下面调换调用次序
                    model.Level = parentCategory.Level + 1;
                    model.Rank = await GetRankByNextNode(model, nextID);

                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await cgRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                    //}
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion
        #endregion

        #endregion


        #region 优惠

        #region 优惠列表
        /// <summary>
        /// 优惠列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.DiscountList, PermissionList.PromotionList)]
        public async Task<ActionResult> MallPromList(long mallID)
        {
            ViewBag.usedForType = PromotionUsedForType.Promotion;
            ViewBag.mallID = mallID;

            var categorylist = await cgRepo.GetList(mallID, PromotionUsedForType.Promotion, false);
            ViewBag.categorylist = categorylist;
            //权限判断(当前用户是否有权操作该商场)
            return View();
        }

        /// <summary>
        /// 活动列表页面分页查询
        /// </summary>
        /// <param name="MallId">商场ID</param>
        /// <param name="StartTime">活动开始时间</param>
        /// <param name="EndTime">活动结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <param name="Status">状态</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="jsFunc"></param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        [CheckPermission(PermissionList.DiscountList, PermissionList.PromotionList)]
        public async Task<ActionResult> MallPromListView(PromotionUsedForType usedForType, long mallID, Mc.Mall.Enum.Status? status, DateTime? StartTime, DateTime? EndTime, string Name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, int? SessionType, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.usedForType = usedForType;

            //权限判断(当前用户是否有权操作该商家)
            long count = 0;

            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            var list = await promotionRepo.GetList(usedForType, mallID, status, StartTime, EndTime, Name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType, "", sf, sd, pageIndex, pageSize);
            ViewBag.SortFiled = sf;
            ViewBag.SortDirection = sd;
            ViewBag.PromotionList = list;
            count = await promotionRepo.GetCount(usedForType, mallID, status, StartTime, EndTime, Name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View();
        }
        /// <summary>
        /// 活动-优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.DiscountList, PermissionList.PromotionList)]
        public async Task<JsonResult> PromotionListView([FromBody] PromotionListViewRequest request)
        {
           var sf = "_id";
           var sd = "desc";
            var list = await promotionRepo.GetList(request.UsedForType, request.MallID, request.Status, request.StartTime, request.EndTime, request.Name, request.ID, request.CategoryID, request.SubCategoryID, request.NotShowInList, request.Plane, request.SessionType, "", sf, sd, request.PageIndex, request.PageSize);

            return Json(new { success = true,data = list  });
        }

        #endregion

        #region 编辑
        /// <summary>
        /// 优惠编辑
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.DiscountEdit)]
        public async Task<ActionResult> PromotionEdit(long? id,long mallID)
        {
            ViewBag.mallID = mallID;
            ViewBag.usedForType = PromotionUsedForType.Promotion;

            var couponConfig = await GetCouponConfig(mallID);
            if (couponConfig != null)
            {

                ViewBag.CouponCofnig = couponConfig.CouponSysType;
            }
            else
            {
                ViewBag.CouponCofnig = 1;  // 如果没有配置就默认用  猫酷的
            }
            var commpageUrl = $"{WebConfig.Site_Commpage}?mallID={ViewBag.mallID}&SceneID={WebConfig.Commpage_SceneID}&BusiType={WebConfig.Commpage_BusiType}";
            ViewBag.IsEffect = 0;
            if (!id.HasValue || id.Value == 0)//新增
            {
                ViewBag.isNew = 1;
            }
            else//编辑
            {
                ViewBag.isNew = 2;
                var model = await promotionRepo.GetPromotion(id.Value);

                //  model.CouponSysType =  couponConfig.CouponSysType;//2;//暂时
                if (model.Version == 4)
                {
                    commpageUrl += $"&BusinessID={id.Value}";
                }
                /* if(!string.IsNullOrEmpty(model.CommpageID))
                 {
                     commpageUrl += $"&ID={model.CommpageID}";
                 }*/
                if (model == null)
                {
                    Util.CommonBLL.GotoError(2);
                }
                DateTime now = DateTime.Now;
                if (now >= model.StartTime && now <= model.EndTime)
                {
                    ViewBag.IsEffect = 1;//生效
                }
                ViewBag.promotion = model;

                ViewBag.ActInfo = await activityInfoRepo.GetByActID(id.Value);

                #region 券信息
                var RewardPlanList = new List<VoucherBonusViewModel>();
                if (model != null && model.RewardPlanList != null && model.RewardPlanList.Count() > 0)
                {
                    ICouponService coupon = null;
                    if (model.CouponSysType == 2) //集团券
                    {
                        //coupon = new GroupCouponService(model.MallID, model.RewardPlanList, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                    else  //mall 券
                    {

                        coupon = new MallcooCouponService(model.RewardPlanList);
                    }
                    RewardPlanList = await CouponBusiness.Instance.GetCouponDetails(coupon);
                }
                ViewBag.RewardPlanList = RewardPlanList;
                #endregion
            }
            commpageUrl = commpageUrl + $"&v={Util.CommonBLL.GetLongTime()}";
            ViewBag.CommPageUrl = commpageUrl;
            ViewBag.Category = await cgRepo.GetPromotionParentCategory(mallid: Identity.MallID);
            return View();
        }
        #endregion

        #region 优惠保存

        /// <summary>
        /// 保存活动信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.DiscountEdit)]
        [System.Web.Mvc.ValidateInput(false)]
        public async Task<JsonResult> DoMallPromEdit(string postData, string rewardPlanData, string strArticle, string pact, string wxContent, string signFieldData, bool isCopy, string wxTitle, long mallID, List<ActLabelItem> labelItems = null)
        {
            var flag = false;
            var err = "";

            List<string> errList_Voucher = new List<string>();//券投放错误信息
            try
            {
                if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                {
                    if (!Identity.CMSUser.MallIDList.Contains(mallID))
                    {
                        return Json(new { success = false, err = "账号与商场不匹配" });
                    }
                }
            }
            catch
            {
                return Json(new { success = false, err = "账号与商场不匹配" });
            }
            try
            {
                strArticle = HttpUtility.UrlDecode(strArticle, System.Text.Encoding.UTF8);

                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ActEntity>(postData);
                model.Pact = pact;
                if (model.WeixinRelay != null)
                {
                    model.WeixinRelay.Content = wxContent;
                    model.WeixinRelay.Title = wxTitle;
                }
                if (model.MallID != mallID)
                {
                    return Json(new { success = false, err = "商场与活动优惠不匹配" });
                }

                //优惠时间只选日期不到时分秒，默认结束时间、展示结束时间为23分59分
                if (model.UsedForType == PromotionUsedForType.Promotion)
                {
                    model.Version = 4; // 优惠新版本接入核心资格
                    //model.EndTime = DateTime.Parse(model.EndTime.ToString("yyyy-MM-dd") + " 23:59:59");
                    //model.PublishEndTime = DateTime.Parse(model.PublishEndTime.ToString("yyyy-MM-dd") + " 23:59:59");
                    if (model.MemberLimit.IsGetLimit && model.MemberLimit.LimitType == 2 && model.MemberLimit.RegisterTimeEnd.HasValue)
                    {
                        model.MemberLimit.RegisterTimeEnd = model.MemberLimit.RegisterTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                    }
                }

                if ((model.ShowStartTime.HasValue && !model.ShowEndTime.HasValue) || (!model.ShowStartTime.HasValue && model.ShowEndTime.HasValue))
                {
                    return Json(new { success = flag, err = "展示时间要么都为空,要么都不为空！" });
                }

                if (string.IsNullOrWhiteSpace(model.Photo))
                {
                    return Json(new { success = flag, err = "请上传列表图片" });
                }

                if (string.IsNullOrEmpty(strArticle))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠详情" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动详情" });
                    }
                }

                if (string.IsNullOrEmpty(model.Pact))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠规则" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动规则" });
                    }
                }

                //富文本防Xss
                strArticle = CommonBLL.AnitXssForRichText(strArticle);
                if (isCopy)
                {
                    model.ID = 0;
                }

                if (model.ID == 0)
                {//新增
                    var filterError = PrepareUserIdentity(model, null, postData);
                    if (filterError != null)
                    {
                        return Json(new { success = false, err = filterError });
                    }


                    model.Article = strArticle;
                    model.CreateTime = DateTime.Now;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;
                    model.UpdateTime = model.CreateTime;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.Status = Status.Freezed;

                    model.IsUseScope = true;
                    model.IsOpenScope = true;
                    model.CouponRuleIdList = new List<long>();
                    model.ScopeType = 1;
                    model.PromotionCoupons = new List<PromotionCoupon>(); ;
                    model.ShopIDList = new List<long>();

                    await promotionRepo.InsertAsync(model);

                    var oldomcc = model.ToBsonDocument();

                    await EditLabel(actEn: model, labelItems: labelItems);

                    #region 券投放

                    int putInId = model.UsedForType == PromotionUsedForType.Promotion ? 3 : 2;
                    List<RewardPlan> rewardPlanModel = null;
                    if (!string.IsNullOrEmpty(rewardPlanData))
                    {
                        rewardPlanModel = JsonConvert.DeserializeObject<List<RewardPlan>>(rewardPlanData, settings);

                    }
                    model.RewardPlanList = rewardPlanModel;

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0)  //有新增的券 才去调用 ，没有不调用
                    {

                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券 无集团券
                           // coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, null, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }
                    }

                    #endregion
                    if (!string.IsNullOrEmpty(err))
                    {
                        return Json(new { success = flag, err = err });
                    }

                    model.Status = Status.Normal;
                    await promotionRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);

                    #region 新增优惠时 增加Redis数据

                    if (model.UsedForType == PromotionUsedForType.Promotion && model.RewardPlanList != null && model.RewardPlanList.Count > 0)
                    {
                        #region 入口库存每天发放之和
                        var ts = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).AddDays(1).AddSeconds(-1) - DateTime.Now;
                        var key = $"YH_Entrance_Day_{model.MallID}_{model.ID}";
                        var dayEntranceCount = model.RewardPlanList.Sum(x => x.PerDayLimite);
                        dayEntranceCount += Convert.ToInt64(dayEntranceCount * 0.1);
                        if (!Cache.PromotionCache.Instance.IsKeyExists(key: key))
                        {
                            Cache.PromotionCache.Instance.SetAsync(key, dayEntranceCount, ts);
                        }
                        else
                        {
                            bool isDelSuccess = Cache.PromotionCache.Instance.KeyDelete(key: key);
                            if (isDelSuccess)
                            {
                                Cache.PromotionCache.Instance.SetAsync(key, dayEntranceCount, ts);
                            }
                        }
                        #endregion

                        foreach (var item in model.RewardPlanList)
                        {
                            #region 券每日限制
                            var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                            if (!Cache.PromotionCache.Instance.IsKeyExists(key: dayLimitCountKey))
                            {
                                Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                            }
                            else
                            {
                                bool isDelSuccess = Cache.PromotionCache.Instance.KeyDelete(key: dayLimitCountKey);
                                if (isDelSuccess)
                                {
                                    Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                                }
                            }
                            #endregion
                        }
                    }
                    #endregion

                    #region 优惠接入核心资格
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        #region 如果是优惠 查看是否有优惠核心
                        if (!string.IsNullOrEmpty(model.CommpageID))
                        {
                            var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID,
                                BaseConfigInfoID = model.CommpageID,
                                BusinessID = model.ID.ToString()
                            };
                            try
                            {
                                var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                                if (result.Code != 1)
                                {
                                    await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                                    return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败" });
                                }
                            }
                            catch
                            {
                                // 设置优惠核心超时置为失败
                                await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                                return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败" });
                            }
                        }
                        #endregion
                    }
                    #endregion

                    await UpdateScope(actID: model.ID, mallID: model.MallID);

                    flag = true;
                }
                else
                {
                    var orginModel = await promotionRepo.GetAsync(model.ID);
                    var oldomcc = orginModel.ToBsonDocument();

                    var filterError = PrepareUserIdentity(model, orginModel, postData);
                    if (filterError != null)
                    {
                        return Json(new { success = false, err = filterError });
                    }

                    var oldPromotionRewardPlanList = (await promotionRepo.GetAsync(model.ID)).RewardPlanList;

                    List<RewardPlan> rewardPlanModel = null;

                    if (!string.IsNullOrEmpty(rewardPlanData))
                    {
                        rewardPlanModel = JsonConvert.DeserializeObject<List<RewardPlan>>(rewardPlanData, settings);

                    }
                    model.RewardPlanList = rewardPlanModel;

                    #region 券投放
                    //有券保存，去投放（加库存或者退库存）
                    //无券保存，也去投放（退库存），但是要看看原来有没有券
                    if ((rewardPlanModel != null && rewardPlanModel.Count > 0) || (orginModel.RewardPlanList != null && orginModel.RewardPlanList.Count > 0))
                    {
                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券
                           // coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        //去投放
                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, orginModel, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }
                    }
                    #endregion
                    if (!string.IsNullOrEmpty(err))
                    {
                        return Json(new { success = flag, err = err });
                    }


                    //不修改的部分
                    model.IsGiftPackage = orginModel.IsGiftPackage;
                    model.MallID = orginModel.MallID;
                    model.MallName = orginModel.MallName;
                    model.UsedForType = orginModel.UsedForType;
                    model.Status = orginModel.Status;//此处的修改不变更状态
                    model.CreateTime = orginModel.CreateTime;
                    model.CreatorID = orginModel.CreatorID;
                    model.Creator = orginModel.Creator;
                    if (string.IsNullOrEmpty(model.CommpageID))
                    {
                        model.CommpageID = orginModel.CommpageID;
                    }
                    //update
                    model.Article = strArticle;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    model.IsUseScope = orginModel.IsUseScope;
                    model.IsOpenScope = orginModel.IsOpenScope;
                    model.CouponRuleIdList = orginModel.CouponRuleIdList;
                    model.ScopeType = orginModel.ScopeType;
                    model.PromotionCoupons = orginModel.PromotionCoupons;
                    model.ShopIDList = orginModel.ShopIDList;
                                       
                    #region  修改Redis库存 看更改量
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        // 有效时间 每日领取限制  每人每日领取限制
                        var ts = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).AddDays(1).AddSeconds(-1) - DateTime.Now;
                        // 获取每日库存操作数量
                        var dayLimitOperatorCount = 0l;

                        #region 获取 编辑 新增 修改的奖励计划
                        // 找到新增的投放
                        var newlyRewardPlanList = new List<RewardPlan>();
                        // 编辑前后都有的奖励计划
                        var editRewardPlanList = new List<RewardPlan>();
                        // 删除的奖励计划
                        var delRewardPlanList = new List<RewardPlan>();
                        if (oldPromotionRewardPlanList == null || oldPromotionRewardPlanList.Count < 1)
                        {
                            newlyRewardPlanList = model.RewardPlanList;
                        }
                        if (model.RewardPlanList == null || model.RewardPlanList.Count < 1)
                        {
                            delRewardPlanList = oldPromotionRewardPlanList;
                        }
                        if (model.RewardPlanList != null && oldPromotionRewardPlanList != null && oldPromotionRewardPlanList.Count > 0 && model.RewardPlanList.Count > 0)
                        {
                            editRewardPlanList = model.RewardPlanList.FindAll(x => oldPromotionRewardPlanList.Select(o => o.CardVoucherID).ToList().Contains(x.CardVoucherID));

                            newlyRewardPlanList = model.RewardPlanList.FindAll(x => !(oldPromotionRewardPlanList.Select(o => o.CardVoucherID).ToList().Contains(x.CardVoucherID)));

                            delRewardPlanList = oldPromotionRewardPlanList.FindAll(x => !(model.RewardPlanList.Select(o => o.CardVoucherID).ToList().Contains(x.CardVoucherID)));
                        }
                        #endregion

                        #region 操作奖励计划库存
                        #region 新增
                        if (newlyRewardPlanList != null && newlyRewardPlanList.Count > 0)
                        {
                            #region 新增
                            foreach (var item in newlyRewardPlanList)
                            {
                                dayLimitOperatorCount += item.PerDayLimite;
                                #region 券每日限制
                                var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                                if (!Cache.PromotionCache.Instance.IsKeyExists(key: dayLimitCountKey))
                                {
                                    Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                                }
                                else
                                {
                                    bool isDelSuccess = Cache.PromotionCache.Instance.KeyDelete(key: dayLimitCountKey);
                                    if (isDelSuccess)
                                    {
                                        Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                                    }
                                }
                                #endregion
                            }
                            #endregion
                        }
                        #endregion

                        #region 删除
                        if (delRewardPlanList != null && delRewardPlanList.Count > 0)
                        {
                            #region 删除
                            foreach (var item in delRewardPlanList)
                            {
                                //
                                var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                                var delDayLimitCount = Cache.PromotionCache.Instance.Get<long>(key: dayLimitCountKey);
                                dayLimitOperatorCount -= delDayLimitCount;
                                Cache.PromotionCache.Instance.KeyDelete(key: dayLimitCountKey);
                            }
                            #endregion
                        }
                        #endregion

                        #region 编辑
                        if (editRewardPlanList != null && editRewardPlanList.Count > 0)
                        {
                            foreach (var item in editRewardPlanList)
                            {
                                var currentRewardPlan = model.RewardPlanList.Find(x => x.CardVoucherID == item.CardVoucherID);
                                var oldRewardPlan = oldPromotionRewardPlanList.Find(x => x.CardVoucherID == item.CardVoucherID);
                                if (currentRewardPlan.PerDayLimite != oldRewardPlan.PerDayLimite)
                                {
                                    #region 券每日限制
                                    var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                                    var isExists = Cache.PromotionCache.Instance.IsKeyExists(key: dayLimitCountKey, value: currentRewardPlan.PerDayLimite, ts: ts);
                                    if (!isExists)
                                    {
                                        dayLimitOperatorCount = dayLimitOperatorCount + currentRewardPlan.PerDayLimite - oldRewardPlan.PerDayLimite;
                                        await Cache.PromotionCache.Instance.SetIncrementAsync(key: dayLimitCountKey, value: (currentRewardPlan.PerDayLimite - oldRewardPlan.PerDayLimite));
                                    }
                                    #endregion
                                }
                            }
                        }
                        #endregion

                        #endregion

                        #region 操作入口库存

                        var entranceKey = $"YH_Entrance_Day_{model.MallID}_{model.ID}";
                        if (dayLimitOperatorCount > 0)
                        {
                            dayLimitOperatorCount += Convert.ToInt64(dayLimitOperatorCount * 0.1);
                        }
                        var isEntranceDayExists = Cache.PromotionCache.Instance.IsKeyExists(key: entranceKey);
                        if (isEntranceDayExists)
                        {
                            if (dayLimitOperatorCount != 0)
                            {
                                await Cache.PromotionCache.Instance.SetIncrementAsync(key: entranceKey, value: dayLimitOperatorCount);
                            }
                        }
                        else
                        {
                            // 不存在 则为所有每日相加
                            if (model.RewardPlanList != null && model.RewardPlanList.Count > 0)
                            {
                                Cache.PromotionCache.Instance.IsKeyExists(key: entranceKey, value: model.RewardPlanList.Sum(o => o.PerDayLimite), ts: ts);
                            }
                        }
                        #endregion

                    }
                    #endregion

                    await promotionRepo.UpdateAsync(model.ID, model);

                    await EditLabel(actEn: model, labelItems: labelItems);

                    #region 优惠接入核心资格
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        #region 如果是优惠 查看是否有优惠核心
                        if (!string.IsNullOrEmpty(model.CommpageID))
                        {
                            var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID,
                                BaseConfigInfoID = model.CommpageID,
                                BusinessID = model.ID.ToString()
                            };
                            try
                            {
                                var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                                if (result.Code != 1)
                                {
                                    return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败" });
                                }
                            }
                            catch
                            {
                                return Json(new { success = false, isGoToList = true, err = "设置资格型优惠超时,请重试" });
                            }
                        }
                        #endregion
                    }
                    #endregion

                    if (orginModel.IsUseScope)
                    {
                        await UpdateScope(actID: model.ID, mallID: model.MallID);
                    }

                    flag = true;
                }

                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {

                return Json(new { success = flag, err = ex.Message });
            }
        }


        /// <summary>
        /// 保存优惠信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.DiscountEdit)]
        [System.Web.Mvc.ValidateInput(false)]
        public async Task<JsonResult> DoMallPromEditV2([FromBody] DoPromotionEditRequest request)
        {
            var flag = false;
            var err = "";

            List<string> errList_Voucher = new List<string>();//券投放错误信息
            try
            {
                if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                {
                    if (!Identity.CMSUser.MallIDList.Contains(request.MallID))
                    {
                        return Json(new { success = false, err = "账号与商场不匹配" });
                    }
                }
            }
            catch
            {
                return Json(new { success = false, err = "账号与商场不匹配" });
            }
            try
            {
                request.StrArticle = HttpUtility.UrlDecode(request.StrArticle, System.Text.Encoding.UTF8);

                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ActEntity>(request.PostData);
                model.Pact = request.Pact;
                if (model.WeixinRelay != null)
                {
                    model.WeixinRelay.Content = request.WxContent;
                    model.WeixinRelay.Title = request.WxTitle;
                }
                if (model.MallID != request.MallID)
                {
                    return Json(new { success = false, err = "商场与活动优惠不匹配" });
                }

                //优惠时间只选日期不到时分秒，默认结束时间、展示结束时间为23分59分
                if (model.UsedForType == PromotionUsedForType.Promotion)
                {
                    model.Version = 4; // 优惠新版本接入核心资格
                    //model.EndTime = DateTime.Parse(model.EndTime.ToString("yyyy-MM-dd") + " 23:59:59");
                    //model.PublishEndTime = DateTime.Parse(model.PublishEndTime.ToString("yyyy-MM-dd") + " 23:59:59");
                    if (model.MemberLimit.IsGetLimit && model.MemberLimit.LimitType == 2 && model.MemberLimit.RegisterTimeEnd.HasValue)
                    {
                        model.MemberLimit.RegisterTimeEnd = model.MemberLimit.RegisterTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                    }
                }

                if ((model.ShowStartTime.HasValue && !model.ShowEndTime.HasValue) || (!model.ShowStartTime.HasValue && model.ShowEndTime.HasValue))
                {
                    return Json(new { success = flag, err = "展示时间要么都为空,要么都不为空！" });
                }

                if (string.IsNullOrWhiteSpace(model.Photo))
                {
                    return Json(new { success = flag, err = "请上传列表图片" });
                }

                if (string.IsNullOrEmpty(request.StrArticle))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠详情" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动详情" });
                    }
                }

                if (string.IsNullOrEmpty(model.Pact))
                {
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        return Json(new { success = flag, err = "请填写优惠规则" });
                    }
                    else if (model.UsedForType == PromotionUsedForType.Activity)
                    {
                        return Json(new { success = flag, err = "请填写活动规则" });
                    }
                }

                //富文本防Xss
                request.StrArticle = CommonBLL.AnitXssForRichText(request.StrArticle);
                if (request.IsCopy)
                {
                    model.ID = 0;
                }

                if (model.ID == 0)
                {//新增
                    var filterError = PrepareUserIdentity(model, null, request.PostData);
                    if (filterError != null)
                    {
                        return Json(new { success = false, err = filterError });
                    }


                    model.Article = request.StrArticle;
                    model.CreateTime = DateTime.Now;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;
                    model.UpdateTime = model.CreateTime;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.Status = Status.Freezed;

                    model.IsUseScope = true;
                    model.IsOpenScope = true;
                    model.CouponRuleIdList = new List<long>();
                    model.ScopeType = 1;
                    model.PromotionCoupons = new List<PromotionCoupon>(); ;
                    model.ShopIDList = new List<long>();

                    await promotionRepo.InsertAsync(model);

                    var oldomcc = model.ToBsonDocument();

                    await EditLabel(actEn: model, labelItems: request.LabelItems);

                    #region 券投放

                    int putInId = model.UsedForType == PromotionUsedForType.Promotion ? 3 : 2;
                    List<RewardPlan> rewardPlanModel = null;
                    if (!string.IsNullOrEmpty(request.RewardPlanData))
                    {
                        rewardPlanModel = JsonConvert.DeserializeObject<List<RewardPlan>>(request.RewardPlanData, settings);

                    }
                    model.RewardPlanList = rewardPlanModel;

                    if (rewardPlanModel != null && rewardPlanModel.Count > 0)  //有新增的券 才去调用 ，没有不调用
                    {

                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券 无集团券
                            // coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, null, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }
                    }

                    #endregion
                    if (!string.IsNullOrEmpty(err))
                    {
                        return Json(new { success = flag, err = err });
                    }

                    await promotionRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);

                    #region 新增优惠时 增加Redis数据

                    if (model.UsedForType == PromotionUsedForType.Promotion && model.RewardPlanList != null && model.RewardPlanList.Count > 0)
                    {
                        #region 入口库存每天发放之和
                        var ts = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).AddDays(1).AddSeconds(-1) - DateTime.Now;
                        var key = $"YH_Entrance_Day_{model.MallID}_{model.ID}";
                        var dayEntranceCount = model.RewardPlanList.Sum(x => x.PerDayLimite);
                        dayEntranceCount += Convert.ToInt64(dayEntranceCount * 0.1);
                        if (!Cache.PromotionCache.Instance.IsKeyExists(key: key))
                        {
                            Cache.PromotionCache.Instance.SetAsync(key, dayEntranceCount, ts);
                        }
                        else
                        {
                            bool isDelSuccess = Cache.PromotionCache.Instance.KeyDelete(key: key);
                            if (isDelSuccess)
                            {
                                Cache.PromotionCache.Instance.SetAsync(key, dayEntranceCount, ts);
                            }
                        }
                        #endregion

                        foreach (var item in model.RewardPlanList)
                        {
                            #region 券每日限制
                            var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                            if (!Cache.PromotionCache.Instance.IsKeyExists(key: dayLimitCountKey))
                            {
                                Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                            }
                            else
                            {
                                bool isDelSuccess = Cache.PromotionCache.Instance.KeyDelete(key: dayLimitCountKey);
                                if (isDelSuccess)
                                {
                                    Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                                }
                            }
                            #endregion
                        }
                    }
                    #endregion

                    #region 优惠接入核心资格
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        #region 如果是优惠 查看是否有优惠核心
                        if (!string.IsNullOrEmpty(model.CommpageID))
                        {
                            var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID,
                                BaseConfigInfoID = model.CommpageID,
                                BusinessID = model.ID.ToString()
                            };
                            try
                            {
                                var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                                if (result.Code != 1)
                                {
                                    await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                                    return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败" });
                                }
                            }
                            catch
                            {
                                // 设置优惠核心超时置为失败
                                await promotionRepo.SetCommpageID(promotionID: model.ID, commpageID: "");
                                return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败" });
                            }
                        }
                        #endregion
                    }
                    #endregion

                    await UpdateScope(actID: model.ID, mallID: model.MallID);

                    flag = true;
                }
                else
                {
                    var orginModel = await promotionRepo.GetAsync(model.ID);
                    var oldomcc = orginModel.ToBsonDocument();

                    var filterError = PrepareUserIdentity(model, orginModel, request.PostData);
                    if (filterError != null)
                    {
                        return Json(new { success = false, err = filterError });
                    }

                    var oldPromotionRewardPlanList = (await promotionRepo.GetAsync(model.ID)).RewardPlanList;

                    List<RewardPlan> rewardPlanModel = null;

                    if (!string.IsNullOrEmpty(request.RewardPlanData))
                    {
                        rewardPlanModel = JsonConvert.DeserializeObject<List<RewardPlan>>(request.RewardPlanData, settings);

                    }
                    model.RewardPlanList = rewardPlanModel;

                    #region 券投放
                    //有券保存，去投放（加库存或者退库存）
                    //无券保存，也去投放（退库存），但是要看看原来有没有券
                    if ((rewardPlanModel != null && rewardPlanModel.Count > 0) || (orginModel.RewardPlanList != null && orginModel.RewardPlanList.Count > 0))
                    {
                        ICouponService coupon = null;

                        if (model.CouponSysType == 2)
                        {
                            //创建集团券
                            // coupon = new GroupCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }
                        else
                        {
                            //创建猫酷券
                            coupon = new MallcooCouponService(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        }

                        //去投放
                        var result = await CouponBusiness.Instance.PutInRewardPlanList(coupon, orginModel, model);
                        if (result.code == 1)
                        {
                            model.RewardPlanList = result.newRewardPlan;
                        }
                        else
                        {
                            err = result.msg;
                        }
                    }
                    #endregion
                    if (!string.IsNullOrEmpty(err))
                    {
                        return Json(new { success = flag, err = err });
                    }


                    //不修改的部分
                    model.IsGiftPackage = orginModel.IsGiftPackage;
                    model.MallID = orginModel.MallID;
                    model.MallName = orginModel.MallName;
                    model.UsedForType = orginModel.UsedForType;
                    model.Status = Status.Freezed;//修改后状态变更为冻结
                    model.CreateTime = orginModel.CreateTime;
                    model.CreatorID = orginModel.CreatorID;
                    model.Creator = orginModel.Creator;
                    if (string.IsNullOrEmpty(model.CommpageID))
                    {
                        model.CommpageID = orginModel.CommpageID;
                    }
                    //update
                    model.Article = request.StrArticle;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    model.IsUseScope = orginModel.IsUseScope;
                    model.IsOpenScope = orginModel.IsOpenScope;
                    model.CouponRuleIdList = orginModel.CouponRuleIdList;
                    model.ScopeType = orginModel.ScopeType;
                    model.PromotionCoupons = orginModel.PromotionCoupons;
                    model.ShopIDList = orginModel.ShopIDList;

                    #region  修改Redis库存 看更改量
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        // 有效时间 每日领取限制  每人每日领取限制
                        var ts = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).AddDays(1).AddSeconds(-1) - DateTime.Now;
                        // 获取每日库存操作数量
                        var dayLimitOperatorCount = 0l;

                        #region 获取 编辑 新增 修改的奖励计划
                        // 找到新增的投放
                        var newlyRewardPlanList = new List<RewardPlan>();
                        // 编辑前后都有的奖励计划
                        var editRewardPlanList = new List<RewardPlan>();
                        // 删除的奖励计划
                        var delRewardPlanList = new List<RewardPlan>();
                        if (oldPromotionRewardPlanList == null || oldPromotionRewardPlanList.Count < 1)
                        {
                            newlyRewardPlanList = model.RewardPlanList;
                        }
                        if (model.RewardPlanList == null || model.RewardPlanList.Count < 1)
                        {
                            delRewardPlanList = oldPromotionRewardPlanList;
                        }
                        if (model.RewardPlanList != null && oldPromotionRewardPlanList != null && oldPromotionRewardPlanList.Count > 0 && model.RewardPlanList.Count > 0)
                        {
                            editRewardPlanList = model.RewardPlanList.FindAll(x => oldPromotionRewardPlanList.Select(o => o.CardVoucherID).ToList().Contains(x.CardVoucherID));

                            newlyRewardPlanList = model.RewardPlanList.FindAll(x => !(oldPromotionRewardPlanList.Select(o => o.CardVoucherID).ToList().Contains(x.CardVoucherID)));

                            delRewardPlanList = oldPromotionRewardPlanList.FindAll(x => !(model.RewardPlanList.Select(o => o.CardVoucherID).ToList().Contains(x.CardVoucherID)));
                        }
                        #endregion

                        #region 操作奖励计划库存
                        #region 新增
                        if (newlyRewardPlanList != null && newlyRewardPlanList.Count > 0)
                        {
                            #region 新增
                            foreach (var item in newlyRewardPlanList)
                            {
                                dayLimitOperatorCount += item.PerDayLimite;
                                #region 券每日限制
                                var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                                if (!Cache.PromotionCache.Instance.IsKeyExists(key: dayLimitCountKey))
                                {
                                    Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                                }
                                else
                                {
                                    bool isDelSuccess = Cache.PromotionCache.Instance.KeyDelete(key: dayLimitCountKey);
                                    if (isDelSuccess)
                                    {
                                        Cache.PromotionCache.Instance.SetAsync(dayLimitCountKey, item.PerDayLimite, ts);
                                    }
                                }
                                #endregion
                            }
                            #endregion
                        }
                        #endregion

                        #region 删除
                        if (delRewardPlanList != null && delRewardPlanList.Count > 0)
                        {
                            #region 删除
                            foreach (var item in delRewardPlanList)
                            {
                                //
                                var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                                var delDayLimitCount = Cache.PromotionCache.Instance.Get<long>(key: dayLimitCountKey);
                                dayLimitOperatorCount -= delDayLimitCount;
                                Cache.PromotionCache.Instance.KeyDelete(key: dayLimitCountKey);
                            }
                            #endregion
                        }
                        #endregion

                        #region 编辑
                        if (editRewardPlanList != null && editRewardPlanList.Count > 0)
                        {
                            foreach (var item in editRewardPlanList)
                            {
                                var currentRewardPlan = model.RewardPlanList.Find(x => x.CardVoucherID == item.CardVoucherID);
                                var oldRewardPlan = oldPromotionRewardPlanList.Find(x => x.CardVoucherID == item.CardVoucherID);
                                if (currentRewardPlan.PerDayLimite != oldRewardPlan.PerDayLimite)
                                {
                                    #region 券每日限制
                                    var dayLimitCountKey = $"YH_DayLimit_{model.MallID}_{model.ID}_{item.CardVoucherID}";
                                    var isExists = Cache.PromotionCache.Instance.IsKeyExists(key: dayLimitCountKey, value: currentRewardPlan.PerDayLimite, ts: ts);
                                    if (!isExists)
                                    {
                                        dayLimitOperatorCount = dayLimitOperatorCount + currentRewardPlan.PerDayLimite - oldRewardPlan.PerDayLimite;
                                        await Cache.PromotionCache.Instance.SetIncrementAsync(key: dayLimitCountKey, value: (currentRewardPlan.PerDayLimite - oldRewardPlan.PerDayLimite));
                                    }
                                    #endregion
                                }
                            }
                        }
                        #endregion

                        #endregion

                        #region 操作入口库存

                        var entranceKey = $"YH_Entrance_Day_{model.MallID}_{model.ID}";
                        if (dayLimitOperatorCount > 0)
                        {
                            dayLimitOperatorCount += Convert.ToInt64(dayLimitOperatorCount * 0.1);
                        }
                        var isEntranceDayExists = Cache.PromotionCache.Instance.IsKeyExists(key: entranceKey);
                        if (isEntranceDayExists)
                        {
                            if (dayLimitOperatorCount != 0)
                            {
                                await Cache.PromotionCache.Instance.SetIncrementAsync(key: entranceKey, value: dayLimitOperatorCount);
                            }
                        }
                        else
                        {
                            // 不存在 则为所有每日相加
                            if (model.RewardPlanList != null && model.RewardPlanList.Count > 0)
                            {
                                Cache.PromotionCache.Instance.IsKeyExists(key: entranceKey, value: model.RewardPlanList.Sum(o => o.PerDayLimite), ts: ts);
                            }
                        }
                        #endregion

                    }
                    #endregion

                    await promotionRepo.UpdateAsync(model.ID, model);

                    await EditLabel(actEn: model, labelItems: request.LabelItems);

                    #region 优惠接入核心资格
                    if (model.UsedForType == PromotionUsedForType.Promotion)
                    {
                        #region 如果是优惠 查看是否有优惠核心
                        if (!string.IsNullOrEmpty(model.CommpageID))
                        {
                            var setParam = new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID,
                                BaseConfigInfoID = model.CommpageID,
                                BusinessID = model.ID.ToString()
                            };
                            try
                            {
                                var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(setParam);
                                if (result.Code != 1)
                                {
                                    return Json(new { success = false, isGoToList = true, err = "设置资格型优惠失败" });
                                }
                            }
                            catch
                            {
                                return Json(new { success = false, isGoToList = true, err = "设置资格型优惠超时,请重试" });
                            }
                        }
                        #endregion
                    }
                    #endregion

                    if (orginModel.IsUseScope)
                    {
                        await UpdateScope(actID: model.ID, mallID: model.MallID);
                    }

                    flag = true;
                }

                return Json(new { success = flag, err = err,pid = model.ID });
            }
            catch (Exception ex)
            {

                return Json(new { success = flag, err = ex.Message });
            }
        }


        #endregion

        #region 优惠复制
        /// <summary>
        /// 优惠编辑
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.DiscountEdit)]
        public async Task<ActionResult> PromotionCopy(long? id,long mallID)
        {
            ViewBag.mallID = mallID;
            ViewBag.usedForType = PromotionUsedForType.Promotion;

            var couponConfig = await GetCouponConfig(mallID);
            if (couponConfig != null)
            {

                ViewBag.CouponCofnig = couponConfig.CouponSysType;
            }
            else
            {
                ViewBag.CouponCofnig = 1;  // 如果没有配置就默认用  猫酷的
            }

            var commpageUrl = $"{WebConfig.Site_Commpage}?mallID={ViewBag.mallID}&SceneID={WebConfig.Commpage_SceneID}&BusiType={WebConfig.Commpage_BusiType}";
            ViewBag.IsEffect = 0;
            if (!id.HasValue || id.Value == 0)//新增
            {
                ViewBag.isNew = 1;
            }
            else//编辑
            {
                ViewBag.isNew = 2;
                var model = await promotionRepo.GetPromotion(id.Value);

                //  model.CouponSysType =  couponConfig.CouponSysType;//2;//暂时

                if (model == null)
                {
                    Util.CommonBLL.GotoError(2);
                }
                DateTime now = DateTime.Now;
                if (now >= model.StartTime && now <= model.EndTime)
                {
                    ViewBag.IsEffect = 1;//生效
                }
                model.RewardPlanList = new List<RewardPlan>();
                model.CommpageID = "";
                ViewBag.promotion = model;

                #region 券信息
                var RewardPlanList = new List<VoucherBonusViewModel>();
                if (model != null && model.RewardPlanList != null && model.RewardPlanList.Count() > 0)
                {
                    ICouponService coupon = null;
                    if (model.CouponSysType == 2) //集团券
                    {
                        //coupon = new GroupCouponService(model.MallID, model.RewardPlanList, Identity.CMSUser.ID, Identity.CMSUser.Name);
                    }
                    else  //mall 券
                    {

                        coupon = new MallcooCouponService(model.RewardPlanList);
                    }
                    RewardPlanList = await CouponBusiness.Instance.GetCouponDetails(coupon);
                }
                ViewBag.RewardPlanList = RewardPlanList;
                #endregion
            }
            commpageUrl = commpageUrl + $"&v={Util.CommonBLL.GetLongTime()}";
            ViewBag.CommPageUrl = commpageUrl;

            ViewBag.Category = await cgRepo.GetPromotionParentCategory(mallid: mallID);

            return View();
        }
        #endregion

        #region 优惠领取记录
        [CheckPermission(PermissionList.DiscountList)]
        public ActionResult ReceiveList(long mallID, long promotionID)
        {
            ViewBag.MallID = mallID;
            ViewBag.PromotionID = promotionID;
            return View();
        }

        [CheckPermission(PermissionList.DiscountList)]
        public async Task<ActionResult> ReceiveListView(Models.PromotionReceiveModel param)
        {
            var tupleItem = await promotionUserReceiveDetailRepo.GetList(mallID: param.MallID, promotionID: param.PromotionID,
                            userName: param.UserName, userMobile: param.UserMobile, receiveStatus: param.ReceiveStatus,
                            receiveStartTime: param.StartTime, receiveEndTime: param.EndTime, pageIndex: param.PageIndex,
                             pageSize: param.PageSize);

            if (tupleItem.Item2 > 0)
            {
                var pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, (int)tupleItem.Item2, param.JsFunc + "({0})");

                ViewBag.PromotionReceiveList = tupleItem.Item1;
                ViewBag.pager = pager;
            }
            var desensitizationModel = IsHasOperatePermission();
            ViewBag.DesensitizationModelView = desensitizationModel;
            return View();

        }

        [CheckPermission(PermissionList.DiscountList)]
        public async Task<JsonResult> PromotionReceiveList(Models.PromotionReceiveModel param)
        {
            var tupleItem = await promotionUserReceiveDetailRepo.GetList(mallID: param.MallID, promotionID: param.PromotionID,
                            userName: param.UserName, userMobile: param.UserMobile, receiveStatus: param.ReceiveStatus,
                            receiveStartTime: param.StartTime, receiveEndTime: param.EndTime, pageIndex: param.PageIndex,
                             pageSize: param.PageSize);


            return Json(new { success = true, data = tupleItem.Item1 });
        }

        [CheckPermission(PermissionList.DiscountList)]
        public async Task<JsonResult> ExportReceiveList(Models.PromotionReceiveModel param)
        {
            #region 参数判断
            if (param.MallID < 1 || param.PromotionID < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            #endregion

            #region 查询是否有可导出的数据
            var isExists = await promotionUserReceiveDetailRepo.IsExists(mallID: param.MallID, promotionID: param.PromotionID,
                            userName: param.UserName, userMobile: param.UserMobile, receiveStatus: param.ReceiveStatus,
                            receiveStartTime: param.StartTime, receiveEndTime: param.EndTime);
            if (!isExists)
            {
                return Json(new { success = false, mess = "没有可以导出的数据" });
            }
            #endregion
            #region 搜集下载条件数据
            PromotionReceiveExportModel signExportModel = new PromotionReceiveExportModel()
            {
                MallID = param.MallID,
                PromotionID = param.PromotionID,
                ReceiveStartTime = param.StartTime,
                ReceiveEndTime = param.EndTime,
                UserName = param.UserName,
                UserMobile = param.UserMobile,
                ReceiveStatus = param.ReceiveStatus
            };
            var queryString = JsonConvert.SerializeObject(signExportModel);
            #endregion
            #region 每间隔5分钟可导出一次 5分钟之内不让导出
            bool flag = await exportExcelRepo.SearchByTimeSlotV2(Identity.CMSUser.ID, queryString, 5, exportExcelType: ExportExcelType.PromotionReceiveList);
            if (flag) //直接返回
            {
                return Json(new { success = true, mess = "5分钟内已下载过,请去下载中心下载" });
            }
            #endregion

            #region 若在5分钟之外则存储查询条件，待任务处理
            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = param.MallID;
            exportexcel.ExportExcelType = ExportExcelType.PromotionReceiveList;
            exportexcel.FilterExp = queryString;
            exportexcel.ExportExcelStatus = ExportExcelStatus.Queue;
            exportexcel.ExportInTime = DateTime.Now;
            exportexcel.ExportType = (int)ExportExcelType.PromotionReceiveList;
            await exportExcelRepo.InsertAsync(exportexcel);
            #endregion

            return Json(new { success = true, mess = "请等待一段时间后去下载中心下载" });
        }

        #endregion

        #endregion

        #region 积分换算比例配置

        /// <summary>
        /// 积分换算比例配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ActivityBonusScalerEdit)]
        [HttpPost]
        public async Task<ActionResult> BonusScalerEdit(long mallId, int scaler, int amount)
        {
            var flag = false;

            try
            {
                flag = await mallConfigRepo.UpdateBonusScalerV2(mallId, scaler, amount);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 活动列表
        /// <summary>
        /// 活动列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionList)]
        public async Task<ActionResult> ActivityList()
        {
            //是否启用多场次活动版本
            //ViewBag.IsEnableActV2 = CommonBLL.IsEnableActV2(Identity.MallID);
            //是否启用V1版本活动
            ViewBag.IsEnableActV1 = CommonBLL.IsEnableActV1(Identity.MallID);

            ViewBag.usedForType = PromotionUsedForType.Activity;
            ViewBag.mallID = Identity.MallID;

            var categorylist = await cgRepo.GetList(Identity.MallID, PromotionUsedForType.Activity, false);
            ViewBag.categorylist = categorylist;

            var parentCategory = await cgRepo.GetParentCategory(Identity.MallID);
            ViewBag.parentCategory = parentCategory;

            var bonusScalerTuple = await mallConfigRepo.GetBonusScalerV2(Identity.MallID);
            ViewBag.BonusScaler = bonusScalerTuple.Item1;
            ViewBag.AmountScaler = (bonusScalerTuple.Item2 * 0.01).ToString("F2");

            //权限判断(当前用户是否有权操作该商场)
            return View("MallPromList");
        }

        #endregion

        #region 根据分类获取活动名单列表
        public async Task<JsonResult> GetPromotionListByCategory(PromotionUsedForType usedForType, long categoryID, long parentCategoryID)
        {
            var PromotionList = await promotionRepo.GetPromotionListByCategory(usedForType, categoryID, parentCategoryID);
            bool hasPromotion = PromotionList != null && PromotionList.Count > 0 ? true : false;
            string promIDList = "";
            string format = "{0}<br/>";
            PromotionList.ForEach(t =>
            {
                promIDList += string.Format(format, t.ID);
            });
            return Json(new { success = true, err = "", hasPromotion = hasPromotion, promIDList = promIDList });
        }
        #endregion

        #region 修改活动适用范围 
        private async Task UpdateScope(long actID, long mallID)
        {
            try
            {
                var actEn = await promotionRepo.GetByID(id: actID);
                if (actEn != null && actEn.ID > 0)
                {
                    if (actEn.RewardPlanList != null && actEn.RewardPlanList.Count > 0)
                    {
                        // 获取券模板ID集合
                        var couponIDList = actEn.RewardPlanList.Select(o => o.CardVoucherID).ToList();
                        // 券模板ID集合分组，每组最多20
                        var couponIdGroupList = GetPromotionCouponIDList(couponIdList: couponIDList, maxLength: 20);
                        // 判断是否有券为商家核销，如果是 则范围类型改为商家并且筛选出所有的商家集合
                        var couponTuple = await ExecutePromotion(mallID: actEn.MallID, couponList: couponIdGroupList);
                        if (couponTuple.Item1.Count < 1)
                        {
                            // 若失败 怎么处理
                            var model = new ActivityCouponTask()
                            {
                                MallID = mallID,
                                ActID = actID,
                                TryCount = 0,
                                Status = PromotionTaskStatus.Queue,
                                CreateTime = DateTime.Now
                            };
                            await actCouponTaskRepo.InsertAsync(model);
                            return;
                        }
                        actEn.CouponRuleIdList = couponIDList;
                        actEn.ScopeType = couponTuple.Item2.Count > 0 ? 2 : 1;
                        actEn.PromotionCoupons = couponTuple.Item1;
                        actEn.ShopIDList = GetDistinctShopIDList(couponTuple.Item2);
                    }
                    else
                    {
                        actEn.CouponRuleIdList = new List<long>();
                        actEn.ScopeType = 1;
                        actEn.PromotionCoupons = new List<PromotionCoupon>();
                        actEn.ShopIDList = new List<long>();
                    }
                    await promotionRepo.ModifyCouponScope(actEn: actEn);
                }
            }
            catch
            {
                // 若失败 怎么处理
                var model = new ActivityCouponTask()
                {
                    MallID = mallID,
                    ActID = actID,
                    TryCount = 0,
                    Status = PromotionTaskStatus.Queue,
                    CreateTime = DateTime.Now
                };
                await actCouponTaskRepo.InsertAsync(model);
            }
        }

        private async Task<Tuple<List<PromotionCoupon>, List<long>>> ExecutePromotion(long mallID, List<List<long>> couponList)
        {
            var promotionCouponList = new List<PromotionCoupon>();
            var shopList = new List<long>();
            try
            {
                if (couponList == null || couponList.Count < 1)
                {
                    return new Tuple<List<PromotionCoupon>, List<long>>(promotionCouponList, shopList);
                }
                foreach (var couponIds in couponList)
                {
                    var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRulesAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                    {
                        MallID = mallID,
                        RuleIDList = couponIds
                    });
                    if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null && couponResult.Data.Count > 0)
                    {
                        foreach (var item in couponResult.Data)
                        {
                            promotionCouponList.Add(new PromotionCoupon()
                            {
                                IsMallCoupon = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? false : true,
                                CouponRuleID = item.RuleID,
                                ShopIDList = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            });
                            if (item.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                            {
                                shopList.AddRange(item.JoinShopList.Select(o => o.ID).ToList());
                            }
                        }
                    }
                }
            }
            catch
            {
                promotionCouponList = new List<PromotionCoupon>();
                shopList = new List<long>();
            }
            return new Tuple<List<PromotionCoupon>, List<long>>(promotionCouponList, shopList);
        }

        // 由于优惠可以设置多张，而查询最多20 所以需要判断是否需要分多次
        private List<List<long>> GetPromotionCouponIDList(List<long> couponIdList, int maxLength)
        {
            List<List<long>> list = new List<List<long>>();
            if (couponIdList.Count > maxLength)
            {
                var promotionCouponIDList = new List<long>();
                foreach (var couponId in couponIdList)
                {
                    if (promotionCouponIDList.Count == maxLength)
                    {
                        list.Add(promotionCouponIDList);
                        promotionCouponIDList = new List<long>();
                    }
                    promotionCouponIDList.Add(couponId);
                }
                if (promotionCouponIDList.Count > 0)
                {
                    list.Add(promotionCouponIDList);
                }
            }
            else
            {
                list.Add(couponIdList);
            }
            return list;
        }

        /// <summary>
        /// 去重
        /// </summary>
        /// <param name="shops"></param>
        /// <returns></returns>
        private List<long> GetDistinctShopIDList(List<long> shops)
        {
            HashSet<long> uniqueNumbers = new HashSet<long>(shops);
            // 将去重后的结果转回List
            List<long> distinctNumbers = new List<long>(uniqueNumbers);

            return distinctNumbers;
        }

        #endregion

        /// <summary>处理用户身份的取值校验和缺省保留，复用保存流程已读取的原配置。</summary>
        private string PrepareUserIdentity(ActEntity model, ActEntity original, string postData)
        {
            var json = Newtonsoft.Json.Linq.JObject.Parse(postData);
            var submitted = json.Property(nameof(ActEntity.UserIdentityList), StringComparison.OrdinalIgnoreCase) != null;
            var error = UserIdentityHelper.Prepare(model.UserIdentityList, original?.UserIdentityList,
                submitted, out var prepared);
            model.UserIdentityList = prepared;
            return error;
        }

        #region 修改标签
        private async Task EditLabel(ActEntity actEn, List<ActLabelItem> labelItems = null)
        {
            try
            {
                var actInfoEn = new ActivityInfo()
                {
                    MallID = actEn.MallID,
                    ActID = actEn.ID,
                    ActLabelList = labelItems == null ? new List<ActLabelItem>() : labelItems,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    Remark = "",
                    UpdatorID = Identity.CMSUser.ID
                };
                var actInfo = await activityInfoRepo.GetByActID(actID: actEn.ID);
                if (actInfo != null && actInfo.ID > 0)
                {
                    actInfoEn.ID = actInfo.ID;
                    await activityInfoRepo.ModifyActInfo(actInfoEn);
                }
                else
                {
                    await activityInfoRepo.InsertAsync(actInfoEn);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 报名字段配置
        /// <summary>
        /// <summary>
        /// 报名字段配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignFieldList)]
        public ActionResult PromotionSignFieldList(long? mallID)
        {
            ViewBag.mallID = mallID;
            if (!mallID.HasValue)
                return View("SignFieldList");
            return View();
        }

        /// <summary>
        /// 报名字段配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignFieldList)]
        public async Task<ActionResult> PromotionSignFieldListView(long? mallID, string desc, Status? status, int? fieldSource, string jsFunc, string sf, string sd, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.mallID = mallID;
            if (string.IsNullOrEmpty(sf))
            {
                sf = "";
            }
            if (string.IsNullOrEmpty(sd))
            {
                sd = "";
            }
            var tuple = await promotionSignFieldRepo.GetListAsync(mallID, desc, status, fieldSource, sf, sd, pageIndex, pageSize);

            ViewBag.PromotionSignFieldList = tuple.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.SortField = sf;
            ViewBag.SortDirection = string.IsNullOrWhiteSpace(sd) ? "desc" : sd;

            if (tuple.Item1 != null && tuple.Item1.Any())
            {
                var pids = tuple.Item1.Where(x => x.RefID > 0).Select(x => x.RefID).ToList();
                var basicEntityList = await basicDictRepo.GetListByPIds(pids);
                ViewBag.basicEntityList = basicEntityList;
            }
            if (!mallID.HasValue)
                return View("SignFieldListView");
            //权限判断(当前用户是否有权操作该商场)
            return View();
        }


        /// <summary>
        /// 编辑获取数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignFieldList)]
        public async Task<ActionResult> PromotionSignFieldGetData(long id)
        {
            //var optionList = new List<BasicDict>() { new BasicDict { ID = 1, Name = "a" }, new BasicDict { ID = 3, Name = "b" }, new BasicDict { ID = 4, Name = "d" }, new BasicDict { ID = 0, Name = "e" }, };
            //var basicEntityList = new List<BasicDict>() { new BasicDict { ID = 1, Name = "a1" }, new BasicDict { ID = 2, Name = "b" }, new BasicDict { ID = 3, Name = "c" }, new BasicDict { ID = 4, Name = "d" }, };
            //var insList = optionList.Where(x => x.ID == 0).ToList(); //新增
            //var updList = optionList.Where(x => basicEntityList.Exists(y => x.ID == y.ID)); //更新
            //var delList = basicEntityList.Where(x => !optionList.Exists(y => x.ID == y.ID)); //删除

            var entity = await promotionSignFieldRepo.GetAsync(id);
            List<BasicDict> basicEntityList = null;
            if (entity != null && entity.RefID > 0)
            {
                basicEntityList = await basicDictRepo.GetListByPId(entity.RefID);
            }
            return Json(new { data = entity, dictdata = basicEntityList });
            //return JsonResult(new { data = entity, dictdata = basicEntityList, i = JsonConvert.SerializeObject(insList.Select(x => x.ID)), u = JsonConvert.SerializeObject(updList.Select(x => x.ID)), d = JsonConvert.SerializeObject(delList.Select(x => x.ID)) });
        }

        /// <summary>
        /// 报名字段配置保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignFieldList)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> PromotionSignFieldDoEdit(string formData, string fieldOptionData, int exe = 0)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<PromotionSignField>(formData, settings);

                    //exe != 0 重复也会添加
                    if (exe == 0 && await promotionSignFieldRepo.CheckExists(model.MallID, model.Desc, model.ID))
                        return Json(new { success = false, err = "IsExists" });

                    if (model.ID > 0)//编辑
                    {
                        var entity = await promotionSignFieldRepo.GetAsync(model.ID);
                        entity.Desc = model.Desc;
                        //entity.Type = model.Type;
                        //entity.Icon = model.Icon;
                        entity.PlaceHolder = model.PlaceHolder;
                        entity.MinLength = model.MinLength;
                        entity.MaxLength = model.MaxLength;
                        entity.Rank = model.Rank;
                        entity.IsChecked = model.IsChecked;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        entity.UpdateTime = DateTime.Now;
                        await promotionSignFieldRepo.UpdateOneAsync(x => x.ID == entity.ID, entity);

                        if (!string.IsNullOrEmpty(fieldOptionData))
                        {
                            List<BasicDict> basicEntityList = null;
                            if (entity.RefID > 0)
                            {
                                basicEntityList = await basicDictRepo.GetListByPId(entity.RefID);
                            }
                            if (basicEntityList == null || basicEntityList.Count == 0)
                            {
                                return Json(new { success = false, err = "保存失败，请添加选项" });
                            }
                            var optionList = JsonConvert.DeserializeObject<List<BasicDict>>(fieldOptionData);

                            var insList = optionList.Where(x => x.ID == 0).ToList(); //新增
                            var delList = basicEntityList.Where(x => !optionList.Exists(y => x.ID == y.ID)).ToList(); //删除

                            var max = await basicDictRepo.GetMaxByParentID(entity.RefID);
                            int i = 0;
                            foreach (var item in insList)
                            {
                                item.Code = max == null ? i.ToString() : (int.Parse(max.Code) + i + 1).ToString();
                                item.ParentID = entity.RefID;
                                await basicDictRepo.InsertAsync(item);
                                i++;
                            }
                            foreach (var item in delList)
                            {
                                item.Status = Status.Deleted;
                                item.UpdatorID = Identity.CMSUser.ID;
                                item.Updator = Identity.CMSUser.Name;
                                item.UpdateTime = DateTime.Now;
                                await basicDictRepo.UpdateOneAsync(x => x.ID == item.ID, item);
                            }
                        }
                    }
                    else//新增
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        await promotionSignFieldRepo.InsertAsync(model);

                        if (!string.IsNullOrEmpty(fieldOptionData))
                        {
                            var optionList = JsonConvert.DeserializeObject<List<BasicDict>>(fieldOptionData);
                            //新增选项
                            var basicDictModel = new BasicDict();
                            basicDictModel.MallID = model.MallID;
                            basicDictModel.Name = model.Desc;

                            var pmax = await basicDictRepo.GetMaxByParentID(0);
                            basicDictModel.Code = pmax == null ? "0" : (int.Parse(pmax.Code) + 1).ToString();
                            await basicDictRepo.InsertAsync(basicDictModel);
                            //新增选项值
                            var max = await basicDictRepo.GetMaxByParentID(basicDictModel.ID);
                            int i = 0;
                            foreach (var item in optionList)
                            {
                                var basicDictItemModel = new BasicDict();
                                basicDictItemModel.MallID = model.MallID;
                                basicDictItemModel.Name = item.Name;
                                basicDictItemModel.ParentID = basicDictModel.ID;

                                basicDictItemModel.Code = max == null ? i.ToString() : (int.Parse(max.Code) + i + 1).ToString();
                                //basicDictItemModel.Code = max == null ? "0" : (int.Parse(max.Code) +i).ToString();
                                await basicDictRepo.InsertAsync(basicDictItemModel);
                                i++;
                            }
                            //更新关联id
                            model.RefID = basicDictModel.ID;
                            await promotionSignFieldRepo.UpdateOneAsync(x => x.ID == model.ID, model);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionSignFieldList)]
        public async Task<ActionResult> PromotionSignFieldChangeStatus(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await promotionSignFieldRepo.ChangeStatusAsync(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 添加模板字段

        /// <summary>
        /// 获取报名表单数据(预置字段)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> GetWriteRIIInfoPreset()
        {
            var fieldList = await promotionSignFieldRepo.GetAllPreset();

            return Json(new { d = fieldList });
        }

        /// <summary>
        /// 新增报名表单数据(预置字段)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> AddWriteRIIInfoPreset(long mallID, List<long> fidList)
        {
            var fieldList = await promotionSignFieldRepo.GetList(fidList);
            foreach (var field in fieldList)
            {
                field.FieldSource = 2;//自定义
                field.MallID = mallID;
                field.Rank = 0;
                field.CreateTime = DateTime.Now;
                field.CreatorID = Identity.CMSUser.ID;
                field.Creator = Identity.CMSUser.Name;
                field.UpdateTime = DateTime.Now;
                field.UpdatorID = Identity.CMSUser.ID;
                field.Updator = Identity.CMSUser.Name;

                //如果字段包含选项，新增选项
                if (field.RefID > 0)
                {
                    var optionList = await basicDictRepo.GetListByPId(field.RefID);

                    //新增选项
                    var pmax = await basicDictRepo.GetMaxByParentID(0);
                    var basicDictModel = new BasicDict();
                    basicDictModel.MallID = field.MallID;
                    basicDictModel.Name = field.Desc;
                    basicDictModel.Code = pmax == null ? "0" : (int.Parse(pmax.Code) + 1).ToString();
                    await basicDictRepo.InsertAsync(basicDictModel);

                    //新增选项值
                    int i = 0;
                    var max = await basicDictRepo.GetMaxByParentID(basicDictModel.ID);
                    foreach (var item in optionList)
                    {
                        var basicDictItemModel = new BasicDict();
                        basicDictItemModel.MallID = field.MallID;
                        basicDictItemModel.Name = item.Name;
                        basicDictItemModel.ParentID = basicDictModel.ID;

                        basicDictItemModel.Code = max == null ? i.ToString() : (int.Parse(max.Code) + i + 1).ToString();
                        await basicDictRepo.InsertAsync(basicDictItemModel);
                        i++;
                    }

                    //关联id
                    field.RefID = basicDictModel.ID;
                }
                //新增字段
                await promotionSignFieldRepo.InsertAsync(field);
            }

            return Json(new { success = true, err = "操作成功！" });
        }

        #endregion

        #region 通过商场ID获取会员卡

        /// <summary>
        /// 通过商场ID获取会员卡等级
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetMemberCard(long mallID)
        {
            if (mallID > 0)
            {
                bool isHasVip = false;
                string vipName = "";
                List<CardLevel> cardLevels = new List<CardLevel>();
                var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
                {
                    MallID = mallID
                });
                if (vipResponse.Code == 1)
                {
                    isHasVip = vipResponse.Data.IsGranted;
                    vipName = vipResponse.Data.Name;
                    cardLevels = vipResponse.Data.CardLevelList;
                    if (cardLevels != null && cardLevels.Count > 0)
                    {
                        cardLevels.ForEach(it => {
                            it.CardLevelName = it.CardLevelName + "(" + vipName + ")";
                        });
                    }
                }


                var req = new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = mallID
                };
                var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(req);
                if (res != null && res.Code == 1 && res.Data != null)
                {
                    //正常情况赋值
                    return Json(new { success = true, data = res.Data.OrderBy(o => o.CardLevel), isHasVip = isHasVip, vipName = vipName, cardLevels = cardLevels });//按卡等级排序
                }
                return Json(new { success = false, err = res.Message });
                //}
            }
            else
            {
                return Json(new { success = false, err = "商场ID错误" });
            }
        }

        #endregion

        #region 通过活动ID获取活动信息

        /// <summary>
        /// 通过活动ID获取活动信息
        /// </summary>
        /// <param name="Id">活动ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetById(long Id)
        {
            var ReturnData = Json(new { success = false, data = "提交数据异常" });

            if (Id > 0)
            {
                var model = await promotionRepo.GetAsync(Id);
                ReturnData = Json(new { success = true, data = model });
            }

            return ReturnData;
        }

       /// <summary>
       /// 获取优惠信息
       /// </summary>
       /// <param name="Id">优惠ID</param>
       /// <param name="mallID">商场ID</param>
       /// <param name="userForType">类型【1、活动；2、优惠；】</param>
       /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetByIdAndType(long id,long mallID, int userForType)
        {
            var ReturnData = Json(new { success = false, data = "提交数据异常" });

            if (id > 0)
            {
                var picUrl = "";
                var model = await promotionRepo.GetAsync(id);
                if((int)model.UsedForType != userForType)
                {
                    return Json(new { success = false, data = "规则不匹配" });
                }
                try
                {
                    if (mallID != model.MallID)
                    {
                        return Json(new { success = false, err = "商场号与活动优惠不匹配" });
                    }
                    if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                    {
                        if (!Identity.CMSUser.MallIDList.Contains(model.MallID))
                        {
                            return Json(new { success = false, err = "账号与活动优惠不匹配" });
                        }
                    }
                }
                catch
                {

                }
                if(model!=null && model.ID > 0)
                {
                    picUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(model.Photo, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                }
                List<PromotionSession> sessions = new List<PromotionSession>();
                List<ActivityCycleSession> cycleSessions = new List<ActivityCycleSession>();
                var activityInfos = await activityInfoRepo.GetByActID(model.ID);
                if (model.UsedForType== PromotionUsedForType.Activity)
                {
                    sessions = await promotionSessionRepo.GetActNormalSessionList(model.ID, model.MallID);
                    cycleSessions = await activityCycleSessionRepo.GetSessionListByActivityID(model.MallID, model.ID);
                }

                ReturnData = Json(new { success = true, data = model,picUrl=picUrl,sessions= sessions,cyclesessions= cycleSessions,labels = activityInfos });
            }

            return ReturnData;
        }

        #endregion

        #region 报名表单设置
        /// <summary>
        /// 获取报名表单数据
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit)]
        public async Task<ActionResult> GetWriteRIIInfo(long mallID)
        {
            var fieldList = await promotionSignFieldRepo.GetList(mallID);

            return Json(new { d = fieldList });
        }
        #endregion



        public async Task<JsonResult> GetPromotionCategoryBySubID(long mallid, long categoryID, PromotionUsedForType usedForType)
        {
            List<object> dataList = new List<object>();
            var categorylist = await cgRepo.GetList(mallid, usedForType, false);
            if (categorylist != null && categorylist.Count > 0)
            {
                var list = categorylist.Where(x => x.ParentID == categoryID).ToList();
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        dataList.Add(new
                        {
                            ID = item.ID,
                            Name = item.Name
                        });
                    }
                }
            }
            return Json(new { list = dataList });
        }

        /// <summary>
        /// 如何使用入场券
        /// </summary>
        /// <returns></returns>
        public ActionResult ActivityInfo()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }


        #region 活动启用
        /// <summary>
        /// 修改为启用状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit, PermissionList.DiscountEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeEnabledStatus(long id, long mallID)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await promotionRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();
                    try
                    {
                        if (mallID != model.MallID)
                        {
                            return Json(new { success = flag, err = "商场号与活动优惠不匹配" });
                        }
                        if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                        {
                            if (!Identity.CMSUser.MallIDList.Contains(model.MallID))
                            {
                                return Json(new { success = flag, err = "账号与活动优惠不匹配" });
                            }
                        }
                    }
                    catch
                    {

                    }
                    model.Status = Mc.Mall.Enum.Status.Normal;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    #region 增加判断 如果是需要报名的活动 启用时判断活动中的券数据有没有
                    if (model.IsNeedSign && model.UsedForType == PromotionUsedForType.Activity && model.Version >= 2)
                    {
                        if (model.RewardPlanList == null || model.RewardPlanList.Count < 1)
                        {
                            return Json(new { success = false, err = "入场券设置异常,请检查券设置" });
                        }
                    }
                    if (model.UsedForType == PromotionUsedForType.Activity && model.IsNeedSign)
                    {
                        if (model.SessionType == PromotionSessionType.Multi && model.MultiSessionType != 1)
                        {
                            await promotionSessionRepo.ResetPreDelForEdit(model.ID);
                            await promotionSessionRepo.ResetPreEdit(model.ID);
                            await promotionRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                            flag = true;
                            return Json(new { success = flag });
                        }
                    }
                    #endregion
                    #region 如果是活动 且是多场次的循环周期 
                    if (model.UsedForType == PromotionUsedForType.Activity && model.IsNeedSign && model.IsMultiSession &&
                        model.SessionType == PromotionSessionType.Multi && model.MultiSessionType == 1)
                    {
                        if(model.Version >= 2)
                        {
                            if (model.RewardPlanList == null || model.RewardPlanList.Count < 1)
                            {
                                return Json(new { success = false, err = "入场券设置异常,请检查券设置" });
                            }
                        }
                        await ActivityCycleBusiness.OperateSessionV2(activityEn: model, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
                        try
                        {
                            var sessionCacheList = await ActivityCycleBusiness.GetRedisSessionList(activityEn: model);
                            if (sessionCacheList != null && sessionCacheList.Count > 0)
                            {
                                TimeSpan ts = DateTime.Now.Date.AddDays(1).AddSeconds(-1) - DateTime.Now;
                                foreach (var sessionEn in sessionCacheList)
                                {
                                    string session_Key = string.Format("HD_{0}_{1}", sessionEn.PromotionID, sessionEn.ID);
                                    Cache.PromotionCache.Instance.SetAsync(session_Key, sessionEn.RemainCount, ts);
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                    #endregion

                    await promotionRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                    return Json(new { success = flag,mess = model.Name });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 活动禁用
        /// <summary>
        /// 修改为禁用状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit, PermissionList.DiscountEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeDisabledStatus(long id, long mallID)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await promotionRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();
                    if (mallID != model.MallID)
                    {
                        return Json(new { success = flag, err = "商场与活动优惠所属不匹配" });
                    }
                    try
                    {
                        if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                        {
                            if (!Identity.CMSUser.MallIDList.Contains(model.MallID))
                            {
                                return Json(new { success = flag, err = "账号与活动优惠不匹配" });
                            }
                        }
                    }
                    catch
                    {

                    }

                    model.Status = Mc.Mall.Enum.Status.Freezed;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await promotionRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                    return Json(new { success = flag,mess=model.Name });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        /// <summary>
        /// 修改权重
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PromotionEdit, PermissionList.DiscountEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeRank(long id, int rank)
        {
            var flag = false;
            var mess = "";

            try
            {
                var promotion = await promotionRepo.GetAsync(t => t.ID == id);

                if (promotion != null)
                {
                    mess = promotion.Name;
                    var oldomcc = promotion.ToBsonDocument();
                    promotion.Rank = rank;
                    promotion.UpdateTime = DateTime.Now;
                    promotion.Updator = Identity.CMSUser.Name;
                    promotion.UpdatorID = Identity.CMSUser.ID;
                    await promotionRepo.UpdateAsync(x => x.ID == id, promotion, oldomcc);

                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag,mess = mess });
        }

        #region 获取券
        private async Task<Coupon.API.ContractModel.DTO.V1.CouponConfigModel> GetCouponConfig(long mallId)
        {
            var parm = new Mc.Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam();
            parm.mallID = mallId;

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(parm);
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }
        #endregion

        #region 获取天数
        private long GetTimeLong()
        {
            return Convert.ToInt64(Math.Floor(DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalDays) + 1);
        }
        #endregion
    }
    

    public class JSTreeNode
    {
        public string id;
        public string text;
        public string url;
        public string icon;

        public List<JSTreeNode> children;
    }

}

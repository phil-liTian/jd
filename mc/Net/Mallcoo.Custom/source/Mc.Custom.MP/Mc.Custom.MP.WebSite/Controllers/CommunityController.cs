using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.ClientApp.Service.ContractModel.IFS;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum;
using Mc.Custom.Enum.Community;
using Mc.Custom.Enum.Lease;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Community;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CommunityController : BaseController<CommunityBusiness>
    {

        /// <summary>
        /// 圈子列表
        /// </summary>
        /// <returns></returns>
        public ActionResult CircleList(long mallid)
        {
            return View();
        }
        /// <summary>
        /// 获取圈子数据列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageIndex">索引</param>
        /// <param name="pageSize">页大小</param>
        /// <param name="circleName">圈子名称</param>
        /// <param name="jsFunc">js函数</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CircleList)]
        public async Task<ActionResult> CircleListView(long mallID, int pageIndex = 1, int pageSize = 10, string circleName = "", string jsFunc = "", LeaseItemListSortType sortType = LeaseItemListSortType.DateDesc)
        {
            var tuple = await baseBusiness.GetCircleListAsync(mallId: mallID, pageIndex: pageIndex, pageSize: pageSize, sortType, circleName);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.sortType = (int)sortType;
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }

        [CheckPermission(PermissionList.CircleEdit)]
        public async Task<ActionResult> CircleEdit(long mallId, long id = 0)
        {
            if (id == 0)
            {
                return View(new Circle());
            }
            ViewBag.mallID = mallId;
            var circle = await baseBusiness.GetCircleAsync(mallId: mallId, id: id);
            if (circle == null)
            {
                return View(new Circle());
            }
            else if (circle.Status == OnLineStatus.OnLine)
            {

                return View("CircleEditV2", circle);
            }
            return View(circle);

        }

        /// <summary>
        /// 圈子数据提交
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SaveCircle(Circle circle)
        {
            if (circle == null)
            {
                return Json("本次提交没有任何数据");
            }
            var result = new Tuple<bool, string>(true, "");
            if (circle.ID > 0)
            {
                result = await baseBusiness.UpdateCircleAsync(circle);
            }
            else {
                result = await baseBusiness.InsertCircleAsync(circle);
            }
            return Json(new { resulMsg = result.Item2 });
        }
        /// <summary>
        /// 圈子数据基本数据提交（不包括券）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UpdateBaseCircle(Circle circle)
        {
            if (circle == null)
            {
                return Json("本次提交没有任何数据");
            }
            var result = new Tuple<bool, string>(true, "");
            if (circle.ID > 0)
            {
                result = await baseBusiness.UpdateCircleV2Async(circle);
            }
            else
            {
                return Json("编辑失败");
            }
            return Json(new { resulMsg = result.Item2 });
        }

        /// <summary>
        /// 删除圈子关联券
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DeleteCoupon(Circle circle,long putid)
        {
            if (circle == null)
            {
                return Json(new { resulMsg = "本次没有任何数据需要删除" });
            }
            var massage = await baseBusiness.DeleteCouponList(circle, putid);
            return Json(new { resulMsg = massage });
        }
        /// <summary>
        /// 更新圈子状态（上下线删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">1：上线 0：下线  -1：删除</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ChangeCircleStatus(long id, int status) 
        {
            var result = await baseBusiness.ChangeCircleStatus(id, status);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 删除圈子
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UpdateCircle(long id)
        {
            var circle = await baseBusiness.GetOneCircleAsync(id);
            if (circle == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            await baseBusiness.UpdateCircleStatusAsync(circle);
            return JsonResult(new { success = true });
        }


        /// <summary>
        /// 话题列表
        /// </summary>
        /// <returns></returns>
        public ActionResult TopicList(long mallid)
        {
            return View();
        }
        /// <summary>
        /// 获取话题数据列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageIndex">索引</param>
        /// <param name="pageSize">页大小</param>
        /// <param name="topicName">话题名称</param>
        /// <param name="jsFunc">js函数</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TopicList)]
        public async Task<ActionResult> TopicListView(long mallID, int pageIndex = 1, int pageSize = 10, string topicName = "", string jsFunc = "", LeaseItemListSortType sortType = LeaseItemListSortType.DateDesc)
        {
            var tuple = await baseBusiness.GetTopicListAsync(mallId: mallID, pageIndex: pageIndex, pageSize: pageSize, sortType, topicName);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.sortType = (int)sortType;
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }


        /// <summary>
        /// 获取话题数据列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageIndex">索引</param>
        /// <param name="pageSize">页大小</param>
        /// <param name="topicName">话题名称</param>
        /// <param name="jsFunc">js函数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetTopicList(long mallID, int pageIndex = 1, int pageSize = 10, string topicName = "", string jsFunc = "", LeaseItemListSortType sortType = LeaseItemListSortType.DateDesc)
        {
            var tuple = await baseBusiness.GetTopicListAsync(mallId: mallID, pageIndex: pageIndex, pageSize: pageSize, sortType, topicName);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return Json(new { data = tuple.Item1, pager = pager }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 话题数据提交
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SaveTopic(Topic topic)
        {
            if (topic == null)
            {
                return Json("本次提交没有任何数据");
            }
            await baseBusiness.SaveTopicAsync(topic);
            return Json(new { status = true });
        }

        [CheckPermission(PermissionList.TopicEdit)]
        public async Task<ActionResult> TopicEdit(long mallId, long id = 0)
        {
            if (id == 0 ) 
            {
                var model = new Topic();
                return View(model);
            }
            var topic = await baseBusiness.GetTopicListAsync(mallId: mallId, id: id);
            if (topic == null)
            {
                topic = new Topic();
            }
            ViewBag.mallID = mallId;
            return View(topic);

        }
        /// <summary>
        /// 更新话题状态（上下线删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">1：上线 0：下线  -1：删除</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ChangeTopicStatus(long id, int status)
        {
            var result = await baseBusiness.ChangeTopicStatus(id, status);
            return JsonResult(new { success = result.Item1, message = result.Item2});
        }
        /// <summary>
        ///删除话题（旧方法，只支持删除）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UpdateTopic(long id)
        {
            var topic = await baseBusiness.GetOnTopicAsync(id);
            if (topic == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            var result = baseBusiness.UpdateTopicStatusAsync(topic);
            return JsonResult(new { success = true });
        }

        public async Task<ActionResult> CommunityContentList(long mallId)
        {
            var extConfig = await baseBusiness.GetExtentionConfigByMallID(mallId);
            ViewBag.extConfig = extConfig;
            ViewBag.mallID = mallId;
            var config = await baseBusiness.GetConfigByMallID(mallId);
            if (config == null)
            {

                config = new CommunityConfig()
                {
                    MallID = mallId
                };
            }
            ViewBag.config = config;
            return View();
        }

        /// <summary>
        /// 获取发布内容数据列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageIndex">索引</param>
        /// <param name="pageSize">页大小</param>
        /// <param name="topicName">话题名称</param>
        /// <param name="jsFunc">js函数</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityContentList)]
        public async Task<ActionResult> CommunityContentListView(long mallID, int pageIndex = 1, int pageSize = 10, string contentName = "", string jsFunc = "", string sortType ="",string sortName="", string mobile = "", string circleName = "", string topicName = "", AuditStatus? auditStatus=null)
        {
            var tuple = await baseBusiness.GetContentListAsync(mallID, pageIndex: pageIndex, pageSize: pageSize, sortType, sortName, contentName, mobile, circleName, topicName, auditStatus);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.sortName = sortName;
            ViewBag.sortType = sortType;
            ViewBag.pager = pager;
            string SiteDomain_CustomM = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_CustomM"];
            ViewBag.url = $"{SiteDomain_CustomM}{{0}}/topic/aha?ID={{1}}";
            var extConfig = await baseBusiness.GetExtentionConfigByMallID(mallID);
            ViewBag.extConfig = extConfig;
            var config = await baseBusiness.GetConfigByMallID(mallID);
            if (config == null)
            {

                config = new CommunityConfig()
                {
                    MallID = mallID
                };
            }
            ViewBag.config = config;
            return View(tuple.Item1);
        }
        #region 社群配置
        /// <summary>
        /// 社群配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityConfig)]
        public async Task<ActionResult> Config(long mallID = 10296)
        {
            var extConfig = await baseBusiness.GetExtentionConfigByMallID(mallID);
            var config = await baseBusiness.GetConfigByMallID(mallID);
            if (config == null)
            {

                config = new CommunityConfig()
                {
                    MallID = mallID
                };
            }
            ViewBag.extConfig = extConfig;
            return View(config);
        }
        /// <summary>
        /// 编辑配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.CommunityConfig)]
        public async Task<ActionResult> EditConfig(CommunityConfig config)
        {
            
            var result=await baseBusiness.UpdateCommunityConfig(config);
            return JsonResult(new { success = result.Item1, message=result.Item2 });
        }
        /// <summary>
        ///选择话题
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult SelectTopic(long? mallID)
        {
            return View();
        }
        #endregion
        /// <summary>
        /// 编辑内容列表的权重
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">记录ID</param>
        /// <param name="rank">权重</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UpdateRankCount(long mallID, long id, long rank)
        {
            var result = await baseBusiness.UpdateRankAsync(mallID, id, rank);
            return Json(new { success = result });
        }

        public async Task<JsonResult> UpdateContent(long mallID, long id, CommunityContentStatus status)
        {
            var result = await baseBusiness.UpdateContenStatusAsync(mallID, id, status);
            return Json(new { success = result });
        }
        public async Task<JsonResult> DeleteContent(long mallID, long id)
        {
            var result = await baseBusiness.DeleteContentAsync(mallID, id);
            return Json(new { success = result });
        }

        public async Task<ActionResult> ContentCommentList(long mallID,long communityContentID,long groupID = 6,long? status=null)
        {
            ViewBag.mallID = mallID;
            ViewBag.communityContentID = communityContentID;
            var config = await baseBusiness.GetConfigByMallID(mallID);
            if (config == null)
            {

                config = new CommunityConfig()
                {
                    MallID = mallID
                };
            }
            ViewBag.config = config;
            ViewBag.status = status;
            return View();
        }

        /// <summary>
        /// 获取评论内容数据列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageIndex">索引</param>
        /// <param name="pageSize">页大小</param>
        /// <param name="topicName">话题名称</param>
        /// <param name="jsFunc">js函数</param>
        /// <returns></returns>
        public async Task<ActionResult> ContentCommentListView(long mallID, long communityContentID, int pageIndex = 1, int pageSize = 10, string nickName = "", string jsFunc = "", LeaseItemListSortType sortType = LeaseItemListSortType.DateDesc, AuditStatus? auditStatus = null)
        {
            var tuple = await baseBusiness.GetContentCommentListAsync(mallID, communityContentID, nickName , pageIndex: pageIndex, pageSize: pageSize, sortType, auditStatus);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.sortType = (int)sortType;
            ViewBag.pager = pager;
            var extConfig = await baseBusiness.GetExtentionConfigByMallID(mallID);
            ViewBag.extConfig = extConfig;
            var config = await baseBusiness.GetConfigByMallID(mallID);
            if (config == null)
            {

                config = new CommunityConfig()
                {
                    MallID = mallID
                };
            }
            ViewBag.config = config;
            return View(tuple.Item1);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteCommentItem(long mallid,long id,int commentIndex)
        {
            var result = await baseBusiness.DeleteCommentItem(mallid, id,commentIndex);
            return Json(new { success = result });
        }

        [HttpPost]
        public async Task<JsonResult> DeleteCommentContent(long mallid, long id)
        {
            var result = await baseBusiness.DeleteCommentContent(mallid, id);
            return Json(new { success = result });
        }

        /// <summary>
        /// 获取团购信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> GetTopicListByIds(long mallid,List<long> idList)
        {
            var topicRes = await baseBusiness.GetTopicListByIds(mallid,idList);
            return Json(new { success = true, data = JsonConvert.SerializeObject(topicRes) });
        }
        /// <summary>
        /// 查看评论回复
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ReplyCommentList(long mallid,long id) 
        {
            var content = await baseBusiness.GetCommunityByID(mallid, id);
            return View(content);
        }

        /// <summary>
        /// 内容导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="contentName"></param>
        /// <param name="sortType"></param>
        /// <param name="sortName"></param>
        /// <param name="mobile"></param>
        /// <param name="circleName"></param>
        /// <param name="topicName"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityContentExport)]

        public async Task<ActionResult> CommunityContentExport(long mallID, string contentName = "", string sortType = "", string sortName = "", string mobile = "", string circleName = "", string topicName = "") 
        {
            var tuple = await baseBusiness.GetContentListAsync(mallID, 0,0, sortType, sortName, contentName, mobile, circleName, topicName);
            try
            {
                using (var stream = ExportUtil.Export(tuple.Item1.Select(item => new CommunityContentModel()
                {
                    ID = item.ID,
                    Content = item.Content,
                    NickName = item.NickName,
                    Mobile = item.Mobile,
                    CommentCount = item.CommentCount,
                    LikeCount=item.LikeCount,
                    CircleName=item.CircleName,
                    TopicName=item.TopicName,
                    Rank=item.Rank,
                    CreateTime=item.CreateTime,
                    CardNo = item.CardNo,
                    Status= item.Status== CommunityContentStatus.AdminDel?"已删除": item.Status == CommunityContentStatus.UserDel?"用户删除":item.Status == CommunityContentStatus.Hide?"已隐藏": item.Status == CommunityContentStatus.Show?"显示":"草稿"
                }).ToList()))
                {
                    var fileName = string.Format("社群内容{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                   return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }
        /// <summary>
        /// 圈子用户列表
        /// </summary>
        /// <param name="circleID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CircleUserExport)]
        public ActionResult CircleUserList(long mallID, long circleID) 
        {
            ViewBag.circleID = circleID;
            return View();
        }
        /// <summary>
        /// 圈子用户
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CircleUserExport)]
        public async Task<ActionResult> CircleUserListView(long mallID, long circleID,int pageIndex = 1, int pageSize = 10, string jsFunc = "")
        {
            var tuple = await baseBusiness.CircleUserList(mallID, circleID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }
        /// <summary>
        ///导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CircleUserExport)]
        public async Task<ActionResult> CircleUserExport(long mallID, long circleID) 
        {
            var circle = await baseBusiness.GetCircleAsync(mallID, circleID);
            if (circle==null) {
                circle = new Circle();
            }
            var tuple = await baseBusiness.CircleUserList(mallID, circleID, 0, 0);
            try
            {
                using (var stream = ExportUtil.Export(tuple.Item1.Select(item => new CircleUserModel()
                {
                    CircleID = item.CircleID,
                    CircleName = item.CircleName,
                    NickName=item.NickName,
                    Mobile=item.Mobile,
                    CardNo = item.CardNo,

                }).ToList()))
                {
                    var fileName = string.Format("圈内用户_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"), circleID);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }
        #region 贴纸设置
        /// <summary>
        /// 贴纸视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityConfig)]
        public async Task<ActionResult> CommunityWatermarkListView(long mallid, int pageIndex = 1, int pageSize = 10, string jsFunc = "") 
        {
            var tuple = await baseBusiness.GetWatermarkList(mallid, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }
        /// <summary>
        ///插入贴纸
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> InsertWatermark(CommunityWatermark model)
        {
            await baseBusiness.InsertWatermark(model);
            return Json(new { IsSuccess = true, err ="" });
        }
        /// <summary>
        /// 删除图标
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DeleteWatermark(long mallid,long id)
        {
            var result=await baseBusiness.DeleteWatermark(mallid,id);
            return Json(new { IsSuccess = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 变更贴纸权重
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ChangeWatermarkRank(long mallid,long id,long rank) {
            var result = await baseBusiness.ChangeWatermarkRank(mallid, id,rank);
            return Json(new { IsSuccess = result.Item1, err = result.Item2 });
        }
        #endregion

        #region 主理人管理&用户管理
        /// <summary>
        /// 主理人列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityOwner)]
        public async Task<ActionResult> CommunityOwnerList() 
        {
            return View();
        }
        /// <summary>
        /// 主理人列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityOwner)]
        public async Task<ActionResult> CommunityOwnerListView(long mallid, UserStatus? status, string mobile,string jsFunc, int pageSize=10, int pageIndex=1) 
        {
            var tuple = await baseBusiness.GetOwnerList(mallid, status, mobile,  pageSize, pageIndex);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }
        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="status">-1：删除;0:禁用;1:启动</param>
        /// <returns></returns>
        public async Task<ActionResult> UpdateOwnerStatus(long mallid, long id, int status)
        {
            var result =await baseBusiness.UpdateOwnerStatus(mallid, id, status);
            return Json(new { IsSuccess = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 添加主理人
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> InsertOwner(long mallid, string mobile) 
        {
            var result = await baseBusiness.InsertOwner(mallid, mobile);
            return Json(new { IsSuccess = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 用户列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityUser)]
        public async Task<ActionResult> CommunityUserList(long mallid)
        {
            ViewBag.topics = await baseBusiness.GetSelectTopics(mallid);
            ViewBag.circles = await baseBusiness.GetSelectCircle(mallid);
            return View();
        }

        /// <summary>
        /// 用户列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CommunityUser)]
        public async Task<ActionResult> CommunityUserListView(long mallid, string mobile, long? circleId, long? topicId, UserStatus? status, string jsFunc, int pageSize=10, int pageIndex=1)
        {
            var tuple = await baseBusiness.GetUserList(mallid, mobile, circleId, topicId,status, pageSize, pageIndex);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }

        /// <summary>
        /// 更改用户状态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="status">-1：删除;0:禁用;1:启动</param>
        /// <returns></returns>
        public async Task<ActionResult> UpdateUserStatus(long mallid, long id, int status)
        {
            var result = await baseBusiness.UpdateUserStatus(mallid, id, status);
            return Json(new { IsSuccess = result.Item1, err = result.Item2 });
        }
        #endregion

        #region 研发配置
        /// <summary>
        /// 社群研发配置
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ExtentionConfigEdit(long MallID) 
        {
            return View(await baseBusiness.GetExtentionConfigByMallID(MallID));
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> UpdateExtentionConfig(CommunityExtentionConfig config)
        {
            var result = await baseBusiness.UpdateExtentionConfig(config);
            return Json(new { success = result.Item1, msg = result.Item2 }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region 审核
        /// <summary>
        /// 审核内容
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> AuditContent(long mallId, long id, AuditStatus status, string remarks)
        {
            var result = await baseBusiness.auditContent(mallId, id, status, remarks);
            return Json(new { IsSuccess = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 审核评论
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> AuditComment(long mallId, long id, AuditStatus status, string remarks)
        {
            var result = await baseBusiness.auditComment(mallId, id, status, remarks);
            return Json(new { IsSuccess = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 变更评论状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UpdateCommentStatus(long mallID, long id, CommunityContentStatus status)
        {
            var result = await baseBusiness.UpdateCommentStatus(mallID, id, status);
            return Json(new { success = result });
        }
        #endregion
    }
}
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Group;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 拼团Controller
    /// </summary>
    [Route("[controller]/[action]")]
    public class GroupController : BaseApiController
    {
        private GroupService groupService;
        public GroupController()
        {
            groupService = new GroupService();
        }

        #region 拼团首页，拼团活动列表，拼团活动商品列表

        /// <summary>
        ///  拼团活动首页展示
        /// </summary>
        /// <param name="getSize">获取的最大数量</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GroupIndexResponse> Index(int maxSize = 6)
        {
            return groupService.Index(MallID, maxSize);
        }

        /// <summary>
        /// 拼团活动列表
        /// </summary>
        /// <param name="perSize">每个活动最多获取的内容数量</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GroupActivityListResponse> GetList(int perSize = 6, int pi = 1, int ps = 10)
        {
            return groupService.GetList(MallID, perSize, pi, ps);
        }

        /// <summary>
        /// 拼团活动商品列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GroupActivityResponse> GetGAByID(long id, int pi = 1, int ps = 10)
        {
            return groupService.GetGAByID(MallID, id, pi, ps);
        }

        #endregion

        #region 商品详情页相关拼团接口

        /// <summary>
        /// 拼团订单信息汇总(包含普通拼团)，用于汇总商品SKU当前拼单中的拼团订单
        /// 一般用于商品详情页面
        /// </summary>
        /// <param name="pid">商品ID</param>
        /// <param name="propertyValueIds">商品属性值ID，都好隔开，如"123,456"</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GroupOrderSummaryResponse> GroupOrderSummary(long pid, string propertyValueIds)
        {
            return groupService.GroupOrderSummary(MallID, pid, propertyValueIds);
        }

        /// <summary>
        ///  拼团订单列表 - 按阶梯获取
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="gaID"></param>
        /// <param name="gaLadderID"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GroupOrderListByLadderResponse> GroupOrderListByLadder(long pid, long gaID, long gaLadderID, long uid = 0, int pi = 1, int ps = 10)
        {
            return groupService.GroupOrderListByLadder(MallID, pid, gaID, gaLadderID, uid, pi, ps);
        }

        /// <summary>
        /// 拼团订单明细
        /// </summary>
        /// <param name="groupOrderNo">二选一，优先</param>
        /// <param name="gOrderID">二选一</param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GroupOrderDetailResponse> GroupOrderDetail(string groupOrderNo="", long gOrderID = 0, long? uid = 0)
        {
            return groupService.GroupOrderDetail(groupOrderNo, gOrderID, uid);
        }

        /// <summary>
        /// 用于参团、开团时的阶梯和规格选择
        /// </summary>
        /// <param name="pID"></param>
        /// <param name="gaID"></param>
        /// <param name="gorderID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<GroupJoinStylesResponse> GroupJoinStyles(long pID, long gaID = 0, long gorderID = 0, long uid = 0)
        {
            return groupService.GroupJoinStyles(MallID, pID, gaID, gorderID, UID);
        }

        #endregion

        #region 拼团确认、提交接口

        /// <summary>
        /// 拼团参团、建团确认接口
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <param name="gaID"></param>
        /// <param name="gOrderID"></param>
        /// <param name="addrId"></param>
        /// <param name="backupfield1"></param>
        /// <param name="backupfield2"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<OrderConfirmResponse> GroupOrderConfirm(OrderConfirmRequest request)
        {
            return groupService.GroupOrderConfirm(UID, MallID, request.productId, request.propertyValueIds, request.quantity, request.gaID, request.gLadderID, request.gOrderID, request.addrId, request.backupfield1, request.backupfield2);
        }

        /// <summary>
        /// 拼团参团、建团提交接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<OrderSubmitInfoSModel> GroupSubmit(OrderSubmitRequest request)
        {
            //long uid = 1811372;
            return groupService.GroupOrderSubmit(request, UID, MallID, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues);
        }

        #endregion

    }

}

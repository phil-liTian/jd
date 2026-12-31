using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using MySql.Data.MySqlClient;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.EF.BatchCustom.Model;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.CMS.Business.BatchCustom
{
    /// <summary>
    /// 批量下单退单
    /// </summary>
    public class BatchCustomReturnOrderBusiness
    {
        #region GetInstance

        private static Lazy<BatchCustomReturnOrderBusiness> _instance = new Lazy<BatchCustomReturnOrderBusiness>(() => new BatchCustomReturnOrderBusiness());
        public static BatchCustomReturnOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取退单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetBCReturnOrderListDto>> GetPageList(GetBCustomReturnOrderRequest request)
        {
            PageResult<List<GetBCReturnOrderListDto>> res = new PageResult<List<GetBCReturnOrderListDto>>();
            res.Data = new List<GetBCReturnOrderListDto>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var pageResult = work.BatchCustomReturnOrderRep.GetPageList(work, request.MallID, request.Mobile, request.BCOrderNo, request.BCReturnStatus, request.ApplyStartTime, request.ApplyEndTime, request.CompleteStartTime, request.CompleteEndTime, request.PageIndex, request.PageSize);
                if (pageResult.Item1 == 0)
                {
                    return res;
                }
                var returnOrderIDs = pageResult.Item2.Select(x => x.ID).Distinct().ToList();
                var list = work.BatchCustomOrderDetailRep.GetList(work, returnOrderIDs);
                var shopIds = pageResult.Item2.Select(x => x.ShopID).Distinct().ToList();
                var shops = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallID, shopIds);
                foreach (var item in pageResult.Item2)
                {
                    var dto = ModelConverter.ConvertObject<BacthCustomReturnOrderRepDto, GetBCReturnOrderListDto>(item);
                    var details = list.Where(x => x.ReturnOrderID == item.ID).ToList();
                    dto.ShopName = shops.FirstOrDefault(x => x.ShopID == item.ShopID)?.ShopName ?? "";
                    dto.ProductList = ModelConverter.ConvertObject<List<BCReturnOrderDetailRepDto>, List<BCReturnOrderProductDto>>(details);
                    res.Data.Add(dto);
                }
                res.Count = pageResult.Item1;
                return res;
            }
        }



        /// <summary>
        /// 审核通过
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result Approve(BCustomReturnOrderRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID <= 0 || request.ReturnOrderID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            using (EFContext context = new EFContext())
            {
                var returnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.MallID == request.MallID && x.ID == request.ReturnOrderID && x.Status == Status.Normal);
                if (returnOrder == null)
                {
                    result.SetError("参数错误:未查到退单信息");
                    return result;
                }
                if (returnOrder.ReturnStatus != BCReturnStatus.Apply)
                {
                    result.SetError("退单状态已变更，请刷新后重试");
                    return result;
                }
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.ReturnStatus = BCReturnStatus.Approved;
                returnOrder.CheckTime = DateTime.Now;
                returnOrder.Updator = user.Name;
                returnOrder.UpdatorID = user.ID;
                var row = ReturnOrderApproved(context, returnOrder);
                if (row < 1)
                {
                    result.SetError("退单状态更新失败，请刷新后重试");
                }
                return result;
            }
        }

        /// <summary>
        /// 更新退款单状态
        /// </summary>
        /// <param name="context"></param>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        private int ReturnOrderApproved(EFContext context, BatchCustomReturnOrder returnOrder)
        {
            string sqlUpdate = "update `batch_custom_return_order` set return_status = @returnStatus,check_time=@checkTime," +
               "updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id and return_status=@condition";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@returnStatus",(int)returnOrder.ReturnStatus),
                new MySqlParameter("@uid",returnOrder.UpdatorID),
                new MySqlParameter("@checkTime",returnOrder.CheckTime),
                new MySqlParameter("@updator",returnOrder.Updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",returnOrder.ID),
                new MySqlParameter("@condition",(int)BCReturnStatus.Apply),
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 确认打款
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result Delivered(BCustomReturnOrderRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID <= 0 || request.ReturnOrderID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            var res = ShoppingMall.Service.Client.APIClient.GetInstance.BCustomDelivered(new BCustomDeliveredRequest
            {
                BCReturnOrderID = request.ReturnOrderID,
                MallID = request.MallID,
                Operator = user.Name,
                OperatorID = user.ID
            });
            if (res.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
            }
            return result;
        }

        /// <summary>
        /// 退单驳回
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result Reject(BCustomReturnOrderRejectRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID <= 0 || request.ReturnOrderID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                result.SetError("请填写驳回原因");
                return result;
            }
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext context = new EFContext())
                {
                    var returnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.MallID == request.MallID && x.ID == request.ReturnOrderID && x.Status == Status.Normal);
                    if (returnOrder == null)
                    {
                        result.SetError("参数错误:未查到退单信息");
                        return result;
                    }
                    if (returnOrder.ReturnStatus != BCReturnStatus.Apply)
                    {
                        result.SetError("退单状态已变更，请刷新后重试");
                        return result;
                    }
                    returnOrder.UpdateTime = DateTime.Now;
                    returnOrder.ReturnStatus = BCReturnStatus.Reject;
                    returnOrder.RejectReason = request.Reason;
                    returnOrder.RejectTime = DateTime.Now;
                    returnOrder.Updator = user.Name;
                    returnOrder.UpdatorID = user.ID;

                    try
                    {
                        var row = ReturnOrderReject(context, returnOrder);
                        if (row < 1)
                        {
                            result.SetError("退单状态更新失败，请刷新后重试");
                        }
                        var bcOrder = context.BatchCustomOrder.FirstOrDefault(x => x.ID == returnOrder.BCOrderID);
                        bcOrder.UpdateTime = DateTime.Now;
                        bcOrder.HasRefunding = false;
                        bcOrder.Updator = user.Name;
                        bcOrder.UpdatorID = user.ID;
                        row = UpdateOrderReturnStatus(context, bcOrder);
                        if (row < 1)
                        {
                            result.SetError("订单状态更新失败，请刷新后重试");
                        }
                        context.SaveChanges();
                        scope.Complete();
                    }
                    catch (Exception ex)
                    {

                        result.SetError("退单状态更新失败："+ ex.ToString());
                    }
                   
                    return result;
                }
            }
        }

        private int UpdateOrderReturnStatus(EFContext context, BatchCustomOrder bcOrder)
        {
            string sql = "  update `batch_custom_order` set " +
                 "has_refunding = @has_refunding," +
                 "updator_id = @updatorId,Updator = @updator,update_time = @updateTime " +
                 "where id = @id ;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",bcOrder.ID),
                new MySqlParameter("@has_refunding",0),
                new MySqlParameter("@updatorId",bcOrder.UpdatorID),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",bcOrder.Updator),
           };
            return context.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 退单驳回
        /// </summary>
        /// <param name="context"></param>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        private int ReturnOrderReject(EFContext context, BatchCustomReturnOrder returnOrder)
        {
            string sqlUpdate = "update `batch_custom_return_order` set return_status = @returnStatus,reject_time=@rejectTime,reject_reason=@rejectReason," +
              "updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id and return_status=@condition";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@returnStatus",(int)returnOrder.ReturnStatus),
                new MySqlParameter("@rejectReason",returnOrder.RejectReason),
                new MySqlParameter("@uid",returnOrder.UpdatorID),
                new MySqlParameter("@rejectTime",returnOrder.RejectTime),
                new MySqlParameter("@updator",returnOrder.Updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",returnOrder.ID),
                new MySqlParameter("@condition",(int)BCReturnStatus.Apply),
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }
    }
}

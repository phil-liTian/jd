using Mallcoo.Transfer.Protocol;
using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using ShoppingMallService.Business;
using ShoppingMallService.Business.Custom;
using ShoppingMallService.Business.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.YOD
{
    /// <summary>
    /// 分销订单相关
    /// </summary>
    public class YODOrderService
    {
        #region GetInstance
        private static Lazy<YODOrderService> _lazy = new Lazy<YODOrderService>(() => { return new YODOrderService(); });
        public static YODOrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private YODOrderService() { }
        #endregion

        #region 仓储
        private static DrpSubAccountItemRepository drpSubAccountItemRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpSubAccountItemRepository>();

        private static OrderPromotionDetailRepository orderPromotionDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        private static OrderTradeExpandRepository orderTradeExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderTradeExpandRepository>();
        private static PlatDunnageReturnBonusTaskRepository platDunnageReturnBonusTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<PlatDunnageReturnBonusTaskRepository>();

        #endregion


        /// <summary>
        /// 获取定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<CustomOrderListVO>> GetCustomOrderByOrderIds(YODGetListByOrderIdsRequest request)
        {
            ResponseModel<List<CustomOrderListVO>> result = new ResponseModel<List<CustomOrderListVO>>();
            if (request.MallID < 1000 && (request.OrderIDList == null || request.OrderIDList.Count == 0))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            result.Data = CustomOrderBussiness.GetInstance.GetListByOrderIds(request.MallID, request.OrderIDList);
            return result;
        }



        /// <summary>
        /// 订单分账
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel OrderSubAccount(OrderSubAccountRequest request)
        {
            var result = new ResponseModel();

            return result;
            //全部改成走拣货分账

            //if (request.MallID < 1000 || request.COrderID <= 0) {
            //    result.Code = -1;
            //    result.Message = "参数错误";
            //    return result;
            //}
            //var corder= CustomOrderBussiness.GetInstance.GetByOrderId(request.MallID,request.COrderID);
            //if (corder == null) {
            //    result.Code = -1;
            //    result.Message = "参数错误";
            //    return result;
            //}
            //if (corder.DeliverType == Enum.Custom.CDeliverTypeEnum.Logistics) { return result; }
            //if (CustomOrderBussiness.GetInstance.GetCount(request.MallID, corder.OrderTradeID, request.COrderID) > 0) {
            //    return result;
            //}
            //CustomOrderBussiness.GetInstance.SaveSubAccountTask(corder);
            //return result;
        }

        public Raven.Rpc.IContractModel.ResponseModel<CodeEnum> TransferCreateSuccess(WithDrawSuccessNotifyParam request)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<CodeEnum>();
            result.Code = CodeEnum.Success;
            var orderNoList = request.TransferOrderList?.Select(x => x.TransferOrderNo).ToList() ?? new List<string>();
            if (orderNoList.Count == 0)
            {
                result.Message = "无单号信息";
                return result;
            }

            var drpSubAccountItems = drpSubAccountItemRep.GetList(x => x.Type != Enum.Custom.DrpSubAccountType.Platform && orderNoList.Contains(x.ShareOrderNo));
            if (drpSubAccountItems.Count == 0)
            {
                result.Message = $"未查询到单号：{string.Join(",", orderNoList)}";
                result.Code = CodeEnum.Error;
                return result;
            }
            foreach (var item in drpSubAccountItems)
            {
                drpSubAccountItemRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.WithdrawTime, request.CompleteTime));
            }

            return result;
        }

        /// <summary>
        ///  垫货后归还库存(并返回券优惠积分)-分销app
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<PromotionWithBackStockDTO>> PromotionWithBackStock(PromotionWithBackStockRequest request)
        {
            var res = new ResponseModel<List<PromotionWithBackStockDTO>>();
            var checkRes = CheckRequest(request);
            if (checkRes.Code != 1)
            {
                res.Code = -1;
                res.Message = checkRes.Message;
                return res;
            }
            //退还还库存
            var skuList = request.SkuList.GroupBy(x => x.SkuID).Select(x => new SkuDto
            {
                SkuID = x.Key,
                Stock = x.Sum(t => t.Stock)
            }).ToList();
            var resRecovery = ProductBusiness.GetInstance.InventoryRecovery(request.MallID, request.PurchaseOrderNo, skuList, request.OperatorID, request.OperatorName);
            if (resRecovery.Code != 1)
            {
                res.Code = resRecovery.Code;
                res.Message = resRecovery.Message;
                return res;
            }
            List<PromotionWithBackStockDTO> skuDTOList = GetSkuPromotion(request, checkRes.Data);
            res.Data = skuDTOList;
            
            return res;
        }

        /// <summary>
        /// 添加执行任务
        /// </summary>
        /// <param name="request"></param>
        /// <param name="skuDTOList"></param>
        private void SaveTask(PromotionWithBackStockRequest request, List<PromotionWithBackStockDTO> skuDTOList)
        {
            var task = new PlatDunnageReturnBonusTask(request.MallID,request.PurchaseOrderNo,request.AgentID);
            task.Promotion = skuDTOList.Sum(x => x.Promotion);
            task.Bonus = skuDTOList.Sum(x => x.Bonus);
            task.JsonStr = JsonConvert.SerializeObject(skuDTOList);
            platDunnageReturnBonusTaskRep.Insert(task);
        }

        /// <summary>
        /// 计算商品的优惠金额
        /// </summary>
        /// <param name="tuple">item1 orderIds| item2 orderDetailIds | item3 skuIds |item4 orderTradeIds</param>
        /// <returns></returns>
        private List<PromotionWithBackStockDTO> GetSkuPromotion(PromotionWithBackStockRequest request, Tuple<List<long>, List<long>, List<string>, List<OrderDetail>> tuple)
        {
            var list = new List<PromotionWithBackStockDTO>();
            var task = platDunnageReturnBonusTaskRep.Get(x => x.Type == 1 && x.OrderNo == request.PurchaseOrderNo);
            if (task != null) {
                list = JsonConvert.DeserializeObject<List<PromotionWithBackStockDTO>>(task.JsonStr, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                });
                return list;
            }
            var promotionList = orderPromotionDetailRep.GetList(x => tuple.Item1.Contains(x.OrderID) && tuple.Item2.Contains(x.OrderDetailId));
            var orderTradeIds = tuple.Item4.Select(x => x.OrderTradeID).Distinct().ToList();
            var orderTradeExpandList = orderTradeExpandRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID)).ToList();
            foreach (var skuDto in request.SkuList)
            {
                var dto = new PromotionWithBackStockDTO();
                var orderDetail = tuple.Item4.FirstOrDefault(x => x.ID == skuDto.OrderDetailID);
                dto.OrderDetailID = orderDetail.ID;
                dto.OrderID = orderDetail.OrderID;
                dto.SkuID = orderDetail.PropertyValueIds;
                dto.Stock = skuDto.Stock;
                var promotions = promotionList.Where(x => x.OrderDetailId == skuDto.OrderDetailID)?.SelectMany(x => x.PromotionItems).Where(x => x.Type == Enum.PromotionType.DiscountCoupon || x.Type == Enum.PromotionType.Vouchers).ToList() ?? new List<Entity.PromotionItem>();
                var promotion = promotions.Sum(x => x.PromotionPrice);
                if (promotion == 0)
                {
                    list.Add(dto);
                    continue;
                }

                var expand = orderTradeExpandList.FirstOrDefault(x => x.OrderTradeID == orderDetail.OrderTradeID) ?? new OrderTradeExpand(orderDetail.MallID, orderDetail.OrderTradeID, 1M, 1M);
                dto.Promotion = Math.Floor(promotion * skuDto.Stock * 100 / orderDetail.Quantity) / 100;
                dto.Bonus = Math.Floor(dto.Promotion * expand.ProductBonus / expand.ProductMoney);
                list.Add(dto);
            }
            SaveTask(request, list);
            return list;
        }

        /// <summary>
        /// 接口数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel<Tuple<List<long>, List<long>, List<string>, List<OrderDetail>>> CheckRequest(PromotionWithBackStockRequest request)
        {
            var reslut = new ResponseModel<Tuple<List<long>, List<long>, List<string>, List<OrderDetail>>>();

            if (request.MallID < 1000 || request.AgentID <= 0 || string.IsNullOrWhiteSpace(request.PurchaseOrderNo)
                || request.SkuList == null || request.SkuList.Count == 0)
            {
                reslut.Code = -1;
                reslut.Message = "参数错误";
                return reslut;
            }
            var orderIds = request.SkuList.Select(x => x.OrderID).Distinct().ToList();
            var orderDetilIds = request.SkuList.Select(x => x.OrderDetailID).Distinct().ToList();
            var skuIds = request.SkuList.Select(x => x.SkuID).Distinct().ToList();
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetails = work.OrderDetailRep.GetList(x => x.MallID == request.MallID && orderIds.Contains(x.OrderID) && orderDetilIds.Contains(x.ID) && skuIds.Contains(x.PropertyValueIds)).ToList();
                if (orderIds.Count != orderDetails.Select(x => x.OrderID).Distinct().Count())
                {
                    reslut.Code = -1;
                    reslut.Message = "参数错误,订单数量对不上";
                    return reslut;
                }
                if (orderDetilIds.Count != orderDetails.Select(x => x.ID).Distinct().Count())
                {
                    reslut.Code = -1;
                    reslut.Message = "参数错误,订单明细数量对不上";
                    return reslut;
                }
                if (skuIds.Count != orderDetails.Select(x => x.PropertyValueIds).Distinct().Count())
                {
                    reslut.Code = -1;
                    reslut.Message = "参数错误,skuid数量对不上";
                    return reslut;
                }
            }
            reslut.Data = new Tuple<List<long>, List<long>, List<string>, List<OrderDetail>>(orderIds, orderDetilIds, skuIds, orderDetails);
            return reslut;

        }
    }
}

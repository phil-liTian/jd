using Mc.Custom.ClientApp.Repository.TechTrans;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.TechTrans;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.TechTrans
{
    /// <summary>
    /// 科传停车券核销
    /// </summary>
    public class TechTransParkCouponService
    {
        Lazy<TechTransParkCouponOrderRepo> techtransParkCouponOrderRepo => new Lazy<TechTransParkCouponOrderRepo>(() =>
        {
            return RepositoryContainer.Resolve<TechTransParkCouponOrderRepo>();
        });

        /// <summary>
        /// 保存停车券订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task SaveParkCouponUseOrder(TechTransParkCouponOrderSaveRequest request)
        {
            await techtransParkCouponOrderRepo.Value.InsertAsync(new Entity.TechTrans.TechTransParkCouponOrder()
            {
                MallID = request.MallId,
                MallName = request.MallName,
                UID = request.OrderInfo.UID,
                InsteadMoney = request.OrderInfo.InsteadMoney,
                CardNo = request.OrderInfo.CardNo,
                OrderNo = request.OrderInfo.OrderNo,
                TradeSerialNo = request.OrderInfo.TradeSerialNo,
                Coupons = request.OrderInfo.Coupons.Select(o =>
                {
                    return new Entity.TechTrans.TechTransParkCouponOrder.Coupon()
                    {
                        CouponID = o.CouponID,
                        VCode = o.VCode,
                        InsteadMoney = o.InsteadMoney,
                    };
                }).ToList()
            });
        }

        /// <summary>
        /// 查询停车券订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<TechTransParkCouponData>> QueryParkCouponUseOrder(TechTransParkCouponOrderQueryRequest request)
        {
            var list = await techtransParkCouponOrderRepo.Value.GetListAsync(o => o.MallID == request.MallId && o.OrderNo == request.OrderNo);
            var order = list?.FirstOrDefault();
            if (order != null)
            {
                return new ResponseModel<TechTransParkCouponData>()
                {
                    Code = 1,
                    Data = new TechTransParkCouponData()
                    {
                        UID = order.UID,
                        CardNo = order.CardNo,
                        OrderNo = order.OrderNo,
                        InsteadMoney = order.InsteadMoney,
                        TradeSerialNo = order.TradeSerialNo,
                        Coupons = order.Coupons.Select(o => new TechTransParkCouponData.Coupon
                        {
                            CouponID = o.CouponID,
                            VCode = o.VCode,
                            InsteadMoney = o.InsteadMoney,
                        }).ToList()
                    }
                };
            }
            return new ResponseModel<TechTransParkCouponData>()
            {
                Code = 0,
                Message = "订单信息不存在"
            };
        }
        /// <summary>
        /// 删除停车券订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task RemoveParkCouponUseOrder(TechTransParkCouponOrderQueryRequest request)
        {
            await techtransParkCouponOrderRepo.Value.DeleteOneAsync(o => o.MallID == request.MallId && o.OrderNo == request.OrderNo);
        }
    }
}

using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Service.ContractModel;
//using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Business;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using NPOI.HSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ParkFeeV3Controller : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        private static ParkFeeInvoiceRepo parkFeeInvoiceRepo = RepositoryContainer.Resolve<ParkFeeInvoiceRepo>();
        private static ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        private static ParkFeeRefundOrderRepo parkFeeRefundOrderRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderRepo>();
        //private static ParkFeeRefundOrderLogRepo parkFeeRefundOrderLogRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo>();
        
        #region 服务台缴费
        /// <summary>
        /// 服务台缴费
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> PaymentService(long mallID)
        {
            var park = await parkRepo.GetListAsync(x => x.Status == Enum.Status.Normal && x.MallID == mallID, null, x => x.ID, SortType.Ascending);
            ViewBag.Park = park;
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 服务台缴费详情
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        public async Task<ActionResult> PaymentServiceView(long? mallID, long parkID, string plateNo, string cardNo = "", string mobile = "")
        {
            //获取停车费信息
            var parkFeeDetails = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeBackStageAsync(new Service.ContractModel.GetParkFeeRequest()
            {
                MallID = Identity.MallID,
                ParkID = parkID,
                PlateNo = plateNo,
                CardNo = cardNo,
                Mobile = mobile,
                PayType = (int)Mall.Enum.PayType.Cash
            });
            if (parkFeeDetails.Data == null || parkFeeDetails.Code != 1)
                return Json(new { success = false, code = parkFeeDetails.Code });
            ViewBag.parkFeeDetails = parkFeeDetails;
            return View();
        }

        /// <summary>
        /// 服务台支付
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="totalFee"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        public async Task<ActionResult> Payment(long? mallID, long parkID, string plateNo, double totalFee, string cardNo = "", string mobile = "")
        {
            //支付生成订单
            var parkOrder = await Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeBackStageAsync(new Service.ContractModel.GetParkOrderRequest()
            {
                MallID = Identity.MallID,
                CardNo = cardNo,
                Mobile = mobile,
                ParkID = parkID,
                PayType = (int)Mall.Enum.PayType.Cash,
                PlateNo = plateNo,
                Barcode = "",
            });

            var parkingTotalFee = parkOrder.Data.ParkingTotalFee;//总车费
            var needPayAmount = parkOrder.Data.NeedPayAmount;//当前应付车费
            var orderTradeNo = parkOrder.Data.OrderTradeNo;//订单编号

            if (parkingTotalFee != totalFee)
                return Json(new { success = true, parkingTotalFee = parkingTotalFee, needPayAmount = needPayAmount, err = "总停车费有变动" });

            //支付回调
            var PayParkFeeNotify = await Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeNotifyAsync(new Service.ContractModel.GetPayParkFeeRequest()
            {
                OrderTradeNo = orderTradeNo,
                OrderPrice = needPayAmount,
                PayType = (int)Mall.Enum.PayType.Cash,
                PaymentPlatformTradeNo = ""
            });
            if (PayParkFeeNotify.Code != 1)
                return Json(new { success = false, err = PayParkFeeNotify.Message });
            return Json(new { success = false, err = "完成,该车辆可以出场" });
        }
        #endregion
    }
}
using Mc.Custom.Entity.HL;
using Mc.Custom.MP.Business.HL;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class HLController :  BaseController<HLBusiness>
    {
        #region 操作员
        // GET: HL
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public ActionResult ParkingOperatorConfIndex()
        {
            return View();
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<ActionResult> ParkingOperatorList(long mallid, string nickName, string EmployeeNo, string Phone, string jsFunc,bool selected=false, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.GetParkingOperators(mallid, nickName, EmployeeNo, Phone, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            ViewBag.selected = selected;
            return View();
        }

        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<ActionResult> EditOperator(long mallid, long? id)
        {
            var entity = await baseBusiness.GetParkingOperator(mallid, id);
            if (entity == null)
            {
                entity = new Entity.HL.ParkingOperator();
            }
            ViewBag.Operator = entity;
            return View();
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<JsonResult> SaveParkingOperator(ParkingOperator entity)
        {
            var result = await baseBusiness.SaveParkingOperator(entity);
            return Json(new { success = result.Item1, message = result.Item2 });
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<JsonResult> DeleteParkingOperator(long id)
        {
            var result = await baseBusiness.DelParkingOperator(id);
            return Json(new { success = result.Item1, message = result.Item2 });
        }
        #endregion

        #region 机械车场订单
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public ActionResult ParkingOrderListIndex()
        {
            return View();
        }

        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<ActionResult> ParkingOrderList(long mallid, string OrderNo,string UserName,string CardNo,string Mobile,string ParkingNo,int? OrderStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.getParkingOrder(mallid, OrderNo, UserName, CardNo, Mobile, ParkingNo, OrderStatus, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [HttpPost]
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<JsonResult> SetOperatorOfParkingOrder(long mallid, long Operatorid, List<long> orderids)
        {

            var result = await baseBusiness.SetOperatorOfParkingOrder(mallid, Operatorid, orderids);
            return Json(new { success = result.Item1, message = result.Item2 });
        }


        /// <summary>
        /// 机械车场订单导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<ActionResult> ParkingOrderExport(long mallid, string OrderNo, string UserName, string CardNo, string Mobile, string ParkingNo, int? OrderStatus)
        {
            var tab = await baseBusiness.getParkingOrder(mallid, OrderNo, UserName, CardNo, Mobile, ParkingNo, OrderStatus);

            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(tab.Item1))
                {
                    var fileName = string.Format("机械车场订单{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        
        /// <summary>
        /// 管理员结单
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="Operatorid"></param>
        /// <param name="orderids"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<JsonResult> LockParkingOrder(long mallid, string OrderNo)
        {
            var result = await baseBusiness.LockParkingOrder(mallid, OrderNo);
            return Json(new { success = result.Item1, message = result.Item2 });
        }

        #endregion

        #region 会话
        /// <summary>
        /// 会话列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<ActionResult> QAList(long mallid)
        {
            var entity = await baseBusiness.GetQAConfig(mallid);
            if (entity == null)
            {
                entity = new Entity.HL.MechanicalParkingQAConfig();
            }
            ViewBag.QAConfig = entity;
            return View();
        }

        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<ActionResult> QAListView(long mallid, string OrderNo, string UserName, string UserID, int? ProduceType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.getQAList(mallid, OrderNo, UserName, UserID, ProduceType, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }


        /// <summary>
        /// 会话列表导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<ActionResult> QAListExport(long mallid, string OrderNo, string UserName, string UserID, int? ProduceType)
        {
            var tab = await baseBusiness.getQAList(mallid, OrderNo, UserName, UserID, ProduceType);

            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(tab.Item1))
                {
                    var fileName = string.Format("机械车场会话记录{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }


        [HttpPost]
        [CheckPermission(Util.PermissionList.WHHLParking)]
        public async Task<JsonResult> SaveQAConfig(MechanicalParkingQAConfig entity)
        {
            var result = await baseBusiness.SaveQAConfig(entity);
            return Json(new { success = result.Item1, message = result.Item2 });
        }

        #endregion 
    }
}
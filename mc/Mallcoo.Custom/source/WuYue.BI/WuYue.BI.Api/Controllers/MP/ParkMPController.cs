using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.BI.Api.Filter;
using WuYue.BI.Api.Util;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Enum;
using WuYue.BI.Service;
using WuYue.BI.Service.MP;

namespace WuYue.BI.Api.Controllers.MP
{
    /// <summary>
    /// 停车场信息维护
    /// </summary>
    [RoutePrefix("api/park")]
    public class ParkMPController : BaseApiController
    {
        /// <summary>
        /// 新增修改车场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("addpark")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkList_Edit)]
        public async Task<ContractModel.ResponseModel> AddPark(AddParkRequest request)
        {
            if (!CheckMallId(request.MallID))
            {
                return new ContractModel.ResponseModel() { Code = -2, Message = "没有此权限！" };
            }
            return await ParkingMPService.AddPark(request, CMSUser);
        }

        /// <summary>
        /// 获取车场信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("parkinfo")]
        //[CheckPermission(PermissionList.WuYueParkBI_ParkList_Edit)]
        public async Task<GetParkInfoResponse> GetParkInfo(GetParkRequest request)
        {
            var park = await ParkingMPService.GetParkInfo(request);
            if (park.Code == 1)
            {
                if (!CheckMallId(park.Data.MallID))
                {
                    return new GetParkInfoResponse() { Code = -2, Message = "没有此权限！" };
                }
            }
            return park;
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("status")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkList_Edit)]
        public async Task<ContractModel.ResponseModel> UpdateParkStatus(UpdateParkStatusRequest request)
        {
            return await ParkingMPService.UpdateParkStatus(request, CMSUser);
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("parklist")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkList_List)]
        public async Task<ParkingResponse> GetParkList(ParkingRequest request)
        {
            await CheckMallIds(request);
            return await ParkingMPService.GetParkList(request);
        }

        /// <summary>
        /// 车场明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("parkmap")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkMap_Show)]
        public async Task<ParkingResponse> GetParkMap(ParkingRequest request)
        {
            await CheckMallIds(request);
            return await ParkingMPService.GetParkList(request);
        }

        [HttpPost]
        [Route("parkmapdownload")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkMap_Export)]
        public async Task<ContractModel.ResponseModel> GetParkListDownload(ParkingRequest request)
        {
            await CheckMallIds(request);
            request.PageIndex = 1;
            request.PageSize = 0;
            var title = "车场明细";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ContractModel.ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ContractModel.ExportTableModel<ParkingRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("商场ID", typeof(string));
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("车场名称", typeof(string));
                dt.Columns.Add("车场供应商", typeof(string));
                dt.Columns.Add("是否收费", typeof(string));
                dt.Columns.Add("总车位数", typeof(string));
                dt.Columns.Add("空余车位数", typeof(string));
                dt.Columns.Add("当日进场车次", typeof(string));
                dt.Columns.Add("当日出场车次", typeof(string));
                dt.Columns.Add("停车场缴费说明", typeof(string));
                var list = (await ParkingMPService.GetParkList(etm.Request)).Data.Items;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商场ID"] = item.MallID;
                        dr["商场名称"] = item.MallName;
                        dr["车场名称"] = item.ParkName;
                        dr["车场供应商"] = item.SupplierName;
                        dr["是否收费"] = item.IsFree ? "否" : "是";
                        dr["总车位数"] = item.TotalCount;
                        dr["空余车位数"] = item.EmptyCount;
                        dr["当日进场车次"] = item.InCount;
                        dr["当日出场车次"] = item.OutCount;
                        dr["停车场缴费说明"] = item.ParkingFeeInfo;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ContractModel.ExportTableModel<ParkingRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ContractModel.ResponseModel()
            {
            };
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("allparklist")]
        public async Task<ParkingResponse> GetAllParkList()
        {
            return await ParkingMPService.GetParkList(new ParkingRequest()
            {
                PageSize = 1000,
                MallIDs = ShowMallIDList,
            });
        }

        /// <summary>
        /// 车场供应商列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("parksupplierlist")]
        public async Task<GetParkSupplierListResponse> GetParkSupplierList()
        {
            return await ParkingMPService.GetParkSupplierList();
        }

        /// <summary>
        /// 指标修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("posttarget")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkTarget_Edit)]
        public async Task<ContractModel.ResponseModel> AddParkTarget(AddParkTargetRequest request)
        {
            request.MallIDs = await CheckMallIds(request.MallIDs);
            return await ParkingMPService.AddParkTarget(request, CMSUser);
        }

        /// <summary>
        /// 指标查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("gettarget")]
        public async Task<ContractModel.ResponseModel<ParkTargetModel>> GetParkTarget(GetParkRequest request)
        {
            return await ParkingMPService.GetParkTarget(request);
        }

        /// <summary>
        /// 删除指标
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("deletetarget")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkTarget_Edit)]
        public async Task<ContractModel.ResponseModel> DeleteParkTarget(GetParkRequest request)
        {
            return await ParkingMPService.DeleteParkTarget(request, CMSUser);
        }

        /// <summary>
        /// 指标列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("targetlist")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkTarget_List)]
        public async Task<ParkTargetResponse> GetParkTargetList(ParkTargetRequest request)
        {
            await CheckMallIds(request);
            return await ParkingMPService.GetParkTargetList(request);
        }

        /// <summary>
        /// 商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("wymalllist")]
        public async Task<WYMallListResponse> GetMallList()
        {
            var mallIds = ShowMallIDList;
            return await ParkingMPService.GetWYMallList(mallIds);
        }

        #region 缴费信息
        /// <summary>
        /// 新增修改车场缴费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("addparkingfeeinfo")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkingFeeInfo_Edit)]
        public async Task<ContractModel.ResponseModel> AddParkingFeeInfo(AddParkingFeeRequest request)
        {
            if (!CheckMallId(request.MallID))
            {
                return new ContractModel.ResponseModel() { Code = -2, Message = "没有此权限！" };
            }
            return await ParkingMPService.AddParkingFeeInfo(request, CMSUser);
        }

        /// <summary>
        /// 获取车场缴费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("getparkingfeeinfo")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkingFeeInfo_Edit)]
        public async Task<GetParkingFeeInfoResponse> GetParkingFeeInfo(GetParkingFeeRequest request)
        {
            var park = await ParkingMPService.GetParkingFeeInfo(request);
            if (park.Code == 1)
            {
                if (!CheckMallId(park.Data.MallID))
                {
                    return new GetParkingFeeInfoResponse() { Code = -2, Message = "没有此权限！" };
                }
            }
            return park;
        }

        /// <summary>
        /// 获取车场缴费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("getparkingfeeinfolist")]
        [CheckPermission(PermissionList.WuYueParkBI_ParkingFeeInfo_Edit)]
        public async Task<GetParkingFeeInfoListResponse> GetParkingFeeInfolist(GetParkingFeeListRequest request)
        {
            await CheckMallIds(request);
            var res = await ParkingMPService.GetParkingFeeInfoList(request);
            return res;
        }
        #endregion

        #region 车场供应商管理 (目前使用固定枚举，因此无效)

        ///// <summary>
        ///// 新增编辑车场供应商
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("addparksupplier")]
        //public async Task<ContractModel.ResponseModel> AddParkSupplier(AddParkSupplierRequest request)
        //{
        //    return await ParkingMPService.AddParkSupplier(request, CMSUser);
        //}

        //[HttpPost]
        //[Route("getparksupplier")]
        //public async Task<GetParkSupplierResponse> GetParkSupplier(GetParkSupplierRequest request)
        //{
        //    return await ParkingMPService.GetParkSupplier(request);
        //}

        ///// <summary>
        ///// 车场供应商列表
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("parksupplierlist")]
        //public async Task<GetParkSupplierListResponse> GetParkSupplierList(GetParkSupplierListRequest request)
        //{
        //    return await ParkingMPService.GetParkSupplierList(request);
        //}
        ///// <summary>
        ///// 车场供应商列表
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("allparksupplierlist")]
        //public async Task<GetParkSupplierListResponse> GetAllParkSupplierList()
        //{
        //    return await ParkingMPService.GetParkSupplierList(new GetParkSupplierListRequest() { PageSize = 100000 });
        //}
        #endregion
    }
}

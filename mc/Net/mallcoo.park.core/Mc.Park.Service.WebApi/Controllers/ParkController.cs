using Mc.Park.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.Service.ContractModel;
using Mc.Mall.Code;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ParkController : BaseApiController
    {
        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkListResponse> List(GetParkListRequest request)
        {
            GetParkListResponse result = new GetParkListResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkService.List(request.MallID);
            return result;
        }

        /// <summary>
        /// 车场详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkResponse> Detail(GetParkRequest request)
        {
            GetParkResponse result = new GetParkResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.Detail(request.ParkID);
            return result;
        }

        /// <summary>
        /// 获取车辆位置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CarLocationResponse> FindCar(CarLocationRequest request)
        {
            CarLocationResponse result = new CarLocationResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.FindCar(request.MallID, request.ParkID, request.PlateNo, request.pageIndex, request.pageSize);
            return result;
        }

        /// <summary>
        /// 获取车场空余车位数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetFreeSpaceNumResponse> GetFreeSpaceNum(GetFreeSpaceNumRequest request)
        {
            GetFreeSpaceNumResponse result = new GetFreeSpaceNumResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.GetFreeSpaceNum(request.MallID, request.ParkCode, request.ParkID);
            return result;
        }

        [HttpPost]
        public async Task<GetFreeSpaceNumResponse> GetFreeSpaceNumByMallID(GetFreeSpaceNumRequest request)
        {
            GetFreeSpaceNumResponse result = new GetFreeSpaceNumResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.GetFreeSpaceNumByMallID(request.MallID);
            return result;
        }

        [HttpPost]
        public async Task<ExportTaskResponse> GetExportTaskList(ExportTaskRequest request)
        {
            ExportTaskResponse result = new ExportTaskResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await exportTaskService.GetExportTaskList(request.MallID, request.Business, request.Status, request.pageIndex, request.pageSize);
            return result;
        }

        //[HttpGet]
        //public async Task Recover()
        //{
        //    await parkService.Run(DateTime.Now.AddDays(-1));
        //}
        //[HttpGet]
        //public async Task Recover2()
        //{
        //    await parkService.Run2(DateTime.Now.AddDays(-2));
        //}
        [HttpPost]
        public async Task<GetParkIndexListResponse> IndexList(GetParkIndexListRequest request)
        {
            GetParkIndexListResponse result = new GetParkIndexListResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkService.IndexList(request.MallID);
            return result;
        }
    }

}

using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ParkController : BaseApiController
    {
        //public static ParkService parkService = new ParkService();

        /// <summary>
        ///  通过token获取UID，非强制登录的时候调用查看是否有UID来判断登陆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetUserId(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            result.Data = new BindCarManageInfoModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Data.UID = UID;
            return result;
        }

        [HttpPost]
        public async Task<GetSwitchParkResponse> SwitchPark(GetSwitchParkRequest request)
        {

            GetSwitchParkResponse result = new GetSwitchParkResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkService.SwitchPark(request.MallID, request.PID, request.UID, request.OpenID, request.UUID, request.CarInputType);
            return result;
        }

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

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkListResponse> List(GetParkListRequest request)
        {
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkListAsync(request);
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
        /// 车场基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkResponse> ParkBaseInfo(GetParkDetailRequest request)
        {
            GetParkResponse result = new GetParkResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.ParkBaseInfo(request.MallID, request.ParkID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkDetailAsync(request);
        }

        /// <summary>
        /// 车场基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkResponse> ParkBaseInfoWithoutDesc(GetParkDetailRequest request)
        {
            GetParkResponse result = new GetParkResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.ParkBaseInfoWithoutDesc(request.MallID, request.ParkID);
            return result;
        }

        /// <summary>
        /// 车场详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkResponse> ParkDetail(GetParkRequest request)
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
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkDetailAsync(request);
        }

        /// <summary>
        /// 获取车辆位置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CarLocationResponse> GetCarLocation(CarLocationRequest request)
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
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.FindCarAsync(request);
        }
        
        /// <summary>
        /// 获取车辆位置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CarLocationResponse> GetCarLocationNotCheck(CarLocationRequest request)
        {

            CarLocationResponse result = new CarLocationResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.FindCarNotCheck(request.MallID, request.ParkID, request.PlateNo, request.pageIndex, request.pageSize);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.FindCarAsync(request);
        }

        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetVerSionResponse> GetVersionNumber(GetVerSionRequest request)
        {
            GetVerSionResponse result = new GetVerSionResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkService.GetVerSion(request.MallID);
            return result;
        }

        #region 车位预定(天河城定制）
        /// <summary>
        /// 获取会员等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetMemberRightResponse> GetMemberGrade(MemberRightsRequest request)
        {
            GetMemberRightResponse result = new GetMemberRightResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkUserService.GetMemberGrade(request.MallID,request.UID);
            return result;
        }


        /// <summary>
        /// 预定车位(天河城定制)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCarPlaceResponse> GetCarPlaceListV2(GetCarPlaceListRequest request)
        {
            GetCarPlaceResponse result = new GetCarPlaceResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.GetCarPlaceListV2(request.mallID, request.parkCode, request.plateNo);
            return result;
        }
        #endregion

        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCarPlaceListResponse> GetCarPlaceList(GetCarPlaceListRequest request)
        {
            GetCarPlaceListResponse result = new GetCarPlaceListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.GetCarPlaceList(request.mallID, request.parkCode, request.carPlaceNum);
            return result;
        }

        /// <summary>
        /// 车位预定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BookCarPlaceResponse> BookCarPlace(BookCarPlaceRequest request)
        {
            BookCarPlaceResponse result = new BookCarPlaceResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.BookCarPlace(request.mallID, request.spaceNo, request.plateNo, request.beginTime, request.endTime, request.parkCode, UID);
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
            result = await parkService.GetFreeSpaceNum(request.MallID, request.ParkCode);

            //if(result!=null && result.Data != null && result.Data.Count>0)
            //{
            //    result.Data[0].FreeSpaceNum = 15;
            //}
             
            return result;
        }

        [HttpPost]
        public async Task<GetParkResponse> GetParkTel(GetParkDetailRequest request)
        {
            GetParkResponse result = new GetParkResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.ParkBaseInfo(request.MallID, request.ParkID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkDetailAsync(request);
        }


        [HttpPost]
        public async Task<GetInterfaceResponse> GetInterfaceStatus(GetInterfaceRequest request)
        {
            GetInterfaceResponse result = new GetInterfaceResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.GetInterfaceStatus(request.MallID, request.parkID);
            return result;
        }


        [HttpPost]
        public async Task<GetParkIDResponse> GetParkID(GetParkIDRequest request)
        {
            GetParkIDResponse result = new GetParkIDResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                result.Data = 0;
                return result;
            }
            result = await parkService.GetParkID(request.MallID, request.ParkCode);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkDetailAsync(request);
        }


        [HttpPost]
        public async Task<GetDZHuaRunCDResponse> GetDZHuaRunCDSetting(GetDZHuaRunCDRequest request)
        {
            GetDZHuaRunCDResponse result = new GetDZHuaRunCDResponse();
            if(request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                result.Data = new DZHuaRunCDModel();
                return result;
            }
            result = await dzHuaRunSettingService.GetDZHuaRunCDSetting(request);
            return result;
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetUserInfoModelResponse> GetUserInfo(GetUserInfoModelRequest request)
        {
            GetUserInfoModelResponse result = new GetUserInfoModelResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkService.GetUserInfo(request.MallID, request.UID);
            return result;
        }

        /// <summary>
        /// 清除缓存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserInfoModelResponse> ClearCacheBy()
        {
            return await parkService.ClearCacheBy();
        }


        /// <summary>
        /// 清除缓存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserInfoModelResponse> ClearCacheByTwo()
        {
            return await parkService.ClearCacheByTwo();
        }

        /// <summary>
        /// 查看缓存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserInfoModelResponse> GetCacheBy()
        {
            return await parkService.GetCacheBy();
        }

    }
}

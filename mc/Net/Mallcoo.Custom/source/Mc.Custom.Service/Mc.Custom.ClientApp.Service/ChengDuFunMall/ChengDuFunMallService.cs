using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ChengDuFunMall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ChengDuFunMall
{
    /// <summary>
    /// 
    /// </summary>
    public class ChengDuFunMallService : BaseBusiness
    {
        /// <summary>
        /// 绑定车牌号
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> BindPlateNumber(FunMallPlateNumberRequest request)
        {
            try
            {
                var user = await CommonService.GetInstance.GetUserinfo(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UserID
                });

                if (user.Code != 1)
                {
                    return new ResponseModel()
                    {
                        Code = user.Code,
                        Message = user.Message
                    };
                }
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "BindPlateNumber",
                    Args = new List<string>() { user.Data.Mobile, request.PlateNumber }
                });
                return new ResponseModel()
                {
                    Code = result.Code,
                    Message = result.Message
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 解绑车牌号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UnBindPlateNumber(FunMallPlateNumberRequest request)
        {
            try
            {
                var user = await CommonService.GetInstance.GetUserinfo(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UserID
                });

                if (user.Code != 1)
                {
                    return new ResponseModel()
                    {
                        Code = user.Code,
                        Message = user.Message
                    };
                }
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "UnBindPlateNumber",
                    Args = new List<string>() { user.Data.Mobile, request.PlateNumber }
                });
                return new ResponseModel()
                {
                    Code = result.Code,
                    Message = result.Message
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 查询绑定车牌号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<FunMallPlateNumberResponse> QueryBindCarNums(FunMallPlateNumberRequest request)
        {
            try
            {
                var user = await CommonService.GetInstance.GetUserinfo(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UserID
                });

                if (user.Code != 1)
                {
                    return new FunMallPlateNumberResponse()
                    {
                        Code = user.Code,
                        Message = user.Message
                    };
                }
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "QueryBindCarNums",
                    Args = new List<string>() { user.Data.Mobile }
                });
                var model = result.Data.ToJsonObject<PlateNumberModel>();
                return new FunMallPlateNumberResponse()
                {
                    Code = result.Code,
                    Message = result.Message,
                    Data = model
                };
            }
            catch (Exception ex)
            {
                return new FunMallPlateNumberResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
    }
}

using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Facial.Entity;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Facial.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using Mc.OpenPlatform.ClientApp.Service.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.Facial
{
    /// <summary>
    ///  这里两个接口今年都没有访问量，所以先不翻，by wulefu 2023-11-03
    /// </summary>
    public class FacialServiceV2
    {
        //#region  实例化
        ///// <summary>
        ///// OpenUserService
        ///// </summary>
        //private OpenUserService openUserService = new OpenUserService();

        //#endregion

        ///// <summary>
        ///// 绑定人脸与用户关系
        ///// </summary>
        //public async Task<APIResponse<OpenUserModel>> BindUserFace(CheckAPIAuthority basicInfo, BindUserFaceParamV2 param)
        //{
        //    var result = new APIResponse<OpenUserModel>();
        //    result.Code = (int)ClientCode.Fail;//默认接口调用失败

        //    if (!(param.Type == 1 || param.Type == 2))
        //    {
        //        return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError, "参数错误：请正确填写绑定类型");
        //    }

        //    if (param.Type == 1)
        //    {
        //        if (string.IsNullOrEmpty(param.Mobile))
        //        {
        //            return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError, "参数错误：请填写手机号");
        //        }
        //        if (!param.VendorID.HasValue || string.IsNullOrEmpty(param.FaceID) || string.IsNullOrEmpty(param.FaceImg))
        //        {
        //            return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);
        //        }
        //    }
        //    if (param.Type == 2)
        //    {
        //        if (string.IsNullOrEmpty(param.Mobile) && (!param.VendorID.HasValue || string.IsNullOrEmpty(param.FaceID) || string.IsNullOrEmpty(param.FaceImg)))
        //        {
        //            return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);
        //        }
        //        if (string.IsNullOrEmpty(param.Mobile) && !param.VendorID.HasValue && string.IsNullOrEmpty(param.FaceID) && string.IsNullOrEmpty(param.FaceImg))
        //        {
        //            return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);
        //        }
        //    }

        //    //S2: 绑定or 解绑
        //    var response = await Mc.Face.Service.Client.APIClient.GetInstance.BindUserFaceByMobileAsync(new BindUserFaceByMobileRequest
        //    {
        //        MallID = basicInfo.MallID,
        //        Type = param.Type,
        //        FaceID = param.FaceID,
        //        FaceImg = param.FaceImg,
        //        VendorID = (Mc.ClientUser.Enum.FaceVendorType)param.VendorID,
        //        Mobile = param.Mobile,
        //        UserInfo = HttpUtility.UrlDecode(param.UserInfo, System.Text.Encoding.UTF8)
        //    });

        //    //接口返回失败
        //    if (response.Code != (int)ClientCode.Success)
        //    {
        //        result.Code = (int)response.Code;
        //        result.Message = response.Message;
        //        return result;
        //    }

        //    //接口返回成功
        //    if (response.Data != null && response.Data.UserID > 0)
        //    {
        //        //根据UID和DevID获取OpenID返回,如果没有生成OpenUID,在返回
        //        var openUser = await openUserService.GetOpenUserWithTicket(response.Data.UserID, basicInfo.ProjectID, basicInfo.DevID);

        //        result.Code = (int)Code.ClientCode.Success;
        //        result.Data = new OpenUserModel() { OpenUserID = openUser.OpenUserID };

        //        return result;
        //    }

        //    return result;
        //}

        ///// <summary>
        ///// 通过人脸获取用户信息
        ///// </summary>
        //public async Task<APIResponse<OpenUserModel>> GetUserByFace(CheckAPIAuthority basicInfo, GetUserByFaceParamV2 param)
        //{
        //    var result = new APIResponse<OpenUserModel>();
        //    result.Code = (int)ClientCode.Fail;//默认接口调用失败

        //    if (!param.VendorID.HasValue && string.IsNullOrEmpty(param.FaceID))
        //    {
        //        return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);
        //    }

        //    var response = await Mc.Face.Service.Client.APIClient.GetInstance.GetUserIDByFaceAsync(new GetUserIDByFaceRequest
        //    {
        //        MallID = basicInfo.MallID,
        //        VendorID = (Mc.ClientUser.Enum.FaceVendorType)param.VendorID.Value,
        //        FaceID = param.FaceID,
        //        FaceImg = param.FaceImg
        //    });
        //    //接口返回失败
        //    if (response.Code != (int)ClientCode.Success)
        //    {
        //        result.Code = (int)response.Code;
        //        result.Message = response.Message;
        //        return result;
        //    }

        //    //接口返回成功
        //    if (response.Data != null && response.Data.UserID > 0)
        //    {
        //        //根据UID和DevID获取OpenID返回,如果没有生成OpenUID,在返回
        //        var openUser = await openUserService.GetOpenUserWithTicket(response.Data.UserID, basicInfo.ProjectID, basicInfo.DevID);

        //        result.Code = (int)Code.ClientCode.Success;
        //        result.Data = new OpenUserModel() { OpenUserID = openUser.OpenUserID };

        //        return result;
        //    }

        //    return result;
        //}



    }
}

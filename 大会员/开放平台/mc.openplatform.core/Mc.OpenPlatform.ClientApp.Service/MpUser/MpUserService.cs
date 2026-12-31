using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MPUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service
{
    /// <summary>
    /// 后台用户基础信息服务
    /// </summary>
    public class MpUserService
    {
        /// <summary>
        /// 获取商场用户列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns>用户列表</returns>
        public APIResponse<BasePageModel<MpUserModel>> GetListByMallAsync(long mallId, int pageIndex = 1, int pageSize = 10)
        {
            var request = new MPUserIdentity.ContractModel.GetUserListByMIDParam() { MallID = mallId, PageIndex = pageIndex, PageSize = pageSize };
            var response = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetUserListByMID(request);
            if (response.Code == MPUserIdentity.Code.CodeEnum.DataIsNull)
            {
                return ResponseBuilder.Create<BasePageModel<MpUserModel>>(Code.ClientCode.DataIsNull);
            }
            if (response.Code != MPUserIdentity.Code.CodeEnum.Success)
            {
                return ResponseBuilder.Create<BasePageModel<MpUserModel>>(Code.ClientCode.Fail, response.Message);
            }
            if (response.Data == null || response.Data.DataList == null || response.Data.DataList.Count == 0 || response.Data.TotalCount == 0)
            {
                return ResponseBuilder.Create<BasePageModel<MpUserModel>>(Code.ClientCode.DataIsNull);
            }
            var result = new BasePageModel<MpUserModel>();
            result.TotalCount = response.Data.TotalCount;
            response.Data.DataList.ForEach(x =>
            {
                var model = new MpUserModel
                {
                    CmsUserID = x.ID,
                    Name = x.Name,
                    NickName = x.NickName,
                    RealName = x.RealName,
                    Mobile = x.Mobile,
                    Email = x.Email,
                    Company = x.Company,
                    MallID = x.MallIDList.FirstOrDefault(),
                    MallName = x.MallName,
                    IdentityType = x.IdentityType
                };
                if (x.IdentityType == MPUserIdentity.Enum.CMSUserType.ShopUser)
                {
                    model.ShopID = x.ShopIDList.FirstOrDefault();
                    model.ShopName = x.ShopName;
                }
                result.DataList.Add(model);
            });
            return ResponseBuilder.Success(result);
        }
        /// <summary>
        /// 后台用户模糊搜索
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        //public APIResponse<List<MpUserSearchModel>> SearchUser(SearchUserParam param)
        //{
        //    var request = new MPUserIdentity.ContractModel.SearchUserParam() { Key = param.Key, SearchCount = param.SearchCount };
        //    var response = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.SearchUser(request);
        //    if (response.Code != MPUserIdentity.Code.CodeEnum.Success)
        //    {
        //        return ResponseBuilder.Create<List<MpUserSearchModel>>(Code.ClientCode.Fail, response.Message);
        //    }
        //    var apiResponse = ResponseBuilder.Success(new List<MpUserSearchModel>());
        //    if (response.Data != null)
        //    {
        //        foreach (var user in response.Data)
        //        {
        //            apiResponse.Data.Add(new MpUserSearchModel
        //            {
        //                CmsUserID = user.ID,
        //                Name = user.Name,
        //                RealName = user.RealName
        //            });
        //        };
        //    }
        //    return apiResponse;
        //}
    }
}

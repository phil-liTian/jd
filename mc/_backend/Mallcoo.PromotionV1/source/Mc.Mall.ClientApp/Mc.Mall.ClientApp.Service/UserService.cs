using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    //public class UserService
    //{
    //    /// <summary>
    //    /// 获取用户的会员卡信息
    //    /// </summary>
    //    /// <param name="request"></param>
    //    /// <returns></returns>
    //    public async Task<ClientUser.Service.ContractModel.MallCardGetResponse> GetMallCard(ClientUser.Service.ContractModel.MallCardGetRequest request)
    //    {
    //        return await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
    //    }

    //    /// <summary>
    //    /// 判断当前用户是否已经开通会员卡
    //    /// </summary>
    //    /// <param name="mid">商场ID</param>
    //    /// <param name="uid">用户ID</param>
    //    /// <returns></returns>
    //    public async Task<ResponseModel<bool>> IsMallCard(long mid, long uid)
    //    {
    //        ResponseModel<bool> result = new ResponseModel<bool>() { Data = false };
    //        var request = new ClientUser.Service.ContractModel.MallCardGetRequest()
    //        {
    //            MallID = mid,
    //            UserID = uid
    //        };
    //        var resMC = await GetMallCard(request);
    //        if (resMC.Code == CodeEnum.Success.GetValue() && resMC.Data != null)
    //        {
    //            result.Data = true;
    //        }
    //        return result;
    //    }
    //}
}

using EmitMapper;
using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.Park
{
    /// <summary>
    /// 定制优惠 一年没有访问量
    /// </summary>
    public class DzDiscountService
    {
        /// <summary>
        /// 获取会员权益 一年没有访问量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        //public async Task<APIResponse<DzMemberRight>> GetMemberRight(long mallID, string cardNo, string mobile,string parkCode,string plateNo)
        //{
        //    //mallID = DateTime.Now.ToString("yyyyMMdd") == "20190320" ? 10069 : mallID;
        //    var result = new APIResponse<DzMemberRight>();
        //    var response = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetDzMemberRightAsync(new GetDzMemberRightRequest
        //    {
        //        MallID = mallID,
        //        CardNo = cardNo,
        //        Mobile = mobile,
        //        ParkCode = parkCode,
        //        PlateNo = HttpUtility.UrlDecode(plateNo)
        //    });

        //    if (response.Code != ClientCode.Success.GetValue())
        //    {
        //        result.Code = ClientCode.Fail.GetValue();
        //        result.Message = response.Message; //"调用车场服务失败";
        //        return result;
        //    }

        //    result.Code = 1;
        //    result.Data = ObjectMapperManager.DefaultInstance.GetMapper<DzMemberRightOpenModel, DzMemberRight>().Map(response.Data);
        //    return result;
        //}

        ///// <summary>
        ///// 核销会员权益
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="parkCode"></param>
        ///// <param name="plateNo"></param>
        ///// <returns></returns>
        //public async Task<APIResponse> UseMemberRight(long mallID, string cardNo, string mobile, string rightID,string parkCode)
        //{
        //    //mallID = DateTime.Now.ToString("yyyyMMdd") == "20190320" ? 10069 : mallID;
        //    var result = new APIResponse();
        //    var response = await ServiceClient.GetInstance.UseDzMemberRightAsync(new UseDzMemberRightRequest
        //    {
        //        MallID = mallID,
        //        CardNo = cardNo,
        //        Mobile = mobile,
        //        RightID = rightID,
        //        ParkCode = parkCode
        //    });

        //    if (response.Code != ClientCode.Success.GetValue())
        //    {
        //        result.Code = ClientCode.Fail.GetValue();
        //        result.Message = response.Message; //"调用车场服务失败";
        //        return result;
        //    }

        //    result.Code = 1;
        //    return result;
        //}
    }
}

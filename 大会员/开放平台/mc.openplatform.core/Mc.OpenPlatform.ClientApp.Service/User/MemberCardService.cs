using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.User
{
    /// <summary>
    /// MemberCardService 一年没有访问量
    /// </summary>
    //public class MemberCardService
    //{
    //    #region 根据手机号或者会员卡号查询对应卡等级和折扣率
    //    /// <summary>
    //    /// 根据手机号或者会员卡号查询对应卡等级和折扣率
    //    /// </summary>
    //    /// <param name="param">入参</param>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<GetMemberCardInfoModel>> GetMemberInfoByMobileOrMallCardNo(GetMemberCardInfoParam param,long mallID)
    //    {
    //        var result = new APIResponse<GetMemberCardInfoModel>();

    //        #region 参数判断
    //        if ((string.IsNullOrEmpty(param.MallCardNo) && string.IsNullOrEmpty(param.Mobile)) || mallID<1 )
    //        {
    //            result.Code = (int)ClientCode.ParamsError;
    //            result.Message = ClientCode.ParamsError.Description();
    //            return result;
    //        }
    //        #endregion

    //        #region 调用定制接口

    //        #region 拼接参数
    //        var request = new Custom.ClientApp.Service.ContractModel.GYYSFZ.DiscountConfigRequest();
    //        request.MallID = mallID;
    //        request.Mobile = param.Mobile;
    //        request.CardNO = param.MallCardNo;
    //        #endregion

    //        #region 调用接口
    //        var cardResponse = await Mc.Custom.Client.APIClient.GetInstance.GYYSFZGetDiscountConfigByMemberInfo(request: request);
    //        if (cardResponse.Code == 1 && cardResponse.Data!=null)
    //        {
    //            #region 拼接返回值
    //            var memberCardInfoEn = new GetMemberCardInfoModel();
    //            memberCardInfoEn.CardCode = cardResponse.Data.CardCode;
    //            memberCardInfoEn.CardDiscount = cardResponse.Data.CardDiscount;
    //            memberCardInfoEn.CardLevel = cardResponse.Data.CardLevel;
    //            memberCardInfoEn.MallCardName = cardResponse.Data.CardTitle;
    //            memberCardInfoEn.MallCardTypeID = cardResponse.Data.CardID;
    //            result.Data = memberCardInfoEn;

    //            result.Code = 1;
    //            #endregion
    //            return result;
    //        }
    //        else
    //        {
    //            #region 异常
    //            result.Code = (int)cardResponse.Code;
    //            result.Message =cardResponse.Message;
    //            return result;
    //            #endregion
    //        }
    //        #endregion

    //        #endregion
    //    }
    //    #endregion

    //}
}

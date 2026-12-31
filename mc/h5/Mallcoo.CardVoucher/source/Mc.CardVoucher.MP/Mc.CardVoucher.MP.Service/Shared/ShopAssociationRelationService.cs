//using Mc.CardVoucher.ContractModel;
//using Mc.CardVoucher.ContractModel.DTO.API.ShopAssociationRelation;
//using Mc.CardVoucher.Enum;
//using Mc.CardVoucher.MP.Repository.Shared;
//using MongoDB.Repository;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Shared
{
    ///// <summary>
    ///// 商户关联关系服务
    ///// </summary>
    //public class ShopAssociationRelationService
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 商户优惠表-异步仓储
    //    /// </summary>
    //    private ShopPromotionRepositoryAsync spRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<ShopPromotionRepositoryAsync>();
    //        }
    //    }

    //    /// <summary>
    //    /// 商户团购表--异步仓储
    //    /// </summary>
    //    private ShopGrouponRepositoryAsync sgRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<ShopGrouponRepositoryAsync>();
    //        }
    //    }

    //    /// <summary>
    //    /// 商户与活动表-异步仓储
    //    /// </summary>
    //    private ShopActivityRepositoryAsync saRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<ShopActivityRepositoryAsync>();
    //        }
    //    }

    //    #endregion

    //    #region 更新商户关联关系接口

    //    /// <summary>
    //    /// 更新商户关联关系接口
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<Response> UpdateShopAssociationRelation(UpdateShopAssociationRelationParam param)
    //    {
    //        var result = new Response();
    //        if (param.EndTime == DateTime.MinValue || param.MallID < 1 || param.StartTime == DateTime.MinValue || string.IsNullOrWhiteSpace(param.ThirdPartyID) || string.IsNullOrEmpty(param.ThirdPartyID) || param.Type == 0)
    //        {
    //            result.Code = Code.ParameterError;
    //            result.Message = result.Code.Description();
    //            return result;
    //        }

    //        try
    //        {
    //            switch (param.Type)
    //            {
    //                case 1:
    //                    var param_Promotion = new Mall.Entity.ShopPromotion();
    //                    param_Promotion.EndTime = param.EndTime;
    //                    param_Promotion.MallID = param.MallID;
    //                    param_Promotion.StartTime = param.StartTime;
    //                    param_Promotion.Status = (Mall.Enum.Status)param.Status;
    //                    param_Promotion.PromotionID = Convert.ToInt64(param.ThirdPartyID);
    //                    await spRepAsync.UpdateBusinessData(param_Promotion);
    //                    break;
    //                case 2:
    //                    var param_Groupon = new Mall.Entity.ShopGroupon();
    //                    param_Groupon.EndTime = param.EndTime;
    //                    param_Groupon.MallID = param.MallID;
    //                    param_Groupon.StartTime = param.StartTime;
    //                    param_Groupon.Status = (Mall.Enum.Status)param.Status;
    //                    param_Groupon.GrouponID = Convert.ToInt64(param.ThirdPartyID);
    //                    await sgRepAsync.UpdateBusinessData(param_Groupon);
    //                    break;
    //                case 3:
    //                    var param_Activity = new Mall.Entity.ShopActivity();
    //                    param_Activity.EndTime = param.EndTime;
    //                    param_Activity.MallID = param.MallID;
    //                    param_Activity.StartTime = param.StartTime;
    //                    param_Activity.Status = (Mall.Enum.Status)param.Status;
    //                    param_Activity.ActivityID = Convert.ToInt64(param.ThirdPartyID);
    //                    await saRepAsync.UpdateBusinessData(param_Activity);
    //                    break;
    //                default:
    //                    result.Code = Code.ParameterError;
    //                    result.Message = result.Code.Description();
    //                    return result;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            result.Code = Code.Failure;
    //            result.Message = result.Code.Description();
    //            return result;
    //        }

    //        result.Code = Code.Success;
    //        result.Message = result.Code.Description();

    //        return result;
    //    } 

    //    #endregion
    //}
}

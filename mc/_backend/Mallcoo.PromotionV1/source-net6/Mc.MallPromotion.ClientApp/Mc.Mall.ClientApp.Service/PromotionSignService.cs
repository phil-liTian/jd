using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
//using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 报名
    /// </summary>
    public class PromotionSignService
    {
        /// <summary>
        /// 报名
        /// </summary>
        private readonly PromotionSignRepo psignRepo;

        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public PromotionSignService(PromotionSignRepo psignRepo, PromotionRepo promotionRepo)
        {
            this.psignRepo = psignRepo;
            this.promotionRepo = promotionRepo;
        }
        /// <summary>
        /// 报名
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardTypeID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> SignUp(PromotionSignRequest request)
        {
            var result = new ResponseModel<bool>();
            if (request.MallID <= 0 || request.PromotionID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //查询是否存在优惠、活动
            var promtionModel = await promotionRepo.Get(request.PromotionID);
            if (promtionModel == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //是否有等级限制
            if (promtionModel.IsNeedCardType)
            {
                if (!promtionModel.MallCardTypeIDList.Contains(request.CardTypeID))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "对不起，您的会员卡等级不符合报名条件";
                    return result;
                }
            }
            //实体转换
            var insertEntity = GetData(request);
            await psignRepo.InsertAsync(insertEntity);
            result.Data = true;
            return result;
        }

        /// <summary>
        /// 实体转换
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private Mc.Mall.ClientApp.ActivityEntity.PromotionSign GetData(PromotionSignRequest entity)
        {
            return new Mc.Mall.ClientApp.ActivityEntity.PromotionSign()
            {
                CardNo = entity.CardNo,
                MallID = entity.MallID,
                Mobile = entity.Mobile,
                PromotionID = entity.PromotionID,
                PromotionName = entity.PromotionName,
                UID = entity.UID,
                SignTime = DateTime.Now
            };
        }

    }
}

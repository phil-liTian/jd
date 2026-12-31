using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    public class MemberService
    {
        /// <summary>
        /// 获取用户积分
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public decimal GetMyBonus(long uid, long mallId)
        {
            decimal bonus = 0;
            var mallCard = MemberBusiness.GetInstance.GetMallCard(uid, mallId);
            if (mallCard.Code == Code.CodeEnum.Success && mallCard.Data != null)
            {
                bonus = mallCard.Data.Bonus;
            }
            return bonus;
        }

        /// <summary>
        /// 开/绑卡
        /// </summary>
        /// <param name="uid">用户标示</param>
        /// <param name="mallId"></param>
        /// <param name="mobile">用户手机号</param>
        /// <param name="refID">关联卡ID（有值是绑卡，没值是开卡）</param>
        /// <returns></returns>
        public bool PostMallCard(long uid, long mallId, string mobile, string refID)
        {
            return MemberBusiness.GetInstance.PostMallCard(uid, mallId, mobile, refID);
        }

        /// <summary>
        /// 获取用户会员信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ResponseModel<MallCardSModel> GetMallCard(long uid, long mallId)
        {
            var mallCard = MemberBusiness.GetInstance.GetMallCard(uid, mallId);
            ResponseModel<MallCardSModel> response = new ResponseModel<MallCardSModel>();
            response.Code = mallCard.Code;
            response.Message = mallCard.Message;
            if (mallCard.Data != null)
            {
                response.Data = ModelConverter.ConvertObject<Mall.Entity.MallCard, MallCardSModel>(mallCard.Data);
            }
            return response;
        }

        /// <summary>
        /// 获取该用户对应的第三方会员卡列表默认的第一个卡等级代码
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="mallId"></param>
        /// <param name="mobile">用户手机</param>
        /// <returns>默认第一个卡等级代码，没有则标示该用户没有开卡过，需要开卡，否则要绑卡</returns>
        public string GetUserCardCode(long uid, long mallId, string mobile)
        {
            return MemberBusiness.GetInstance.GetUserCardCode(uid, mallId, mobile);
        }
    }
}

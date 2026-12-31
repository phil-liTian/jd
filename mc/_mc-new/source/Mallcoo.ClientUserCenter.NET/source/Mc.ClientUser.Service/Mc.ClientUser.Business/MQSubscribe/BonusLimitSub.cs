using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQSubscribe
{
    public class BonusLimitSub
    {

        #region
        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        #endregion

        public static async Task<BaseModel> Sub(BonusLimitModel request)
        {
            BaseModel res = new BaseModel();
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.RefID))
            {
                res.DStatus = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null)
            {
                res.DStatus = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            Mc.ClientUser.Business.UserBusniess.SendBonusLimitMQ(request.MallID
                , mallcard.UID
                , request.LimitBonusAction
                , request.CurBonusAction
                , request.Value
                , request.RuleValue
                , request.Desc
                , request.ShopID
                , request.BonusLimitSceneType
                , request.BonusLimitObjType
                , request.BonusLimitActionType
                , request.BonusLimitTimeType);
            return res;
        }
    }
}

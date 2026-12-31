using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Custom.ClientApp.Service.SyncToTrd.SyncToTrdFenggaoService;

namespace Mc.Custom.ClientApp.Service.SyncToTrd
{
    public interface ISyncToTrdService
    {

    }
    public interface ISyncToTrdService<T>
    {
        Task<T> GetTrdApp(long mallId, string mallExconfigKey);
    }
    public interface ISyncToTrdConsumeBonusService
    {
        Task<MQNoResultResponse> ConsumeBonusAsync(MQConsumeBonus model);
    }
    public interface ISyncToTrdReturnConsumeBonusService
    {
        Task<MQNoResultResponse> ReturnConsumeBonusAsync(MQReturnConsumeBonusModel model);
    }
    public interface ISyncToTrdCouponUseService
    {
        Task<MQNoResultResponse> CouponUseAsync(MQCouponUseNotifyModel model);
    }
    public interface ISyncToTrdOpenOrBindingMallCard
    {
        Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCardAsync(MQOpenOrBindingMallCardModel model);
    }
}

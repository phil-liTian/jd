using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using MongoDB.Driver;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public static class AliPayAdvancedConfigRules
    {
        public static void ApplyForSave(AliPayCRMConfig config, bool isThirdCRM)
        {
            if (!isThirdCRM) return;

            config.EnableAliPayPointMultiple = false;
            config.EnableAliPayPointExpireNotify = false;
        }

        public static UpdateDefinition<AliPayCRMConfig> ApplyForSave(UpdateDefinition<AliPayCRMConfig> update, bool isThirdCRM)
        {
            return isThirdCRM
                ? update.Set(t => t.EnableAliPayPointMultiple, false).Set(t => t.EnableAliPayPointExpireNotify, false)
                : update;
        }

        public static bool IsThirdCRM(MallCardSetting setting)
        {
            if (setting == null || setting.CRMType == 3 || setting.CRMType == 4
                || setting.CRMType == 5 || setting.CRMType == 6)
            {
                return false;
            }

            return setting.CRMType == 2 || setting.IsThirdCRM;
        }
    }
}

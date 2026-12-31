using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.MP.HostApi.Models;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.MP.HostApi.Extensions
{
    partial class MPWebExtensions
    {
        public static OcrShopTemplate ToEntity(this OcrShopTemplateEntrySpec spec)
        {
            var model = ModelConverter.ConvertObject<OcrShopTemplateEntrySpec, OcrShopTemplate>(spec);
            model.MallAlias = ToJsonString(model.MallAlias);
            model.RiskAlias = ToJsonString(model.RiskAlias);
            model.ShopAlias = ToJsonString(model.ShopAlias);
            model.ShopAlias2 = ToJsonString(model.ShopAlias2);
            model.InvalidAlias = ToJsonString(model.InvalidAlias);
            model.TradeDateTpl = ToJsonString(model.TradeDateTpl);
            model.TradeTimeTpl = ToJsonString(model.TradeTimeTpl);
            model.InvoiceAlias = ToJsonString(model.InvoiceAlias);
            model.TradeNoPrefix = ToJsonString(model.TradeNoPrefix);
            model.TradeDatePrefix = ToJsonString(model.TradeDatePrefix);
            model.TradeTimePrefix = ToJsonString(model.TradeTimePrefix);
            model.TradeAmountPrefix = ToJsonString(model.TradeAmountPrefix);
            model.TemplateDivide = ToTemplateDivideJsonString(model.TemplateDivide);
            model.TradeTimeZeroDefault = $"\"{(model.TradeTimeZeroDefault?.Replace("\"", string.Empty) ?? string.Empty)}\"";
            model.TradeNoAdvcomp = $"\"{(model.TradeNoAdvcomp?.Replace("\"", string.Empty) ?? string.Empty)}\"";
            return model;
        }
        public static OcrBatchTestTemplate ToEntity(this OcrBatchTestTemplate model)
        {
            //var model = ModelConverter.ConvertObject<OcrShopTemplateEntrySpec, OcrShopTemplate>(spec);
            model.MallAlias = ToJsonString(model.MallAlias);
            model.RiskAlias = ToJsonString(model.RiskAlias);
            model.ShopAlias = ToJsonString(model.ShopAlias);
            model.ShopAlias2 = ToJsonString(model.ShopAlias2);
            model.InvalidAlias = ToJsonString(model.InvalidAlias);
            model.TradeDateTpl = ToJsonString(model.TradeDateTpl);
            model.TradeTimeTpl = ToJsonString(model.TradeTimeTpl);
            model.InvoiceAlias = ToJsonString(model.InvoiceAlias);
            model.TradeNoPrefix = ToJsonString(model.TradeNoPrefix);
            model.TradeDatePrefix = ToJsonString(model.TradeDatePrefix);
            model.TradeTimePrefix = ToJsonString(model.TradeTimePrefix);
            model.TradeAmountPrefix = ToJsonString(model.TradeAmountPrefix);
            model.TemplateDivide = ToTemplateDivideJsonString(model.TemplateDivide);
            model.TradeTimeZeroDefault = $"\"{(model.TradeTimeZeroDefault?.Replace("\"", string.Empty) ?? string.Empty)}\"";
            model.TradeNoAdvcomp = $"\"{(model.TradeNoAdvcomp?.Replace("\"", string.Empty) ?? string.Empty)}\"";
            return model;
        }
        public static OcrAutomationTestTemplate ToEntity(this OcrAutomationTestTemplate model)
        {
            //var model = ModelConverter.ConvertObject<OcrShopTemplateEntrySpec, OcrShopTemplate>(spec);
            model.MallAlias = ToJsonString(model.MallAlias);
            model.RiskAlias = ToJsonString(model.RiskAlias);
            model.ShopAlias = ToJsonString(model.ShopAlias);
            model.ShopAlias2 = ToJsonString(model.ShopAlias2);
            model.InvalidAlias = ToJsonString(model.InvalidAlias);
            model.TradeDateTpl = ToJsonString(model.TradeDateTpl);
            model.TradeTimeTpl = ToJsonString(model.TradeTimeTpl);
            model.InvoiceAlias = ToJsonString(model.InvoiceAlias);
            model.TradeNoPrefix = ToJsonString(model.TradeNoPrefix);
            model.TradeDatePrefix = ToJsonString(model.TradeDatePrefix);
            model.TradeTimePrefix = ToJsonString(model.TradeTimePrefix);
            model.TradeAmountPrefix = ToJsonString(model.TradeAmountPrefix);
            model.TemplateDivide = ToTemplateDivideJsonString(model.TemplateDivide);
            model.TradeTimeZeroDefault = $"\"{(model.TradeTimeZeroDefault?.Replace("\"", string.Empty) ?? string.Empty)}\"";
            model.TradeNoAdvcomp = $"\"{(model.TradeNoAdvcomp?.Replace("\"", string.Empty) ?? string.Empty)}\"";
            return model;
        }
    }
}
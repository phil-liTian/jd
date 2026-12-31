using System;
using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.MP.WebSite.Models;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.MP.WebSite.Extensions
{
    partial class MPWebExtensions
    {
        public static OcrShopTemplateEntrySpec ToSpec(this OcrShopTemplateRecord entity)
        {
            if (entity == null)
            {
                return null;
            }
            var model = ModelConverter.ConvertObject<OcrShopTemplateRecord, OcrShopTemplateEntrySpec>(entity);
            model.MallAlias = FromJsonString(model.MallAlias);
            model.RiskAlias = FromJsonString(model.RiskAlias);
            model.ShopAlias = FromJsonString(model.ShopAlias);
            model.ShopAlias2 = FromJsonString(model.ShopAlias2);
            model.InvalidAlias = FromJsonString(model.InvalidAlias);
            model.TradeDateTpl = FromJsonString(model.TradeDateTpl);
            model.TradeTimeTpl = FromJsonString(model.TradeTimeTpl);
            model.InvoiceAlias = FromJsonString(model.InvoiceAlias);
            model.TradeNoPrefix = FromJsonString(model.TradeNoPrefix);
            model.TradeDatePrefix = FromJsonString(model.TradeDatePrefix);
            model.TradeTimePrefix = FromJsonString(model.TradeTimePrefix);
            model.TradeAmountPrefix = FromJsonString(model.TradeAmountPrefix);
            model.TemplateDivide = FromTemplateDivideJsonString(model.TemplateDivide);
            model.TradeTimeZeroDefault = model.TradeTimeZeroDefault?.Replace("\"", string.Empty) ?? string.Empty;
            model.TradeNoAdvcomp = model.TradeNoAdvcomp?.Replace("\"", string.Empty) ?? string.Empty;
            return model;
        }

    }
}
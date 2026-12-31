using System;
using System.Collections.Generic;
using System.Linq;
using Mc.Mall.Entity;
using Newtonsoft.Json;

namespace Mc.Mall.MP.WebSite.AiTag
{
    public static class MerchantTaggingRequestFactory
    {
        public const string ScenarioId = "MerchantTagging";
        public const string ToolName = MerchantTaggingResult.ToolName;

        public static RequestSpec Create(long mallId, long userId, string merchantId, string name, string alias,
            string firstCategory, string secondCategory, string description)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ArgumentException("商户ID不能为空", nameof(merchantId));
            return CreateBatch(mallId, userId, new[] { new Dictionary<string, string>
            {
                { "商户ID", merchantId }, { "商户名称", name ?? "" }, { "商户别名", alias ?? "" },
                { "一级业态", firstCategory ?? "" }, { "二级业态", secondCategory ?? "" },
                { "商户简介", description ?? "" }
            } });
        }

        public static RequestSpec CreateBatch(long mallId, long userId, IEnumerable<Shop> shops)
        {
            if (shops == null) throw new ArgumentNullException(nameof(shops));
            var content = shops.Select(shop => new Dictionary<string, string>
            {
                { "商户ID", shop.ID.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { "商户名称", shop.Name ?? "" }, { "商户别名", shop.SecondaryName ?? "" },
                { "一级业态", shop.CommercialTypeName ?? "" },
                { "二级业态", shop.SubCommercialTypeName ?? "" }, { "商户简介", shop.Desc ?? "" }
            }).ToList();
            return CreateBatch(mallId, userId, content);
        }

        private static RequestSpec CreateBatch(long mallId, long userId, IEnumerable<Dictionary<string, string>> merchants)
        {
            var content = merchants.ToList();
            if (content.Count == 0) throw new ArgumentException("商户列表不能为空", nameof(content));
            return new RequestSpec
            {
                invokeType = 1,
                toolChoice = "auto", // 与 WorkOrderService.chatAi2 一致；返回非指定 Tool 时视为生成失败。
                toolNameList = new List<ToolNameModel> { new ToolNameModel(ToolName) },
                scenarioIdNo = ScenarioId,
                mallID = mallId,
                userId = userId,
                sessionID = Guid.NewGuid().ToString(),
                inputList = new List<PromptSpec> { new PromptSpec(JsonConvert.SerializeObject(content)) }
            };
        }

    }
}

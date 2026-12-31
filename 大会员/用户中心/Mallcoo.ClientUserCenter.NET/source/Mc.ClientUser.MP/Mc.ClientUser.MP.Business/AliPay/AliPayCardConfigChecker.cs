using System.Collections.Generic;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public class AliPayCardCheckInput
    {
        public string UnifiedBackgroundImage { get; set; }
        public bool BackgroundReachable { get; set; }
        public bool IsDiyCardTitle { get; set; }
        public string DiyCardTitle { get; set; }
        public string MallName { get; set; }
        public int CardNoShowWays { get; set; }
        public int ProjectTemplateCount { get; set; }
        public string ProjectTemplateRefId { get; set; }
    }

    public class AliPayCardCheckItem
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Reason { get; set; }
    }

    public static class AliPayCardConfigChecker
    {
        public static List<AliPayCardCheckItem> Check(AliPayCardCheckInput input)
        {
            var items = new List<AliPayCardCheckItem>();
            if (string.IsNullOrWhiteSpace(input.UnifiedBackgroundImage))
            {
                items.Add(Item("C-1", "统一背景图", "请上传统一背景图"));
            }
            else if (!input.BackgroundReachable)
            {
                items.Add(Item("C-1", "统一背景图", "统一背景图无法访问"));
            }

            var effectiveTitle = input.IsDiyCardTitle ? input.DiyCardTitle : input.MallName;
            if (string.IsNullOrWhiteSpace(effectiveTitle))
            {
                items.Add(Item("C-2", "卡 title", "请设置卡 title 名称"));
            }
            else if (effectiveTitle.Length > 10)
            {
                items.Add(Item("C-2", "卡 title", "请设置不超过10字的卡title"));
            }

            if (input.CardNoShowWays != 1 && input.CardNoShowWays != 2)
            {
                items.Add(Item("C-3", "卡号展示方式", "请选择卡号展示方式"));
            }

            if (input.ProjectTemplateCount > 1)
            {
                items.Add(Item("C-5", "模板 ID 唯一", "检测到多条模板记录，请联系研发处理"));
            }
            else if (input.ProjectTemplateCount == 0 || string.IsNullOrWhiteSpace(input.ProjectTemplateRefId))
            {
                items.Add(Item("C-4", "合并模板", "请先保存卡详情配置以生成模板"));
            }

            return items;
        }

        private static AliPayCardCheckItem Item(string code, string name, string reason)
        {
            return new AliPayCardCheckItem { Code = code, Name = name, Reason = reason };
        }
    }
}

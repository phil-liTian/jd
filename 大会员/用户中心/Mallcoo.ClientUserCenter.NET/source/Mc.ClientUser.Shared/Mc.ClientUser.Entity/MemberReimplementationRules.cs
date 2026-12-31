using System;

namespace Mc.ClientUser.Entity
{
    public static class MemberReimplementationRules
    {
        public const int PreviewValidMinutes = 30;

        public static bool IsValid(MemberReimplementationOperation operation) => operation == MemberReimplementationOperation.WechatConfig
            || operation == MemberReimplementationOperation.WechatUsers || operation == MemberReimplementationOperation.Alipay;
        public static string Name(MemberReimplementationOperation operation)
        {
            switch (operation)
            {
                case MemberReimplementationOperation.WechatConfig: return "微信步骤1：删除微信会员配置";
                case MemberReimplementationOperation.WechatUsers: return "微信步骤2：清空用户微信会员卡配置";
                case MemberReimplementationOperation.Alipay: return "支付宝会员重新实施";
                default: return "未知操作";
            }
        }
        public static string Confirmation(MemberReimplementationTask task) => $"{task.MallName}（{task.MallID}）";
        public static string NormalizeConfirmation(string value) => (value ?? string.Empty).Trim()
            .Replace('(', '（').Replace(')', '）')
            .Replace(" ", string.Empty).Replace("\t", string.Empty)
            .Replace("\r", string.Empty).Replace("\n", string.Empty);
        public static bool IsPreviewExpired(DateTime createTimeUtc, DateTime nowUtc) =>
            createTimeUtc > nowUtc || createTimeUtc < nowUtc.AddMinutes(-PreviewValidMinutes);
        public static string ValidateConfirmation(MemberReimplementationTask task, long operatorId, string confirmation,
            string reason, bool acknowledged)
        {
            if (task == null || task.MallID <= 0 || !IsValid(task.Operation) || operatorId <= 0)
                return "项目或操作参数不正确";
            if (!acknowledged || NormalizeConfirmation(confirmation) != NormalizeConfirmation(Confirmation(task)))
                return "请核对项目名称和MallID，并确认清理及全项目退出登录的影响";
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 500)
                return "实施原因须为1至500字符";
            return null;
        }
    }
}

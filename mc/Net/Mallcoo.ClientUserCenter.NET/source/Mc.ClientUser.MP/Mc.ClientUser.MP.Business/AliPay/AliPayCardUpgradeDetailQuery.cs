using System;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using MongoDB.Driver;
using Mc.ClientUser.Repository.AliPay;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public static class AliPayCardUpgradeDetailQuery
    {
        public static bool TryParseUserId(string value, out long? userId)
        {
            userId = null;
            if (string.IsNullOrWhiteSpace(value)) return true;
            if (!long.TryParse(value.Trim(), out var id) || id <= 0) return false;
            userId = id;
            return true;
        }

        public static bool IsValidStatus(string status) => string.IsNullOrEmpty(status) ||
            status == "pending" || status == "processing" || status == "success" ||
            status == "failed" || status == "skipped";

        public static bool IsValidRollbackStatus(string status) => string.IsNullOrEmpty(status)
            || status == "none" || status == "pending" || status == "success" || status == "skipped" || status == "failed";

        public static FilterDefinition<AliPayCardUpgradeDetail> CreateFilter(
            long taskId, bool modern, long? userId, string status, string rollbackStatus = null)
        {
            if (taskId <= 0) throw new ArgumentOutOfRangeException(nameof(taskId));
            if (userId.HasValue && userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
            if (!IsValidStatus(status)) throw new ArgumentOutOfRangeException(nameof(status));
            if (!IsValidRollbackStatus(rollbackStatus)) throw new ArgumentOutOfRangeException(nameof(rollbackStatus));

            var filter = Builders<AliPayCardUpgradeDetail>.Filter;
            var query = filter.Eq(d => d.TaskID, taskId);
            if (userId.HasValue) query &= filter.Eq(d => d.UserID, userId.Value);
            if (!string.IsNullOrEmpty(rollbackStatus))
            {
                var state = rollbackStatus switch { "pending" => 1, "success" => 2, "skipped" => 3, "failed" => 4, _ => 0 };
                query &= state == 0 ? filter.Eq(d => d.RollbackState, 0) | filter.Exists(d => d.RollbackState, false)
                    : filter.Eq(d => d.RollbackState, state);
            }
            if (string.IsNullOrEmpty(status)) return query;
            query &= filter.Ne(d => d.IsRollbackOnly, true);
            if (!modern) query &= filter.Ne(d => d.Outcome, "RollbackOnly");

            if (modern)
            {
                return query & (status switch
                {
                    "pending" => filter.Eq(d => d.ProcessState, ProcessState.NotProcess),
                    "processing" => filter.Eq(d => d.ProcessState, ProcessState.Processing),
                    "failed" => filter.Eq(d => d.ProcessState, ProcessState.Fail),
                    "skipped" => filter.Eq(d => d.ProcessState, ProcessState.Success) & filter.Eq(d => d.Outcome, "Skipped"),
                    _ => filter.Eq(d => d.ProcessState, ProcessState.Success)
                        & filter.Nin(d => d.Outcome, new[] { "Skipped", "RollbackOnly" })
                });
            }

            return query & (status switch
            {
                "pending" => filter.Eq(d => d.Status, (int)AliPayCardUpgradeDetailStatus.Pending),
                "processing" => filter.Eq(d => d.Status, (int)AliPayCardUpgradeDetailStatus.Locked),
                "success" => filter.Eq(d => d.Status, (int)AliPayCardUpgradeDetailStatus.Succeeded),
                "failed" => filter.Eq(d => d.Status, (int)AliPayCardUpgradeDetailStatus.Failed),
                _ => filter.Eq(d => d.ID, -1)
            });
        }

        public static string StatusKey(AliPayCardUpgradeDetail detail, bool modern)
        {
            if (detail.IsRollbackOnly || detail.Outcome == "RollbackOnly") return "rollback-only";
            if (!modern)
            {
                return detail.Status switch { 0 => "pending", 1 => "processing", 2 => "success", 3 => "failed", _ => "unknown" };
            }
            return detail.ProcessState switch
            {
                ProcessState.NotProcess => "pending",
                ProcessState.Processing => "processing",
                ProcessState.Success => detail.Outcome == "Skipped" ? "skipped" : "success",
                ProcessState.Fail => "failed",
                _ => "unknown"
            };
        }

        public static string StatusName(AliPayCardUpgradeDetail detail, bool modern) =>
            StatusKey(detail, modern) switch
            {
                "pending" => modern && detail.Outcome == "Retry" ? "待重试" : "待处理",
                "processing" => "处理中",
                "success" => "成功",
                "failed" => "失败",
                "skipped" => AliPayCardUpgradeManualSkipRules.IsManualSkip(detail) ? "人工跳过" : "跳过",
                "rollback-only" => "未参与本轮升级",
                _ => "未知状态"
            };

        public static string ProcessingError(AliPayCardUpgradeDetail detail, bool modern)
            => modern && detail.ProcessState == ProcessState.Success && detail.Outcome == "Success"
                && detail.LastError == "改卡无响应" ? null : detail.LastError;

        public static string RollbackError(AliPayCardUpgradeDetail detail)
            => detail.RollbackState == 2 && detail.RollbackLastError == "回滚无响应" ? null : detail.RollbackLastError;

        public static string RollbackStatusName(int state) => state switch
        {
            0 => "未回滚",
            1 => "待回滚",
            2 => "回滚成功",
            3 => "回滚跳过",
            4 => "回滚失败",
            _ => "未知回滚状态"
        };
    }
}

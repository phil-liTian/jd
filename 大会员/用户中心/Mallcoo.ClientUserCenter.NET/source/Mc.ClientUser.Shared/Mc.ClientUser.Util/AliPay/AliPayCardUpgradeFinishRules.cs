using System.Collections.Generic;
using System.Linq;

namespace Mc.ClientUser.Util.AliPay
{
    public static class AliPayCardUpgradeFinishRules
    {
        public static bool CanAutoRetry(int retryCount, int maxRetry) => retryCount < maxRetry;

        /// <summary>
        /// 明细能否从当前状态进入本次执行
        /// </summary>
        public static bool IsDetailExecutable(int status)
        {
            return status == 0 || status == 1;
        }

        /// <summary>
        /// 明细能否被推送锁定。已成功或已失败的明细不允许被回退成锁定
        /// </summary>
        public static bool CanLockDetail(int status, int lockState)
        {
            return status == 0 && lockState == 0;
        }

        /// <summary>
        /// 明细能否回写为失败。只允许非终态明细
        /// </summary>
        public static bool CanFailDetail(int status)
        {
            return IsDetailExecutable(status);
        }

        /// <summary>
        /// 明细能否回写为成功。只允许非终态明细，失败明细必须先走重推入口
        /// </summary>
        public static bool CanSucceedDetail(int status)
        {
            return IsDetailExecutable(status);
        }

        /// <summary>
        /// 终态判定只用明细真实状态：在途为 0 即允许切 3.1，最终失败保留供人工处理。
        /// 明细未生成或仍有在途明细时不能判定；零卡任务允许直接完成。
        /// </summary>
        public static int? ResolveTaskOutcome(bool detailGenerated, int totalCount, int inflightCount, int failedCount)
        {
            if (!detailGenerated || inflightCount > 0)
            {
                return null;
            }

            // 在途 + 失败超过总数说明计数口径不一致（并发写入或统计偏差），
            // 此时不能据此切换到 3.1，交由后续复判
            if (totalCount < 0 || inflightCount < 0 || failedCount < 0 || (long)inflightCount + failedCount > totalCount)
            {
                return null;
            }

            return 30;
        }

        public static bool ShouldSkipCardAsSuccess(bool localCardExists) => !localCardExists;

        public static IReadOnlyList<long> SelectIdsToLock(IEnumerable<long> detailIds, int succeededCount, bool hasFailed, int failedCount, IEnumerable<long> failedIds)
        {
            if (detailIds == null || succeededCount <= 0 || failedIds == null)
            {
                return new List<long>();
            }

            var failed = new HashSet<long>(failedIds);
            if ((hasFailed || failedCount > 0) && failed.Count == 0)
            {
                return new List<long>();
            }

            return detailIds.Where(id => !failed.Contains(id)).ToList();
        }
    }
}

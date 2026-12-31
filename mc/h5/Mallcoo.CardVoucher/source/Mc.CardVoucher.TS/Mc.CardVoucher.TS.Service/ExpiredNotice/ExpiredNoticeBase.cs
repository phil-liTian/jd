using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository.TaskR;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.ExpiredNotice
{
    public class ExpiredNoticeBase
    {
        /// <summary>
        /// 请求/返回 参数保存格式（调用批次_业务系统标识_请求/返回参数）
        /// </summary>
        private const string rr_Format = "[{0}_{1}_{2}]";

        #region RepositoryInit
        /// <summary>
        /// 券过期后通知相关业务系统任务 - 异步仓储
        /// </summary>
        private CouponExpiredNoticeTaskRepositoryAsync centRepAsync = RepositoryContainer.Resolve<CouponExpiredNoticeTaskRepositoryAsync>();
        #endregion

        #region 检查是否需要去通知指定的业务系统（如果已通知成功则无需再次通知）
        /// <summary>
        /// 检查是否需要去通知指定的业务系统（如果已通知成功则无需再次通知）
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="channel">该任务对应的业务系统</param>
        /// <returns></returns>
        protected bool CallCheck(CouponExpiredNoticeTask task, Enum.CouponChangeChannelV2 channel)
        {
            var channelString = channel.ToString();
            if (task.RequestResult == null)
            {
                return true;
            }
            if (!task.RequestResult.ContainsKey(channelString))
            {
                return true;
            }
            if (task.RequestResult.ContainsKey(channelString) && !task.RequestResult[channelString])
            {
                return true;
            }
            return false;
        }
        #endregion

        #region 业务系统通知结果处理
        /// <summary>
        /// 业务系统通知结果处理（处理调用该业务系统是否成功）
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="channel">业务系统</param>
        /// <param name="code">接口返回Code</param>
        /// <param name="request">业务系统请求参数序列化字符串</param>
        /// <param name="response">业务系统返回参数序列化字符串</param>
        protected void ResultHandle(CouponExpiredNoticeTask task, Enum.CouponChangeChannelV2 channel
            , int code, string request, string response)
        {
            var channelString = channel.ToString();
            if (task.RequestResult == null)
            {
                task.RequestResult = new Dictionary<string, bool>();
            }
            if (!task.RequestResult.ContainsKey(channelString))
            {
                task.RequestResult.Add(channelString, false);
            }
            if (code == (int)Code.Success)
            {
                task.RequestResult[channelString] = true;
            }
            else
            {
                task.RequestResult[channelString] = false;
            }
            request = string.Format(rr_Format, task.ExecuteCount + 1, channel.ToString(), request);
            response = string.Format(rr_Format, task.ExecuteCount + 1, channel.ToString(), response);
            task.Request += request;
            task.Response += response;
        }
        #endregion
    }
}

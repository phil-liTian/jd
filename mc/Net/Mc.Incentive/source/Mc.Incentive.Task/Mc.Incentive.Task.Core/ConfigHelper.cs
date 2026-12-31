using Mc.Config.Service.Client;
using Mc.Incentive.Repository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core
{
    public static class ConfigHelper
    {
        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 最大导出数量
        /// </summary>
        public static int MaxExportCount = Convert.ToInt32(ConfigurationManager.AppSettings["MaxExportCount"].Trim());

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public static int SingleQueryCount = Convert.ToInt32(ConfigurationManager.AppSettings["SingleQueryCount"].Trim());

        /// <summary>
        /// 文件上传基础路径
        /// </summary>
        public static string Site_Upload => ConfigurationManager.AppSettings[nameof(Site_Upload)];

        /// <summary>
        /// 上传文件目录的Key
        /// </summary>
        public static string UploadBaseKey => ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        #endregion

        #region 动态配置

        /// <summary>
        /// 用户中心接口服务
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        //满赠服务
        public static string Service_Incentive = ConfigurationManager.AppSettings[nameof(Service_Incentive)];

        #endregion

        #region 定时任务执行配置
        /// <summary>
        /// 获取待发放赠品的订单，并将其加入订单任务表中 任务的间隔时间（单位：秒）
        /// </summary>
        public static readonly int OrderSendPoolTime = int.Parse(ConfigurationManager.AppSettings[nameof(OrderSendPoolTime)]);

        /// <summary>
        /// 订单积分扣除任务间隔时间（单位：秒）
        /// </summary>
        public static readonly int IncentiveOrderPayTime = int.Parse(ConfigurationManager.AppSettings[nameof(IncentiveOrderPayTime)]);

        /// <summary>
        /// 将需要扣除积分的订单添加到任务表中的任务间隔时间（单位：秒）
        /// </summary>
        public static readonly int OrderPayPoolTime = int.Parse(ConfigurationManager.AppSettings[nameof(OrderPayPoolTime)]);

        /// <summary>
        /// 自动发放赠品任务间隔时间（单位：秒）
        /// </summary>
        public static readonly int SendGiftTime = int.Parse(ConfigurationManager.AppSettings[nameof(SendGiftTime)]);

        /// <summary>
        /// 自动更新订单总发送状态任务间隔时间（单位：秒）
        /// </summary>
        public static readonly int SendStateTime = int.Parse(ConfigurationManager.AppSettings[nameof(SendStateTime)]);

        /// <summary>
        /// 自动退还库存任务间隔时间（单位：秒）
        /// </summary>
        public static readonly int StoreRollbackTime = int.Parse(ConfigurationManager.AppSettings[nameof(StoreRollbackTime)]);

        /// <summary>
        /// 相关表的用户信息补全间隔时间（单位：秒）
        /// </summary>
        public static readonly int UserCompletionTime = int.Parse(ConfigurationManager.AppSettings[nameof(UserCompletionTime)]);
        #endregion

    }
}

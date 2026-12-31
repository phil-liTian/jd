using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class AppPushMsgConsumerModel: RequestModel
    {
        /// <summary>
        /// UUId，应用生成(必填)
        /// </summary>
        public string UUId { get; set; }

        /// <summary>
        /// 集團Id(必填)
        /// </summary>
        public int ProjectConfigId { get; set; }

        /// <summary>
        /// app唯一标识,不能为null(必填)
        /// </summary>
        public int AppInfoId { get; set; }

        /// <summary>
        /// 设备唯一标识,不能为null(必填)
        /// </summary>
        public string IMEI { get; set; }

        /// <summary>
        /// DeviceToken 由服务提供方生成变记录，同一个IMEI设备token都有可能变化
        /// token有必要check和update
        /// </summary>
        public string DeviceToken { get; set; }

        /// <summary>
        /// 消息推送供应商(1:Umeng；2:Apns；)(必填)
        /// </summary>
        public int PushMsgProviderType { get; set; }
        
        /// <summary>
        /// 操作系统类型（1:Android；2:IOS；3:WP；）(必填)
        /// </summary>
        public int OSType { get; set; }

        public long MallID { get; set; }
        /// <summary>
        /// 证书类型
        /// </summary>
        public int CertType { get; set; }
    }

    public class AppPushMsgConsumerRModel:ResponseModel<bool>
    {

    }
}

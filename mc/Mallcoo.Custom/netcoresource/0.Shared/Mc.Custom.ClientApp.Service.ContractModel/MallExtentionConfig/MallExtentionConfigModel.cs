using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig
{
    public class MallExtentionConfigModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///名称 - Key
        /// </summary>
        public string ConfigKey { get; set; }

        /// <summary>
        /// 值 - Value
        /// </summary>
        public string ConfigValue { get; set; }


    }
    public class MallExtentionConfigModelDetail : MallExtentionConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    public class MallExtentionConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string ConfigKey { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},key:{ConfigKey}";
        }
    }

    public class AddMallExtentionConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///名称 - Key
        /// </summary>
        public string ConfigKey { get; set; }

        /// <summary>
        /// 值 - Value
        /// </summary>
        public string ConfigValue { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OpetorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Opertor { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID},{ConfigKey}";
        }
    }

    public class MallExtentionConfigResponse : ResponseModel<MallExtentionConfigModel>
    {

    }


    public class MallExtentionConfigListResponse : ResponseModel<List<MallExtentionConfigModelDetail>>
    {

    }


    /// <summary>
    /// 开放平台应用配置
    /// </summary>
    public class AppSetting
    {
        public string AppId { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public long DevId { get; set; }
    }

}

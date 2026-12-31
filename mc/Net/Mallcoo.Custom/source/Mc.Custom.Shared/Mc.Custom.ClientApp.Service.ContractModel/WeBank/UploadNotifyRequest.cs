using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeBank
{
    /// <summary>
    /// 上传通知
    /// </summary>
    public class UploadNotifyRequest : RequestModel
    {
        /// <summary>
        /// 事务编号
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 文件
        /// </summary>
        public List<FileModel> Files { get; set; }
    }

    /// <summary>
    /// 上传通知
    /// </summary>
    public class WeBankUserSyncRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public string UserID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UserID}";
        }
    }

    /// <summary>
    /// 文件
    /// </summary>
    public class FileModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string Path { get; set; }
    }
}

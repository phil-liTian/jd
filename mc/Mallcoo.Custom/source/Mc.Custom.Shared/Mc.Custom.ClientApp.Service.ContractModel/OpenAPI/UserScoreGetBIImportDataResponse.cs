using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.OpenAPI
{
    /// <summary>
    /// 获取消费数据(进BI部分)
    /// </summary>
    public class UserScoreGetBIImportDataResponseModel
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 进BI数据
        /// </summary>
        public string Data { get; set; }
    }
}

using Mc.Custom.Enum.YXC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YXCMEGA
{
    /// <summary>
    ///  印象城  业主会员 导入记录
    /// </summary>
    public class YXCOwnerImportRecord : LBaseMPEntity
    {
        /// <summary>
        /// 状态
        /// </summary>
        public OwnerImportStatus Status { get; set; } = OwnerImportStatus.Processing;
        /// <summary>
        /// 原始文件URL
        /// </summary>
        public string OriginalFileUrl { get; set; }
        /// <summary>
        /// 返回文件URL
        /// </summary>
        public string ResultFileUrl { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}

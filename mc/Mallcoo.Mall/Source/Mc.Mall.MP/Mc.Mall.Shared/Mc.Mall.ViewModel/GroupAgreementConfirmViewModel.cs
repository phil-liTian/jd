using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
    public class GroupAgreementConfirmViewModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户协议ID
        /// </summary>
        public long UserAgreementID { get; set; }
        /// <summary>
        /// 用户协议名称
        /// </summary>
        public string AgreementVersionName { get; set; }
        /// <summary>
        /// 协议类型模式（0:标准，1:自定义，2:自定义2.0）
        /// </summary>
        public int AgreementType { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}

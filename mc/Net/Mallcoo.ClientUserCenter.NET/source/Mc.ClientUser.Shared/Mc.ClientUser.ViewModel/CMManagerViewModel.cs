using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class CMManagerViewModel
    {
        
        /// <summary>
        /// 客户经理账号ID
        /// </summary>
        public long CmsUserID { get; set; }
        /// <summary>
        /// 客户经理账号
        /// </summary>
        public string CmsUserName { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<CMChangeRecordModel> CMChangeRecordList { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CMChangeRecordModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 客户经理ID（变更前）
        /// </summary>
        public long? ManagerIDBefore { get; set; }
        /// <summary>
        /// 客户经理UserID（变更前）
        /// </summary>
        public long? ManagerUserIDBefore { get; set; }
        /// <summary>
        /// 账号（变更前）
        /// </summary>
        public string CmsUserNameBefore { get; set; }

        /// <summary>
        /// 真实姓名（变更前）
        /// </summary>
        public string ManagerRealNameBefore { get; set; }
        /// <summary>
        /// 客户经理ID（变更后）
        /// </summary>
        public long? ManagerIDAfter { get; set; }
        /// <summary>
        /// 客户经理UserID（变更后）
        /// </summary>
        public long? ManagerUserIDAfter { get; set; }
        /// <summary>
        /// 账号（变更后）
        /// </summary>
        public string CmsUserNameAfter { get; set; }
        /// <summary>
        /// 真实姓名（变更后）
        /// </summary>
        public string ManagerRealNameAfter { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}

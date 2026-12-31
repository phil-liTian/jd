using System.Collections.Generic;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 数据权限控制
    /// </summary>
    public class DataPermissionModel
    {
        /// <summary>
        /// 是否开启数据权限控制
        /// </summary>
        public bool IsDataControl { get; set; }

        /// <summary>
        /// 开启控制的系统功能点
        /// </summary>
        public List<int> DataControlList { get; set; }

        /// <summary>
        /// 是否控制数据查看
        /// </summary>
        public bool IsControlQuery { get; set; }

        /// <summary>
        /// 是否控制数据导出
        /// </summary>
        public bool IsControlExport { get; set; }

        /// <summary>
        /// 多少月内不受控制
        /// </summary>
        public int? DataControlByMonth { get; set; }

        /// <summary>
        /// 是否开启隐私字段控制
        /// </summary>
        public bool IsSensitiveFieldControl { get; set; }

        /// <summary>
        /// 需要隐私的字段【数据字典Code】
        /// </summary>
        public List<int> SensitiveFieldList { get; set; }
        /// <summary>
        /// 需要隐私的字段【字段名】
        /// </summary>
        public List<string> SensitiveFieldNameList { get; set; }
        /// <summary>
        /// 是否列表查看脱敏
        /// </summary>
        public bool IsSensitiveFieldQuery { get; set; }

        /// <summary>
        /// 是否数据导出脱敏
        /// </summary>
        public bool IsSensitiveFieldExport { get; set; }

        public DataPermissionModel()
        {
            SensitiveFieldList = new List<int>();
            DataControlList = new List<int>();
        }
    }
}

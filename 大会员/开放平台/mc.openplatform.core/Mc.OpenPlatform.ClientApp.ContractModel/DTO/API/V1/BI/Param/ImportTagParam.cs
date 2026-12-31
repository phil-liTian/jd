using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param
{
    /// <summary>
    /// 项目标签人数查询入参
    /// </summary>
    public class TagListParam : BaseParam
    {
        /// <summary>
        /// 批量标签
        /// </summary>
        public List<ImportTagParam> TagList { get; set; }

    }

    public class ImportTagParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// OpenUserID
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 标签组
        /// </summary>
        public string TagGroup { get; set; }

        /// <summary>
        /// 标签名
        /// </summary>
        public string TagName { get; set; }

        /// <summary>
        /// 标签值
        /// </summary>
        public string TagValue { get; set; }

    }
}

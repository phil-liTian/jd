using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 国际手机代码实体
    /// </summary>
    public class InternationalMobileCodeModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 英文名称
        /// </summary>
        public string ENName { get; set; }
        /// <summary>
        /// 名称(国家或地区)
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 名称缩写(国际域名缩写)
        /// </summary>
        public string AbbreviationName { get; set; }
        /// <summary>
        /// 电话代码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 时差
        /// </summary>
        public string TimeDifference { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetInterMobileCodeRequest : RequestModel
    {
        /// <summary>
        /// 主键集合
        /// </summary>
        public List<long> IDList { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class GetInterMobileCodeResponse : ResponseModel<List<InternationalMobileCodeModel>>
    {

    }
}

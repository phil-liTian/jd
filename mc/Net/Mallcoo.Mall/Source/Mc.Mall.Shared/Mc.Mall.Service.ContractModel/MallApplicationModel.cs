using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{


    /// <summary>
    /// 创建商场申请单
    /// </summary>
    public class MallApplicationModel : RequestModel
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 私有化CRM商场id
        /// </summary>
        public long PrivateCRMMallID { get; set; }
        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        public string MainID { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
    }

    /// <summary>
    /// 创建申请单返回
    /// </summary>
    public class GetMallApplicationResponse : ResponseModel<GetMallApplication>
    { }


    /// <summary>
    /// 
    /// </summary>
    public class GetMallApplication
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }



}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class SysfunctionRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 系统功能枚举
        /// </summary>
        public MSysfunctionList mSysfunction { get; set; }
        
        /// <summary>
        /// 系统功能ID
        /// </summary>
        public long resID { get; set; }
        
        /// <summary>
        /// 系统功能ID集合
        /// </summary>
        public List<long> resIDList { get; set; }
        
        /// <summary>
        /// 要更新的集合
        /// </summary>
        public List<Service.ContractModel.SysfunctionResModel> updateList { get; set; }
        
        /// <summary>
        /// 资源对象
        /// </summary>
        public Service.ContractModel.SysfunctionResModel resObj { get; set; }


    }
}
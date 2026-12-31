using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [修改应用信息接口]参数
    /// </summary>
    public class UpdateAppParam : BaseParam
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 应用logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        /// 是否是基础应用类型
        /// </summary>
        public bool IsBaseType { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public long AppTypeID { get; set; }

        /// <summary>
        /// 应用简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 是否永久有效
        /// </summary>
        public bool IsPerpetual { get; set; }

        /// <summary>
        /// 应用有效开始时间[IsPerpetual等于false时有效]
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 应用有效结束时间[IsPerpetual等于false时有效]
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 作用域集合
        /// </summary>
        public List<string> ScopeList { get; set; }

        /// <summary>
        /// 投放信息集合
        /// </summary>
        public List<PutInInfo_App> PutInfoList { get; set; }
        /// <summary>
        /// 商场权限
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 默认构造函数
        /// </summary>
        public UpdateAppParam()
        {
            ScopeList = new List<string>();
            PutInfoList = new List<PutInInfo_App>();
        }
    }
}

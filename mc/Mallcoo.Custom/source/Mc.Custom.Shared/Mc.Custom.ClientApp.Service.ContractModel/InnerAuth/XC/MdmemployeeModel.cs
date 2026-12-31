using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth.XC
{
    /// <summary>
    /// 外部数据-新城吾悦人员数据
    /// </summary>
    public class MdmemployeeModel
    {
        /// <summary>
        /// 数据状态
        /// </summary>
        public string mdmemployeeDataStatus { get; set; }
        /// <summary>
        /// 职员状态
        /// </summary>
        public string employeeStatus { get; set; }
        /// <summary>
        /// 关系数据状态
        /// </summary>
        public string mdmemporgDatastatus { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 关系表ID
        /// </summary>
        public string emporgID { get; set; }
        /// <summary>
        /// 登录名
        /// </summary>
        public string accountName { get; set; }
        /// <summary>
        /// 雇员表ID
        /// </summary>
        public string employeeId { get; set; }
        /// <summary>
        /// 岗位HID
        /// </summary>
        public string positionHid { get; set; }
        /// <summary>
        /// 组织HID
        /// </summary>
        public string orgHid { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string gender { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string name { get; set; }
    }
}

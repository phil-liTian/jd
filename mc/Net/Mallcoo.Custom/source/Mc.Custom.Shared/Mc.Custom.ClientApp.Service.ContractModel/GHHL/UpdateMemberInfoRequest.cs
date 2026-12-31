using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.GHHL
{
    public class UpdateMemberInfoRequest : BusinessSourceModel
    {
        public string name { get; set; }
        /// <summary>
        /// 有效证件 Remark6
        /// </summary>
        public string idtype { get; set; }
        /// <summary>
        /// 证件号 Remark7
        /// </summary>
        public string idno { get; set; }
        public string gender { get; set; }
        public string birthdayyear { get; set; }
        public string birthdaymonth { get; set; }
        public string birthday { get; set; }
        public string city { get; set; }
        public string cityCodes { get; set; }
        public string email { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public string marital { get; set; }
        /// <summary>
        /// 我是 爸爸/妈妈 Remark8 废弃
        /// </summary>
        public string childparent { get; set; }
        ///// <summary>
        ///// 宝贝生日 Remark9
        ///// </summary>
        //public string childbirthday { get; set; }
        /// <summary>
        /// 宝贝出生月 Remark9
        /// </summary>
        public string childbirthdaymonth { get; set; }
        /// <summary>
        /// 宝贝出生年
        /// </summary>
        public string childbirthdayyear { get; set; }
        /// <summary>
        /// 宝贝性别
        /// </summary>
        public string childgender { get; set; }
        /// <summary>
        /// 感兴趣的活动 Remark2
        /// </summary>
        public string likeevent { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{ 
    public class IdCardOcrModel
    {
        /// <summary>
        /// 0为正面
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 正背面描述
        /// </summary>
        public string TypeDesc { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 身份证号码
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 住址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// 民族
        /// </summary>
        public string Nationality { get; set; }

        /// <summary>
        /// 证件有效期 type为1，ji时有数据，以上字段为type=0 时候才有
        /// </summary>
        public string ValidDate { get; set; }
    }
}

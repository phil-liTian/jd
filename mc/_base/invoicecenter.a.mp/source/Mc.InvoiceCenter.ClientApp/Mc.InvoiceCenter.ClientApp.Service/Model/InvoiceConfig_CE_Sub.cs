using Mc.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    public class InvoiceConfig_CE_Sub: InvoiceConfig_CE
    {
        /// <summary>
        /// 地区编码
        /// </summary>
        public string RegionCode { get; set; }
        /// <summary>
        /// 法人名称
        /// </summary>
        public string LegalName { get; set; }
        /// <summary>
        /// 城市名称
        /// </summary>
        public string CityName { get; set; }
        /// <summary>
        /// 联系邮箱
        /// </summary>
        public string LinkEmail { get; set; }
        /// <summary>
        /// 照片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 照片Base64
        /// </summary>
        public string PhotoBase64 { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankName { get; set; }
    }
}

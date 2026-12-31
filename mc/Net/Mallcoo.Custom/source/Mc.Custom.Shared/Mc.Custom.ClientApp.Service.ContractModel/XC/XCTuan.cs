using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class XCTuan
    {
        /// <summary>
        /// 商品id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商品图片
        /// </summary>
        public string PhotoDefault { get; set; }
        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public decimal Bonus { get; set; }
    }

    public class XCTuan_m
    {
        /// <summary>
        /// 
        /// </summary>
        public long page { get; set; }
        public List<XCTuan> ProducList { get; set; }
        public object ProductDetail { get; set; }
    }
}

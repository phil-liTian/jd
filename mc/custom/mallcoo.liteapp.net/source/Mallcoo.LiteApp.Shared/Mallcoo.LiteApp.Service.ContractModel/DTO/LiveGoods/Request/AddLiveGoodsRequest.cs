using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class AddLiveGoodsRequest : RequestBase
    {
        /// <summary>
        /// 业务系统Id
        /// </summary>
        public string System { get; set; }

        public long BusinessId { get; set; }
        
        public string CoverImgFileUrl { get; set; }

        /// <summary>
        /// 商品名称，最长17个汉字，1个汉字相当于2个字符
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 价格类型，1：一口价，2：价格区间，3：显示折扣价；
        /// 1：一口价，只需要传入price，price2不传；
        /// 2：价格区间，price字段为左边界，price2字段为右边界，price和price2必传。
        /// 3：折扣价，price字段为原价，price2字段为现价， price和price2必传
        /// </summary>
        public int PriceType { get; set; }

        /// <summary>
        /// 数字，最多保留两位小数，单位元
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 数字，最多保留两位小数，单位元
        /// </summary>
        public double Price2 { get; set; }

        /// <summary>
        /// 商品详情页的小程序路径
        /// </summary>
        public string Url { get; set; }

        public string Operator { get; set; }
    }
}

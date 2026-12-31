using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis
{
    public class GetShopInfoListResponse : ResponseModel<IEnumerable<ShopInfoListItemModel>>
    {

    }

    public class ShopInfoListItemModel1
    {
        public long ShopID { get; set; }
        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 开业时间
        /// </summary>
        public string OpenDate { get; set; }
        /// <summary>
        /// 店铺建筑面积
        /// </summary>
        public string AtructureArea { get; set; }
        /// <summary>
        /// 一级业态
        /// </summary>
        public string Commercial_1 { get; set; }
        /// <summary>
        /// 二级业态
        /// </summary>
        public string Commercial_2 { get; set; }
        /// <summary>
        /// 三级业态
        /// </summary>
        public string Commercial_3 { get; set; }
        /// <summary>
        /// 过去12个月平均营业额
        /// </summary>
        public double AvgAmount { get; set; }
        /// <summary>
        /// 过去12个月的平均坪效
        /// </summary>
        public double Custommeasure { get; set; }
        /// <summary>
        /// 过去12个月所属三级业态的月均坪效
        /// </summary>
        public double Commercial_3_Custommeasure { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.LKF
{
    public class QueryConsumeResponse : ResponseModel<List<VipSaleItem>>
    {

    }
    public class VipSaleItem
    {
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime SaleTime { get; set; }
        /// <summary>
        /// 消费门店
        /// </summary>
        public string StoreName { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        public string DeptName { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ArticleName { get; set; }
        /// <summary>
        /// 消费数量
        /// </summary>
        public double SaleNum { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double SaleMoney { get; set; }
        /// <summary>
        /// 获得积分
        /// </summary>
        public double GainedCent { get; set; }
    }
}

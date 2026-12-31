using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message.Mg
{
    /// <summary>
    /// 消息模板 下单消息内容Model
    /// </summary>
    public class OrderMessageMv
    {
        /// <summary>       
        /// 标题        
        /// </summary>      
        public string Title { get; set; }

        /// <summary>
        /// OrderID
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>   
        /// 订单编号    
        /// </summary>      
        public string OrderNo { get; set; }
        /// <summary>   
        /// 商品名称    
        /// </summary>      
        public string ProductName { get; set; }
        /// <summary>   
        /// 订单金额    
        /// </summary>      
        public string OrderAmount { get; set; }
        /// <summary>   
        /// 付款状态    
        /// </summary>      
        public string PayStatus { get; set; }
        /// <summary>   
        /// 付款时间    
        /// </summary>      
        public string PayTime { get; set; }
        /// <summary>   
        /// 其他备注    
        /// </summary>      
        public string Remark { get; set; }

    }
}

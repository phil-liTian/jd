using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message.Mg
{
    /// <summary>
    /// 消息模板 退单或申请售后消息内容Model
    /// </summary>
    public class ReturnOrderMessageMv
    {
        /// <summary>      
        /// 标题       
        /// </summary>    
        public string Title { get; set; }
        /// <summary>  
        /// 售后类型   
        /// </summary>    
        public string AftersaleType { get; set; }
        /// <summary>  
        /// 售后商品   
        /// </summary>    
        public string ProductName { get; set; }
        /// <summary>  
        /// 订单编号   
        /// </summary>    
        public string OrderNo { get; set; }
        /// <summary>
        /// 订单orderId
        /// </summary>
        public long orderId { get; set; }

        /// <summary>  
        /// 退单编号   
        /// </summary>    
        public long ReturnOrderId { get; set; }
        /// <summary>  
        /// 申请时间   
        /// </summary>    
        public string ApplyTime { get; set; }
        /// <summary>  
        /// 其他备注   
        /// </summary>    
        public string Remark { get; set; }

    }
}

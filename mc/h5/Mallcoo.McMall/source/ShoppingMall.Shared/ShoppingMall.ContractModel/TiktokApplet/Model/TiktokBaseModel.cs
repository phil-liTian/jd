using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Model
{
    /// <summary>
    /// 抖音预下单节点返回结果
    /// </summary>
    public class TiktokBaseModel<T>
    {
        /// <summary>
        /// 状态码 0 表示业务处理成功
        /// </summary>
        public int err_no { get; set; } = 0;

        /// <summary>
        /// 错误提示信息
        /// </summary>
        public string err_tips { get; set; }

        /// <summary>
        /// 返回数据信息
        /// </summary>
        public T data {  get; set; }
    }
}

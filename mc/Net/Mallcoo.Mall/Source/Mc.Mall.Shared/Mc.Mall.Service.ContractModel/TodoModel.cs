using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 根据商户ID获取待处理事项 入参
    /// </summary>
    public class GetTodoRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

    }

    /// <summary>
    /// 
    /// </summary>
    public class TodoResponse : ResponseModel<GetTodoResponse>
    {

    }

    /// <summary>
    /// 根据商户ID获取待处理事项 出参
    /// </summary>
    public class GetTodoResponse
    {
      
        public long Count { get; set; }

        public IList<GetTodo> TodoList{ get; set; }
    }
    /// <summary>
    /// 待处理事项参数
    /// </summary>
    public class GetTodo
    {
        /// <summary>
        public string Name { get; set; }

        /// <summary>
        /// 待处理跳转地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 待处理数量
        /// </summary>
        public long Count { get; set; }
    }
}

namespace Mc.OpenPlatform.Aigc.WebApi.Core
{
    /// <summary>
    /// 获取aigc接口入参
    /// </summary>
    public class GetChatRequest
    {
        /// <summary>
        /// 场景Id
        /// </summary>
        public string ScenarioIdNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public string SessionID { get; set; }


        /// <summary>
        /// 业务数据
        /// </summary>
        public string ExtraData { get; set; }

        /// <summary>
        /// 业务prompt
        /// </summary>
        public List<PromptModel> UserPromptList { get; set; }

        /// <summary>
        /// 用户输入
        /// </summary>
        public List<PromptModel> InputList { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 控制模型应该如何响应函数调换，和场景配置超参里面functionCall 是同一字段。优先使用接口传的functionCall。
        /// </summary>
        public string FunctionCall { get; set; }

        
        /// <summary>
        /// functions 函数名称，名称和场景配置function配置里面的名称做匹配
        /// </summary>
        public IEnumerable<string> FunctionsNameList { get; set; }

        /// <summary>
        /// 工具名称集合
        /// </summary>
        public List<ToolNameModel> ToolNameList { get; set; } // 新增

        /// <summary>
        /// 工具调用方式
        /// </summary>
        public string ToolChoice { get; set; } // 新增

        /// <summary>
        /// 工具历史调用结果集合（带方法返回值的）
        /// </summary>
        public List<ToolHistory> ToolHistoryList { get; set; } // 新增

        
        /// <summary>
        /// 调用类别 1:业务调用 2:调试调用 3:重试调用
        /// </summary>
        public int InvokeType { get; set; } = 1;

        public GetChatRequest()
        {
            UserPromptList = new List<PromptModel>();
            InputList = new List<PromptModel>();
        }
    }

    /// <summary>
    /// 工具名称入参Model
    /// </summary>
    public class ToolNameModel
    {
        /// <summary>
        /// 工具类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 工具名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 工具调用历史DTO
    /// </summary>
    public class ToolHistory
    {
        /// <summary>
        /// 工具ID
        /// </summary>
        public string ToolCallId { get; set; }

        /// <summary>
        /// 工具名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
    }

}

namespace Mc.Custom.MP.Models.Lease
{
    /// <summary>
    /// 
    /// </summary>
    public class ReceiveResponse
    {
        /// <summary>
        /// 返回代码
        /// </summary>
        public int m { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string e { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ReceiveResponse<T>
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        public T d { get; set; }
        /// <summary>
        /// 返回代码
        /// </summary>
        public int m { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string e { get; set; }
    }
}

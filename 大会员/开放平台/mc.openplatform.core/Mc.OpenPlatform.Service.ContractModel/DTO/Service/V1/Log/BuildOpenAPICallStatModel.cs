namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Log
{
    /// <summary>
    /// TSP 触发一次调用量汇总的结果。一次调用最多封闭一个小时。
    /// </summary>
    public class BuildOpenAPICallStatModel
    {
        /// <summary>
        /// 本次是否写入了统计表。
        /// </summary>
        public bool Processed { get; set; }

        /// <summary>
        /// 本次封闭的小时，格式 yyyyMMddHH。未处理时为空。
        /// </summary>
        public string StatHour { get; set; }

        /// <summary>
        /// 该小时的请求总次数。
        /// </summary>
        public long CallCount { get; set; }

        /// <summary>
        /// 该小时写入的行数，一行是一个 AppID + APIName。
        /// </summary>
        public int RowCount { get; set; }

        /// <summary>
        /// 当前已封闭到的小时。
        /// </summary>
        public string LastSealedHour { get; set; }
    }
}

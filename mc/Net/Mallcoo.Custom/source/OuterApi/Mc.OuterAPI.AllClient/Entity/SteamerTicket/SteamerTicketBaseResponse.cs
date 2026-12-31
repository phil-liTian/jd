namespace Mc.Invite.AllAPIClient.Entity
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SteamerTicketBaseResponse
    {
        /// <summary>
        /// 业务状态码
        /// </summary>
        public int bizCode { get; set; }
        /// <summary>
        ///  业务信息
        /// </summary>
        public string msg { get; set; }

        public string data { get; set; }

    }
}

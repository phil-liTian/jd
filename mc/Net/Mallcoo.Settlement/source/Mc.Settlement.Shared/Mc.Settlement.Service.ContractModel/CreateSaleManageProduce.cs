namespace Mc.Settlement.Service.ContractModel
{

    #region CreateSaleManageProduce
    /// <summary>
    /// 创建销控计费产品子项资金池配置请求参数
    /// </summary>
    public class CreateSaleManageProduceRequest : RequestModel, IRequestValidate
    {
        /// <summary>
        /// 销控销控产品ID
        /// </summary>
        public string ProdID { get; set; }

        /// <summary>
        /// 销控产品编号
        /// </summary>
        public string ProdCode { get; set; }
        /// <summary>
        /// 销控产品名称
        /// </summary>
        public string ProdName { get; set; }
        /// <summary>
        /// 销控产品子项ID
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        /// 销控产品子项名称
        /// </summary>
        public string ProdSubName { get; set; }
        
        /// <summary>
        /// 销控产品权重
        /// </summary>
        public int ProdWeight { get; set; }

        /// <summary>
        /// 验证参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (string.IsNullOrEmpty(ProdID)) { return false; }
            if (string.IsNullOrEmpty(ProdCode)) { return false; }
            if (string.IsNullOrEmpty(ProdName)) { return false; }
            if (string.IsNullOrEmpty(ProdSubID)) { return false; }
            if (string.IsNullOrEmpty(ProdSubName)) { return false; }
            return true;
        }
    }
    #endregion
}

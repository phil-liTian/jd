namespace ShoppingMall.Enum.BatchCustom
{
    /// <summary>
    /// 分销侧开票状态
    /// </summary>
    public enum DrpInvoiceStatusEnum
    {
        /// <summary>
        /// 无需开票
        /// </summary>
        None = 0,

        /// <summary>
        /// 待开票
        /// </summary>
        Uninvoiced = 1,

        /// <summary>
        /// 已开票
        /// </summary>
        Invoiced = 2,
    }
}

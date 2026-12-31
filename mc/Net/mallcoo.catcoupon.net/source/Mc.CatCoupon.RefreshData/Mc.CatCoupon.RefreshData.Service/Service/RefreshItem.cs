namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 分页取出的一条记录（主键 + 商场ID），用于判断该记录是否需要处理
    /// </summary>
    public class RefreshItem<TKey>
    {
        /// <summary>主键</summary>
        public TKey Id { get; set; } = default!;

        /// <summary>记录当前所属商场ID</summary>
        public long MallId { get; set; }
    }
}

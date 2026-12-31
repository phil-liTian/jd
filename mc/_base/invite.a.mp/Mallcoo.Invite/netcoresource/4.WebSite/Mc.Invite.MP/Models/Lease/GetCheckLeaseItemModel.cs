using Mc.Custom.Entity.Lease;

namespace Mc.Custom.MP.Models.Lease
{
    public class GetCheckLeaseItemModel
    {
        /// <summary>
        /// 
        /// </summary>
        public List<StockAddress> stock { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool isSoonRemand { get; set; }

    }
}

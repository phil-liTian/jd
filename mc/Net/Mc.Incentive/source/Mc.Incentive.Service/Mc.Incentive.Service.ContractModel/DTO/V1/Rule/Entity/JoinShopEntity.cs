namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 参与商家
    /// </summary>
    public class JoinShopEntity
    {
        /// <summary>
        ///商家ID(SP_Mall.Shop._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称(SP_Mall.Shop.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo(SP_Mall.Shop.Logo)
        /// </summary>
        public string Logo { get; set; }
    }
}
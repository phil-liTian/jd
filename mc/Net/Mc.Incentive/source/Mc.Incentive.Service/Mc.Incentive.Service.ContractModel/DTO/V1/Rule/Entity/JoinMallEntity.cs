namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 参与商场
    /// </summary>
    public class JoinMallEntity
    {
        /// <summary>
        ///商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场名称(SP_Mall.Mall.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商场Logo(SP_Mall.Mall.Logo)
        /// </summary>
        public string Logo { get; set; }
    }
}
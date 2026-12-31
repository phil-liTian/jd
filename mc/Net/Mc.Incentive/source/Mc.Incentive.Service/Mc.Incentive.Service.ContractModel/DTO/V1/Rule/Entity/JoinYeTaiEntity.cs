namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 参与业态
    /// </summary>
    public class JoinYeTaiEntity
    {
        /// <summary>
        /// 商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        
        /// <summary>
        /// 业态ID(SP_Mall.MallCategory._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 业态名称(SP_Mall.MallCategory.Name)
        /// </summary>
        public string Name { get; set; }
    }
}
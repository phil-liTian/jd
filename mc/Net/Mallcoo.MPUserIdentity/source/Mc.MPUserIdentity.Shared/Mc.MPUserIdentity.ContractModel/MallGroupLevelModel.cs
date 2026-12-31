namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 商场集团子集团分级表
    /// </summary>
    public class MallGroupLevelModel
    {
        /// <summary>
        /// 层级的ID  集团或子集团或商场
        /// </summary>
        public long? ID { get; set; }
        /// <summary>
        /// 层级 1=集团 2=子集团 3=商场
        /// </summary>
        public int Level { get; set; }
        /// <summary>
        /// 父级ID
        /// </summary>
        public long? PID { get; set; }
        /// <summary>
        /// 层级实例的Name
        /// </summary>
        public string Name { get; set; }
    }
}
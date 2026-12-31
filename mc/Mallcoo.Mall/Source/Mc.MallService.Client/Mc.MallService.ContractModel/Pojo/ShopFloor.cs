using System.Runtime.Serialization;

namespace Mc.MallService.ContractModel.Pojo
{
    /// <summary>
    /// 商家楼层信息
    /// </summary>
    [DataContract]
    public class ShopFloor
    {
        /// <summary>
        /// 楼层系统id
        /// </summary>
        [DataMember(Name = "floorId")]
        public int floorId { get; set; }

        /// <summary>
        ///  所在楼层
        /// </summary>
        [DataMember(Name = "florName")]
        public string FlorName { get; set; }

        /// <summary>
        ///  铺位号
        /// </summary>
        [DataMember(Name = "doorNo")]
        public string DoorNo { get; set; }

        /// <summary>
        /// 室内定位坐标X
        /// </summary>
        [DataMember(Name = "innerLocationX")]
        public double InnerLocationX { get; set; }

        /// <summary>
        ///  室内定位坐标Y
        /// </summary>
        [DataMember(Name = "innerLocationY")]
        public double InnerLocationY { get; set; }

        /// <summary>
        ///  平面图中区域ID
        /// </summary>
        [DataMember(Name = "mapAreaId")]
        public string MapAreaId { get; set; }

        /// <summary>
        ///  是否删除
        /// </summary>
        [DataMember(Name = "delLoc")]
        public bool DelLoc { get; set; }
    }
}

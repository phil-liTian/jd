using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model
{
    /// <summary>
    /// 寻车（车牌&车位）
    /// </summary>
    public class CarLocation
    {
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public int FloorID { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// SVG地图ID
        /// </summary>
        //public string MapAreaID { get; set; }

        /// <summary>
        /// 区域（A区、B区、C区）
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车位号
        /// </summary>
        public string SpaceNo { get; set; }

        /// <summary>
        /// 停车图片
        /// </summary>
        public string CarImage { get; set; }
    }
}

using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 停车场功能按钮
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkingButton
    {
        /// <summary>
        /// 按钮链接
        /// </summary>
        public string ButtonUrl { get; set; }

        /// <summary>
        ///功能
        /// </summary>
        public ParkingButtonDict Function { get; set; }

        /// <summary>
        /// 二级功能
        /// </summary>
        public ParkingButtonDict SubFunction { get; set; }

        /// <summary>
        /// 页面属性
        /// </summary>
        public ParkingButtonDict PageAttribute { get; set; }

        /// <summary>
        /// 按钮名称
        /// </summary>
        public string ButtonDefaultName { get; set; }

        /// <summary>
        /// 按钮显示名称
        /// </summary>
        public string ButtonShowName { get; set; }

        /// <summary>
        /// 按钮的小图标
        /// </summary>
        public string ButtonIcon { get; set; }

        /// <summary>
        /// 按钮排序权重
        /// </summary>
        public int ButtonSort { get; set; }

        /// <summary>
        /// 按钮是否使用
        /// </summary>
        public bool IsUsed { get; set; }

        /// <summary>
        /// 停车功能按钮类型
        /// </summary>
        public ParkingBuutonType ParkingButtonType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ParkingButton()
        {
            ButtonSort = 1;//默认排序序号为1
            IsUsed = false;//默认是否启用为不启用
            ParkingButtonType = ParkingBuutonType.ParkingReserve;
        }
    }
}

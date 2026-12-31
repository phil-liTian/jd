using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YDYun
{
    /// <summary>
    /// 楼层扫码送积分请求
    /// </summary>
    public class UserCheckInRequest : CommonRequest
    {
        /// <summary>
        /// 楼层
        /// </summary>
        public int Floor { get; set; }
    }

    public class ClockInPointResponse : ResponseModel<ClockInPointModel>
    {

    }
    public class ClockInPointModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 赠送积分
        /// </summary>
        public long PresentExp { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 按钮文字
        /// </summary>
        public string ButtonText { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string ButtonUrl { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 广告图片
        /// </summary>
        public string ADImage { get; set; }

        /// <summary>
        /// 广告链接
        /// </summary>
        public string ADUrl { get; set; }

    }

    public class EquipmentRequest : CommonRequest
    {
        public int EID { get; set; }
    }
    public class EquipmentResponse : ResponseModel<EquipmentModel>
    {

    }
    public class EquipmentModel
    {
        /// <summary>
        /// 设备介绍ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 图片
        /// </summary>
        public string ImageURL { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 是否支持故障保修
        /// </summary>
        public bool IsShowFault { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 广告图片
        /// </summary>
        public string ADImage { get; set; }

        /// <summary>
        /// 广告链接
        /// </summary>
        public string ADUrl { get; set; }
        
    }
}

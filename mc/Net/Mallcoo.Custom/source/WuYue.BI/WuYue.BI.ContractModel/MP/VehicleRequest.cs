using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.MP
{
    /// <summary>
    /// 进出明细查询
    /// </summary>
    public class EntryAndExitRequest : PageRequestModel
    {
        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 进场时间
        /// </summary>
        public DateTime? InTimeStart { get; set; }

        /// <summary>
        /// 进场时间
        /// </summary>
        public DateTime? InTimeEnd { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime? OutTimeStart { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime? OutTimeEnd { get; set; }

        /// <summary>
        /// 用户手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 是否员工
        /// </summary>
        public bool? IsEmployee { get; set; }

        /// <summary>
        /// 是否商户
        /// </summary>
        public bool? IsShop { get; set; }

        /// <summary>
        /// 停车类型  1：临停 2：月租 3：特殊车辆
        /// </summary>
        public int? ParkingType { get; set; }
    }



    public class CarNoCorrectRequest : PageRequestModel
    {
        /// <summary>
        /// 位置 1：进口 2：出口
        /// </summary>
        public int? Place { get; set; }

        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? CorTimeStart { get; set; }
        public DateTime? CorTimeEnd { get; set; }
    }


    public class AbnormalReleaseRequest : PageRequestModel
    {
        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime? OutTimeStart { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime? OutTimeEnd { get; set; }
    }
}

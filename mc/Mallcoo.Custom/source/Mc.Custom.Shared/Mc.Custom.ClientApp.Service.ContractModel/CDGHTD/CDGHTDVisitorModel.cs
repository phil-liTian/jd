using Mc.Custom.Enum.CDGHTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CDGHTD
{
    public class CDGHTDVisitorRequest : BaseMallIdRequest
    {
        //会员ID
        public long ID { get; set; }
        public long UID { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string IDcard { get; set; }
        public string DepartName { get; set; }
        public int DepartId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public VisitorReason VisitorReason { get; set; }
        public PersonType PersonType { get; set; }
        public string VisitQrCode { get; set; }
        public string Avatar { get; set; }
    }
    public class CDGHTDManageSongOrderRequest : BaseMallIdRequest
    {
        public long ID { get; set; }
        public string CouponRuleNo { get; set; }
        public string VCode { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        public string SongID { get; set; }
        public string SongTitle { get; set; }
        /// <summary>
        /// 歌曲状态
        /// </summary>
        public int SongStatus { get; set; }
    }
    public class CDGHTDVisitorPageRequest : BaseMallIdRequest
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class CDGHTDVisitorModel
    {
        public long ID { get; set; }
        public long UID { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string IDcard { get; set; }
        public string DepartName { get; set; }
        public string DepartId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public VisitorReason VisitorReason { get; set; }
        public PersonType PersonType { get; set; }

    }

    public class EmployeeJsonModel
    {
        //false 未删除  true已删除
        public bool IsDelete { get; set; }
        public string EmployeeName { get; set; }
        public string Phone { get; set; }
        public DateTime Invalidate { get; set; }
        public int SysNo { get; set; }
    }
    public class DepartJsonModel
    {
        public int DepartId { get; set; }
        public string Name { get; set; }
        public bool Status { get; set; }
    }
    public class DepartModel
    {
        public int DepartId { get; set; }
        public string DepartName { get; set; }

    }
    public class CDGHTDVisitorResponse : ResponseModel<List<CDGHTDVisitorModel>>
    {

    }

    public class CDGHTDManageSongOrderModel
    {
        public long ID { get; set; }
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string VCode { get; set; }
        public string CouponName { get; set; }
        public string SongID { get; set; }
        public string SongTitle { get; set; }
        /// <summary>
        /// 歌曲状态
        /// </summary>
        public int SongStatus { get; set; }
        public long MallID { get; set; }

        public int UseCouponState { get; set; }

    }

    public class CDGHTDManageSongModel
    {
        public List<CDGHTDManageSongOrderModel> SongOrders { get; set; }
        public CDGHTDSongConfigModel Config { get; set; }
    }
    public class CDGHTDSongConfigModel
    {
        public string StartTime
        {
            get
            {
                return ConfigStartTime.ToString("HH:mm");
            }
        }
        public string EndTime
        {
            get
            {
                return ConfigEndTime.ToString("HH:mm");
            }
        }
        public DateTime ConfigStartTime { get; set; }
        public DateTime ConfigEndTime { get; set; }
        public bool IsEnable
        {
            get
            {
                var now = DateTime.Now.ToString("HH:mm:ss");
                var startTime = ConfigStartTime.ToString("HH:mm:ss");
                var endTime = ConfigEndTime.ToString("HH:mm:ss");
                if (Convert.ToDateTime(now) < Convert.ToDateTime(startTime) || Convert.ToDateTime(now) > Convert.ToDateTime(endTime))
                    return false;
                return true;
            }
        }
    }

}

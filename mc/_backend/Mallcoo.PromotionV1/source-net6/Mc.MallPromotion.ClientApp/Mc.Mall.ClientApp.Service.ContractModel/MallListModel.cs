using Mc.Mall.Entity;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 商场列表
    /// </summary>
    public class MallListModel
    {
        /// <summary>
        /// 商场mallID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商场图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商场地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location { get; set; }

    }

    public class GetMallListRequest : RequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// APPID
        /// </summary>
        public long ProjectAPPID { get; set; } 

        /// <summary>
        /// 是否是同一个APPID
        /// </summary>
        public int IsSameAPPID { get; set; }
    }

    public class GetMallListModel
    {
        public long ProjectConfigID { get; set; }

        public List<MallListModel> MallList { get; set; }

        public GetMallListModel()
        {
            MallList = new List<MallListModel>();
        }
    }

    public class GetMallListResponse : ResponseModel<GetMallListModel>
    {

    }
}

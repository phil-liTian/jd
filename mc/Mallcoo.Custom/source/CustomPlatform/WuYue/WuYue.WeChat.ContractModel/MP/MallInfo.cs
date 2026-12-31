using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.MP
{
    public class MallInfoRequest : RequestModel
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        public string MallName { get; set; }
        public string PinYin { get; set; }
        /// <summary>
        /// 是否有订阅号
        /// </summary>
        public bool HasSub { get; set; }
        /// <summary>
        /// 订阅号
        /// </summary>
        public string SubAppID { get; set; }
        /// <summary>
        /// 订阅号
        /// </summary>
        public string SubAppSecret { get; set; }
    }

    public class MallInfoResponse : ResponseModel<MallInfoModel>
    {

    }
    public class MallInfoListRequest : PageRequestModel
    {
    public List<long> MallIDs { get; set; }

    }
    public class MallInfoListResponse : PageResponseModel<MallInfoModel> { }

    public class MallInfoModel
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        public string MallName { get; set; }
        public string PinYin { get; set; }

        /// <summary>
        /// 是否有订阅号
        /// </summary>
        public bool HasSub { get; set; }
        /// <summary>
        /// 订阅号
        /// </summary>
        public string SubAppID { get; set; }
        /// <summary>
        /// 订阅号
        /// </summary>
        public string SubAppSecret { get; set; }


        public long CreatorID { get; set; }
        public string Creator { get; set; }
        public DateTime CreateTime { get; set; }
        public long UpdatorID { get; set; }
        public string Updator { get; set; }
        public DateTime? UpdateTime { get; set; }
    }
}

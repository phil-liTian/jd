using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class PointRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 积分特征码
        /// </summary>
        public string FN { get; set; }
        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 定制类型
        /// </summary>
        public string CustomType { get; set; } = "";

        /// <summary>
        /// 扩展字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 辅助字段
        /// </summary>
        [JsonIgnore]
        public ClientUser.Service.ContractModel.MallCardCModel card { get; set; }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("MallID:{0},CustomType:{1}", MallID, CustomType);
        }
    }

    public class PointResponseModel
    {
        /// <summary>
        /// 添加的积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 当前的积分
        /// </summary>
        public double CurrentBonus { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string CallBack { get; set; } = "";
    }

    public class GetBonusListRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public DateTime? Date { get; set; } = null;
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class QueryTotalBonusRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }
    }
}

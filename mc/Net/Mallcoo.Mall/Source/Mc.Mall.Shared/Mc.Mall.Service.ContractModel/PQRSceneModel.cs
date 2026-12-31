using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 带参二维码列表
    /// </summary>
    public class PQRSceneListModel
    {
        /// <summary>
        ///ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 场景名称
        /// </summary>
        public dynamic Scene { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public PQRBusinessType BusinessType { get; set; }

    }

    /// <summary>
    /// 获取带参二维码列表入参
    /// </summary>
    public class PQRSceneRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; } = 1;

        /// <summary>
        /// 页面大小
        /// </summary>
        public int pageSize { get; set; } = 0;
    }

    public class PQRSceneListResponse
    {
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; } = 0;

        /// <summary>
        /// 带参二维码列表
        /// </summary>
        public List<PQRSceneListModel> PQRSceneList { get; set; }
        
    }

    /// <summary>
    /// 获取带参二维码列表返回值
    /// </summary>
    public class PQRSceneResponse : ResponseModel<PQRSceneListResponse>
    {

    }



}

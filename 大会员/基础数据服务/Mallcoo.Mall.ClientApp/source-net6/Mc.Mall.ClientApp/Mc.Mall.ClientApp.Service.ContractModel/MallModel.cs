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
    /// 商场
    /// </summary>
    public class MallModel
    {
        public long ID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 所在区县
        /// </summary>
        public string District { get; set; }

        /// <summary>
        ///联系电话
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        ///LOGO
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///商城图片
        /// </summary>        
        public string Photo { get; set; }

        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 商场类型（1.正式，2.测试）
        /// </summary>
        public int MallType { get; set; }

        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location { get; set; }
    }

    public class GetMallRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class GetMallResponse : ResponseModel<MallModel>
    {
    }

    public class MallNameModel
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName;
    }

    public class GetMallNameResponse : ResponseModel<MallNameModel>
    {
    }
}

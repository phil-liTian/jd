using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    //
    // 摘要:
    //     获取商户列表数据请求
    public class GetShopListRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     页数
        public int pageIndex { get; set; }
        //
        // 摘要:
        //     页大小
        public int pageSize { get; set; }

        //
        // 摘要:
        //     商场ID
        public long mallId { get; set; }
        ////
        //// 摘要:
        ////     楼层ID
        //public int? floorId { get; set; }
        ////
        //// 摘要:
        ////     街区ID
        //public int? blockId { get; set; }
        ////
        //// 摘要:
        ////     一级业态ID
        //public int? commercialTypeId { get; set; }
        //
        // 摘要:
        //     按关键字搜索
        public string keywords { get; set; }

        /// <summary>
        /// 状态列表
        /// </summary>
        public List<int> statusList { get; set; }

        /// <summary>
        /// 商户模式 1|实体商户， 2|虚拟商户
        /// </summary>
        public List<int> shopModeList { get; set; }

        /// <summary>
        /// 商户类型列表 1|普通商户，非餐饮影院ktv 2|餐饮 3|影院 4|KTV 5|冰场
        /// </summary>
        public List<int> shopTypeList { get; set; }

        /// <summary>
        /// 商户id列表
        /// </summary>
        public List<long> shopIdList { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{mallId},key:{keywords}";
        }
    }
}

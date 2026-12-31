using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 商场街区和楼层
    /// </summary>
    public class BlockAndFloorModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 街区
        /// </summary>
        public List<BlockModel> BlockList { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public List<FloorModel> FloorList { get; set; }

        /// <summary>
        /// 所有街区楼层合并汇总，同Floorid只保留一个
        /// </summary>
        public List<FloorModel> AllBFloorList { get; set; }
    }

    /// <summary>
    /// 街区
    /// </summary>
    [Serializable]
    public class BlockModel
    {
        /// <summary>
        /// 街区编号
        /// </summary>
        public int ID;

        /// <summary>
        /// 街区名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 街区简介
        /// </summary>
        public string Description;

        /// <summary>
        /// 楼层列表
        /// </summary>
        public List<FloorModel> FloorList;
    }

    /// <summary>
    /// 楼层
    /// </summary>
    [Serializable]
    public class FloorModel
    {
        /// <summary>
        /// 楼层编号
        /// </summary>
        public int ID;

        /// <summary>
        /// 楼层
        /// </summary>
        public string Name;

        /// <summary>
        /// 楼层业态，多个以/分隔
        /// </summary>
        public string Tag;
    }

    #region 获取列表
    /// <summary>
    /// 街区楼层列表参数
    /// </summary>
    public class GetBlockAndFloorRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallID.ToString();
        }
    }

    /// <summary>
    /// 街区楼层列表结果
    /// </summary>
    public class GetBlockAndFloorResponse : ResponseModel<BlockAndFloorModel>
    {

    }

    /// <summary>
    /// 街区
    /// </summary>
    public class GetBlockResponse : ResponseModel<List<BlockModel>>
    {

    }
    #endregion
}

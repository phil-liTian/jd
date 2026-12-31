using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.ContractModel
{
    ///// <summary>
    ///// 商场街区和楼层
    ///// </summary>
    //public class BlockAndFloorCModel
    //{
    //    /// <summary>
    //    /// 自增主键
    //    /// </summary>
    //    public long ID { get; set; }

    //    /// <summary>
    //    /// 街区
    //    /// </summary>
    //    public List<BlockCModel> BlockList { get; set; }

    //    /// <summary>
    //    /// 楼层
    //    /// </summary>
    //    public List<FloorCModel> FloorList { get; set; }
    //}

    ///// <summary>
    ///// 街区
    ///// </summary>
    //[Serializable]
    //public class BlockCModel
    //{
    //    /// <summary>
    //    /// 街区编号
    //    /// </summary>
    //    public int ID;

    //    /// <summary>
    //    /// 街区名称
    //    /// </summary>
    //    public string Name;

    //    /// <summary>
    //    /// 街区名称
    //    /// </summary>
    //    public string Description;

    //    /// <summary>
    //    /// 楼层列表
    //    /// </summary>
    //    public List<FloorCModel> FloorList;
    //}

    ///// <summary>
    ///// 楼层
    ///// </summary>
    //[Serializable]
    //public class FloorCModel
    //{
    //    /// <summary>
    //    /// 楼层编号
    //    /// </summary>
    //    public int ID;

    //    /// <summary>
    //    /// 楼层
    //    /// </summary>
    //    public string Name;

    //    /// <summary>
    //    /// 楼层业态，多个以/分隔
    //    /// </summary>
    //    public string Tag;
    //}

    //#region 获取列表
    ///// <summary>
    ///// 街区楼层列表参数
    ///// </summary>
    //public class GetBlockAndFloorRequest : RequestModel
    //{
    //    public long MallID { get; set; }
    //}

    ///// <summary>
    ///// 街区楼层列表结果
    ///// </summary>
    //public class GetBlockAndFloorResponse : ResponseModel<BlockAndFloorCModel>
    //{

    //}
    //#endregion
}

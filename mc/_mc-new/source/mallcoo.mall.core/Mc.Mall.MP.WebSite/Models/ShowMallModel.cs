using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 商场
    /// </summary>
    public class ShowMallModel
    {
        public long TypeID { get; set; }

        public long ID { get; set; }

        public string Name { get; set; }
    }

    public class ShowMallGroupModel
    {

        public long ID { get; set; }

        public string Name { get; set; }
    }

    public class Busines_MallList
    {
        public List<ShowMallGroupModel> data2 { get; set; }

        public List<ShowMallModel> data { get; set; }
    }

    public class MallListGroup
    {
        public long mallId { get; set; }

        public Busines_MallList busines_shopList { get; set; }
    }



    #region 商场数据

    public class GroupMallModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }

    /// <summary>
    /// 显示的分组商场数据
    /// </summary>
    public class ShowGroupMallModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 商场列表
        /// </summary>
        public List<GroupMallModel> GroupMallModelList { get; set; }

    }

    #endregion


    #region 获取按照集团分组的商场集合
    /// <summary>
    /// 获取按照子集团分组的商场集合
    /// </summary>
    public class GetMallListByGroupIDModel
    {
        /// <summary>
        /// 商场集合
        /// </summary>
        public List<MallBaseInfoModel> data { get; set; }

        /// <summary>
        /// 子集团集合
        /// </summary>
        public List<GroupBaseInfoModel> data2 { get; set; }

        public GetMallListByGroupIDModel()
        {
            data = new List<MallBaseInfoModel>();
            data2 = new List<GroupBaseInfoModel>();
        }
    }
    #endregion

    #region 商场基础信息DTO
    /// <summary>
    /// 商场基础信息DTO
    /// </summary>
    public class MallBaseInfoModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string Name { get; set; }
    }
    #endregion

    #region 集团基础信息DTO
    /// <summary>
    /// 集团基础信息DTO
    /// </summary>
    public class GroupBaseInfoModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 子集团名称
        /// </summary>
        public string Name { get; set; }
    }
    #endregion

}
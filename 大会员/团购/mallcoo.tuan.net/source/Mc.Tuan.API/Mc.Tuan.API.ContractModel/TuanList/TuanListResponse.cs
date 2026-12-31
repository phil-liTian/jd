using Mc.Tuan.API.ContractModel.Dto;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel.TuanList
{

    public class TuanListModel
    {
        /// <summary>
        /// 团购列表
        /// </summary>
        public List<TuanDto> Tuans { get; set; }
        /// <summary>
        /// 团购分类
        /// </summary>
        public List<CategoryDto> Categories { get; set; }
        /// <summary>
        /// 当前分类推荐图片
        /// </summary>
        public string CurrentCategoryImage { get; set; }
        /// <summary>
        /// 列表页浏览模式
        /// 0   精选模式
        /// 1   小图模式
        /// </summary>
        public int? TuanListType { get; set; }
        /// <summary>
        /// 服务器时间戳
        /// </summary>
        public long ServerTime { get; set; }
        /// <summary>
        /// 列表页显示已售罄
        /// </summary>
        public bool ShowSoldout { get; set; }
        /// <summary>
        /// 团购详情头图展现方式,1:长方形，2：方形
        /// </summary>
        public int? TuanImageShowType { get; set; }
    }

    /// <summary>
    /// 团购列表查询结果
    /// </summary>
    public class TuanListResponse : ResponseModel<TuanListModel>
    {
        
    }
}

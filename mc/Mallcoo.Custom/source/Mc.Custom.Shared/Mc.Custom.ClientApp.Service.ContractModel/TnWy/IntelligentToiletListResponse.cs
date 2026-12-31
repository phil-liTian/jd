using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.TnWy
{
    /// <summary>
    /// 智能卫生间列表返回
    /// </summary>
    public class IntelligentToiletListResponse : ResponseModel<List<IntelligentToiletModel>>
    {

    }
    public class IntelligentToiletDate
    {
        public int floor { get; set; }
        public List<IntelligentToiletModel> Toilets { get; set; }
    }

    public class IntelligentToiletListResponseNew : ResponseModel<List<IntelligentToiletDate>>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class IntelligentToiletModel
    {
        /// <summary>
        /// 卫生间 ID， int
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 卫生间命名， string
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 楼层号， int
        /// </summary>
        public int floor { get; set; }
        /// <summary>
        /// 男坑总数不含男孩， int
        /// </summary>
        public int total_man { get; set; }
        /// <summary>
        /// 男孩坑总数
        /// </summary>
        public int total_boy { get; set; }
        /// <summary>
        /// 女坑总数不含女孩
        /// </summary>
        public int total_woman { get; set; }
        /// <summary>
        /// 女孩坑总数
        /// </summary>
        public int total_girl { get; set; }
        /// <summary>
        /// 第三卫生间总数
        /// </summary>
        public int total_third { get; set; }
        /// <summary>
        /// 母婴室总数
        /// </summary>
        public int total_baby { get; set; }
        /// <summary>
        /// 男卫空闲数量， int
        /// </summary>
        public int vacancy_man { get; set; }
        /// <summary>
        /// 女卫空闲数量， int
        /// </summary>
        public int vacancy_woman { get; set; }
        /// <summary>
        /// 第三卫生间空闲数量， int
        /// </summary>
        public int vacancy_third { get; set; }
        /// <summary>
        /// 母婴室空闲数量， int
        /// </summary>
        public int vacancy_baby { get; set; }
        /// <summary>
        /// 男卫温度， float
        /// </summary>
        public float temperature_man { get; set; }
        /// <summary>
        /// 男卫湿度， float
        /// </summary>
        public float RH_man { get; set; }
        /// <summary>
        /// 男卫氨气浓度， float
        /// </summary>
        public float NH3_man { get; set; }
        /// <summary>
        /// 男卫 H2S 浓度， float
        /// </summary>
        public float H2S_man { get; set; }
        /// <summary>
        /// 女卫温度， float
        /// </summary>
        public float temperature_woman { get; set; }
        /// <summary>
        /// 女卫湿度， float
        /// </summary>
        public float RH_woman { get; set; }
        /// <summary>
        /// 女卫 NH3 浓度， float
        /// </summary>
        public float NH3_woman { get; set; }
        /// <summary>
        /// 女卫 H2S 浓度， float
        /// </summary>
        public float H2S_woman { get; set; }
        /// <summary>
        /// 数据更新时间
        /// </summary>
        public string updatetime { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class IntelligentToiletRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string Memberid { get; set; }
        /// <summary>
        /// 排序方式
        /// </summary>
        public int Order { get; set; }
    }
}

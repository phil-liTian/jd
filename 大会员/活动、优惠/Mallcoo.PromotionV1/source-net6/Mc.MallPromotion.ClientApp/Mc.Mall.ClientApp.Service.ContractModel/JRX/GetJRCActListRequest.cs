using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel.JRX
{
    /// <summary>
    /// 获取活动列表
    /// </summary>
    public class GetJRCActListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 关键字查询
        /// </summary>
        public string KeyWord { get; set; }
        /// <summary>
        /// 查询类型【0、全部；1、即将上线；2、进行中；3、往期活动】
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; } = 0;
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; } = 0;
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StarDate { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize = 10;
        /// <summary>
        /// 排序(1:默认选择权重排序（权重相同时按照活动开始时间升序排列）; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;6：按照权重倒序展示;7：按照发布时间倒序展示)
        /// </summary>
        public int OrderField { get; set; } = 1;
    }

    /// <summary>
    /// 活动列表返回
    /// </summary>
    public class GetJRCActListResponse: ResponseModel<GetJRCActListModel> { }


    public class GetJRCActListModel
    {
        /// <summary>
        /// 在记录数量
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 列表
        /// </summary>
        public List<GetJRCActListModelItem> Items { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public GetJRCActListModel()
        {
            TotalCount = 0;
            Items = new List<GetJRCActListModelItem>();
        }
    }

    public class GetJRCActListModelItem
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }
        /// <summary>
        /// 支付类型【0、免费；1、积分；2、金额；3、混合】
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public string PayAmount { get; set; }
        /// <summary>
        /// 支付积分
        /// </summary>
        public int PayBonus { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Img { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 活动状态 (1：即将开始；2:进行中；3：将到期；4、已结束)
        /// </summary>
        public int ActStatus { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();

    }

}

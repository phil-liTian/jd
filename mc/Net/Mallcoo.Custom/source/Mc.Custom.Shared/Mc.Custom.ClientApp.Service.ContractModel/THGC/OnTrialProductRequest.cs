using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.THGC
{
    public class OnTrialProductRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 试用品ID
        /// </summary>
        public long OnTrialProductId { get; set; }
        public override string verify()
        {
            if (OnTrialProductId <= 0)
            {
                return "试用品ID不正确";
            }
            return base.verify();
        }
    }

    public class ApplyOnTrialProductRequest: OnTrialProductRequest
    {
        /// <summary>
        /// 申请份数
        /// </summary>
        public int Count { get; set; }
        public override string verify()
        {
            if (Count <= 0)
            {
                return "申请份数不能小于0";
            }
            return base.verify();
        }
    }
    public class OnTrialProductListRequest : BaseMallIdRequest
    {
        public override string verify()
        {
            if (Mallid <= 0)
            {
                return "商场id错误";
            }
            return base.verify();
        }
    }    

    public class TrialReportListRequest:BaseMallIdRequest
    {
        public PageModel pageinfo { get; set; }

        public override string verify()
        {
            if (Mallid <= 0)
            {
                return "商场id错误";
            }
            return base.verify();
        }
    }

    public class TrialReportDetailRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// 报告ID
        /// </summary>
        public long TrialReportId { get; set; }
        public override string verify()
        {
            if (TrialReportId <= 0)
            {
                return "试用报告id错误";
            }
            return base.verify();
        }

        public override string GetSearchKey()
        {
            return $"TrialReportId:{TrialReportId}"+base.GetSearchKey();
        }

    }

    public class SubmitTrialReportRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// 试用品ID
        /// </summary>
        public long OnTrialProductId { get; set; }
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 正文
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public List<string> Photos { get; set; }

        /// <summary>
        /// 试用报告状态
        /// 0：保存
        /// 1：提交
        /// </summary>
        public int Status { get; set; } = 1;
        public override string verify()
        {
            if (OnTrialProductId <= 0)
            {
                return "试用商品ID不正确";
            }
            if (OrderId <= 0)
            {
                return "订单ID不正确";
            }
            if (Status == 1)
            {
                if (string.IsNullOrEmpty(Title))
                {
                    return "标题不能为空";
                }
                if (Photos.Count < 3)
                {
                    return "图片至少有三张";
                }
                if (Content.Length <= 15)
                {
                    return "正文字数需不少于15字";
                }
            }
            return base.verify();
        }
    }

    public class TrialOrderListRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// -1：已退货
        /// 0：全部
        /// 1：已完成
        /// 2：待评价
        /// 3：已评价
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// 分页信息
        /// </summary>
        public PageModel pageinfo { get; set; }
    }

    public class TrialOrderDetailRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
    }
    public class ReturnTrialOrderRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }
        public override string verify()
        {
            if (Mallid <= 0)
            {
                return "商场id错误";
            }
            if (OrderId <= 0)
            {
                return "订单id错误";
            }
            return base.verify();
        }
    }
}

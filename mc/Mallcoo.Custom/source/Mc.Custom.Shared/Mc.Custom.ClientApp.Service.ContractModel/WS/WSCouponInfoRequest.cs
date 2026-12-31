using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    /// <summary>
    /// 券详情请求
    /// </summary>
    public class WSCouponInfoRequest : UserinfoRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 券号
        /// </summary>
        public string CouponNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CouponChannelID { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        public string EffDate { get; set; }
        /// <summary>
        /// 失效日期
        /// </summary>
        public string ExpDate { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class WSCouponInfoModel
    {
        /// <summary>
        /// 生效日期
        /// </summary>
        public string eff_date { get; set; }
        /// <summary>
        /// 简单使用描述
        /// </summary>
        public string simple_usage_desc { get; set; }
        /// <summary>
        /// 券二维码
        /// </summary>
        public string qrcode { get; set; }
        /// <summary>
        /// 券编码
        /// </summary>
        public string coupon_type_code { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string coupon_name { get; set; }
        /// <summary>
        /// 券面值
        /// </summary>
        public string facevalue { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string rows_count { get; set; }
        /// <summary>
        /// 简单使用规则
        /// </summary>
        public string simple_usage_rule { get; set; }
        /// <summary>
        /// 消耗积分
        /// </summary>
        public string cost_point { get; set; }
        /// <summary>
        /// 失效日期
        /// </summary>
        public string exp_date { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string page_count { get; set; }
        /// <summary>
        /// 券金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 券编码
        /// </summary>
        public string type_id { get; set; }
        /// <summary>
        /// 金额显示方式编码（01-面值 02-折扣 03 余额）
        /// </summary>
        public string promotion_type_code { get; set; }
        /// <summary>
        /// 券类型（02-面值券，03-礼品券，04-折扣券，05-满减券）
        /// </summary>
        public string usertype { get; set; }
        /// <summary>
        /// 是否可退款
        /// </summary>
        public string ispayback { get; set; }
        /// <summary>
        /// 来源渠道
        /// </summary>
        public string src_channel { get; set; }
        /// <summary>
        /// 券种名称
        /// </summary>
        public string coupon_type_name { get; set; }
        /// <summary>
        /// 详细使用说明
        /// </summary>
        public string detail_usage_desc { get; set; }
        /// <summary>
        /// 券来源（01-活动返,02-购买,03-赠送,04-退货返回,16-券号导出）
        /// </summary>
        public string src_op { get; set; }
        /// <summary>
        /// 发生时间
        /// </summary>
        public string occur_date { get; set; }
        /// <summary>
        /// 来源订单号
        /// </summary>
        public string src_orderno { get; set; }
        /// <summary>
        /// 买券花费金额
        /// </summary>
        public string cost_amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string event_id { get; set; }
        /// <summary>
        /// 账户类型
        /// </summary>
        public string group_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string evt_id { get; set; }
        /// <summary>
        /// 券号
        /// </summary>
        public string coupon_no { get; set; }
        /// <summary>
        /// 详细使用规则
        /// </summary>
        public string detail_usage_rule { get; set; }
        /// <summary>
        /// 券状态（01=未使用；02=已使用；03=已过期；04=已作废）
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 会员号
        /// </summary>
        public string cid { get; set; }
    }

    public class MISCouponInfoModel
    {
        /// <summary>
        /// 组织代码
        /// </summary>
       public string orgCode { get; set; }
        /// <summary>
        /// 会员id
        /// </summary>
        public string memberId { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 券类型id
        /// </summary>
        public string categoryId { get; set; }
        /// <summary>
        /// 券类型编码
        /// </summary>
        public string categoryCode { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 初始面值
        /// </summary>
        public double? facedAmt { get; set; }
        /// <summary>
        /// 余额(单位:分)
        /// </summary>
        public double? amount { get; set; }
        /// <summary>
        /// 起始有效期
        /// </summary>
        public string effectBegin { get; set; }
        /// <summary>
        /// 结束有效期
        /// </summary>
        public string effectEnd { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string state { get; set; }
        /// <summary>
        /// （01=未使用；02=已使用；03=已过期；04=已作废）
        /// </summary>
        /// <returns></returns>
        public string CStatus()
        {
            switch (state)
            {
                case "可使用":
                    return "01";
                case "不可用":
                    return "";
                case "已过期":
                    return "03";
                case "已使用":
                    return "02";
                case "已作废":
                    return "04";
            }
            return "";
        }
        /// <summary>
        /// 是否固定面额
        /// </summary>
        public bool? @fixed { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
       public double? discount { get; set; }
        /// <summary>
        /// 使用范围
        /// </summary>
        public string storeCode { get; set; }
        /// <summary>
        /// 卡券使用条件(金额)
        /// </summary>
        public string useLimitAmount { get; set; }
        /// <summary>
        /// 是否可转赠(-1:不可转赠，0:可转赠)
        /// </summary>
        public string isRegifted { get; set; }
        /// <summary>
        /// 转赠次数限制
        /// </summary>
        public int? limitRegiftedNum { get; set; }
        /// <summary>
        /// 剩余可转赠次数
        /// </summary>
        public string remainRegiftedNum { get; set; }
        /// <summary>
        /// 所属活动名称
        /// </summary>
        public string ownerActivity { get; set; }
        /// <summary>
        /// 券描述
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 券图片
        /// </summary>
        public string fileKey { get; set; }
        /// <summary>
        /// 来源发放类型
        /// </summary>
        public string issueSubType { get; set; }
        /// <summary>
        /// 核销时间
        /// </summary>
        public string consumeTime { get; set; }
        /// <summary>
        /// 使用范围
        /// </summary>
        public string simpleStores { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public string businessType { get; set; }
        /// <summary>
        /// 业务类型互斥规则
        /// </summary>
        public List<string> businessMutexTypes { get; set; }
    }
}

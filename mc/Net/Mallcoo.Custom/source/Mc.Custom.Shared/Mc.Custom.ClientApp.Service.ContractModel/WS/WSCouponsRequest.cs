using System;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    /// <summary>
    /// 
    /// </summary>
    public class WSCouponsRequest : UserinfoRequest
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
        /// 页码
        /// </summary>
        public string PageIndex { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public string PageSize { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 券状态
        /// </summary>
        public string CouponStatus
        {
            get
            {
                //可用
                if (Status == "1")
                {
                    return "01";
                }//历史
                else if (Status == "2")
                {
                    return "02,03,04,06,07";
                }
                else
                {
                    return "01,02,03,04,05,06";
                }

            }
        }
        /// <summary>
        /// 是否可转赠
        /// </summary>
        public string CanPresent { get; set; } = "Y";
        /// <summary>
        /// 券类型
        /// </summary>
        public string CouponType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CouponChannelID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class WSCouponsModel
    {
        public int rows_count { get; set; }
        public List<Coupon> datalist { get; set; }

        public WSCouponsModel()
        {
            datalist = new List<Coupon>();
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Coupon
    {
        /// <summary>
        /// 券金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        public string eff_date { get; set; }
        /// <summary>
        /// 简单使用描述
        /// </summary>
        public string simple_usage_desc { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string batch_id { get; set; }
        /// <summary>
        /// 面值类型
        /// </summary>
        public string facemode { get; set; }
        /// <summary>
        /// 01-面值 02-折扣 03 余额
        /// </summary>
        public string promotion_type_code { get; set; }
        /// <summary>
        /// 券图片链接
        /// </summary>
        public string coupon_pic_url { get; set; }
        /// <summary>
        /// 券类型（02-面值券，03-礼品券，04-折扣券，05-满减券）
        /// </summary>
        public string usertype { get; set; }
        /// <summary>
        /// 券种编码
        /// </summary>
        public string coupon_type_code { get; set; }
        /// <summary>
        /// 券模板名称
        /// </summary>
        public string coupon_type_name { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string coupon_name { get; set; }
        /// <summary>
        /// 发生时间
        /// </summary>
        public string occur_date { get; set; }
        /// <summary>
        /// 面值
        /// </summary>
        public string facevalue { get; set; }
        /// <summary>
        /// 是否可申请退款
        /// </summary>
        public string canpayback { get; set; }
        /// <summary>
        /// 简答使用规则
        /// </summary>
        public string simple_usage_rule { get; set; }
        /// <summary>
        /// 券号
        /// </summary>
        public string coupon_no { get; set; }
        /// <summary>
        /// 券所属分类（01=平台券；02=商户券；03=品牌券）
        /// </summary>
        public string couponkind { get; set; }
        /// <summary>
        /// 失效日期
        /// </summary>
        public string exp_date { get; set; }
        /// <summary>
        /// 状态（01=未使用；02=已使用；03=已过期；04=已作废；05=未生效）
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 将到期提示
        /// </summary>
        public string expire_prompt { get; set; }
        /// <summary>
        /// 核销订单号
        /// </summary>
        public string last_orderno { get; set; }

    }
    public class WSCouponsModelV2
    {
        public int rows_count { get; set; }
        public List<CouponV2> datalist { get; set; }

        public WSCouponsModelV2()
        {
            datalist = new List<CouponV2>();
        }
    }
    public class CouponV2 : Coupon
    {
        /// <summary>
        /// 券渠道
        /// 1：猫酷券
        /// 2：中台券
        /// 3：MIS券
        /// 4：昂捷券
        /// </summary>
        public int CouponChannel { get; set; }
        public DateTime? begin
        {
            get
            {
                if (DateTime.TryParse(eff_date, out DateTime time))
                {
                    return time;
                }
                return null;
            }
        }
        public DateTime? end
        {
            get
            {
                if (DateTime.TryParse(exp_date, out DateTime time))
                {
                    return time;
                }
                return null;
            }
        }
        public DateTime? timeoccur_date
        {
            get
            {
                if (DateTime.TryParse(occur_date, out DateTime time))
                {
                    return time;
                }
                return null;
            }
        }

        public long CouponID { get; set; }


    }

    public class CouponV2Result
    {
        private long consumerCount;
        private long parkCount;
        private long otherCount;
        public long ConsumerCount
        {
            get
            {
                return consumerCount > 99 ? 99 : consumerCount;

            }
            set
            {
                consumerCount = value;
            }
        }
        public long ParkCount
        {
            get
            { return parkCount > 99 ? 99 : parkCount; }
            set { parkCount = value; }
        }
        public long OtherCount
        {
            get { return otherCount > 99 ? 99 : otherCount; }
            set { otherCount = value; }
        }
    }


    public class Coupon_angjie
    {
        /// <summary>
        /// 优惠计算范围
        /// </summary>
        public string strProScope { get; set; }
        /// <summary>
        /// 券号
        /// </summary>
        public string strCouponNo { get; set; }
        /// <summary>
        /// 优惠券批次编码
        /// </summary>
        public string strBatchNo { get; set; }
        /// <summary>
        /// 券状态（初始、正常、已用、作废）
        /// </summary>
        public string strStatus { get; set; }
        /// <summary>
        /// 券介质
        /// </summary>
        public string strMid { get; set; }
        /// <summary>
        /// 价值
        /// </summary>
        public double dValue { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        public string strSdate { get; set; }
        /// <summary>
        /// 过期日期
        /// </summary>
        public string strEdate { get; set; }
        /// <summary>
        /// 顾客编码
        /// </summary>
        public string strCustomerNo { get; set; }
        /// <summary>
        /// 使用次数：对允许多次使用的优惠券，可记录使用次数
        /// </summary>
        public string iUseTimes { get; set; }
        /// <summary>
        /// 最大使用次数
        /// </summary>
        public string iMaxUseTimes { get; set; }
        /// <summary>
        /// 有效机构代码
        /// </summary>
        public string strStoreId { get; set; }
        /// <summary>
        /// 顾客姓名
        /// </summary>
        public string strCustomerName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string c_note { get; set; }
        public string c_modified_userno { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public string c_modified_dt { get; set; }
        /// <summary>
        /// guid
        /// </summary>
        public string c_def_guid { get; set; }
        public string c_now_time { get; set; }
        /// <summary>
        /// 优惠券类型
        /// </summary>
        public string strType { get; set; }
        /// <summary>
        /// 批次号名称
        /// </summary>
        public string strBatchName { get; set; }
        public string strDefGuid { get; set; }
        /// <summary>
        /// 是否可转赠
        /// </summary>
        public string strIsPresent { get; set; }
        /// <summary>
        /// 优惠券成本价值
        /// </summary>
        public string dCostValue { get; set; }
        /// <summary>
        /// 顾客信息必要性
        /// </summary>
        public string strCustInfo { get; set; }
        /// <summary>
        /// 缺省价值
        /// </summary>
        public string strDefaultValue { get; set; }
        /// <summary>
        ///起始券号
        /// </summary>
        public string strStNo { get; set; }
        /// <summary>
        /// 结束券号
        /// </summary>
        public string strEnNo { get; set; }
        /// <summary>
        /// 是否自动发行
        /// </summary>
        public string strPublish { get; set; }
        //public string iCustomerLimitCount": 3
        //public string iPlanQtty": 0
        /// <summary>
        /// 会员手机号
        /// </summary>
        public string strMobile { get; set; }
        /// <summary>
        /// 券价值类型
        /// </summary>
        public string strValueType { get; set; }
        /// <summary>
        /// 券验证方式
        /// </summary>
        public string strValidationType { get; set; }
        /// <summary>
        /// 验证码发送方式
        /// </summary>
        public string strCodeSendType { get; set; }
        /// <summary>
        /// 验证码验证方式
        /// </summary>
        public string strCodeValidationType { get; set; }
        /// <summary>
        /// 发券时间
        /// </summary>
        public string c_mk_dt { get; set; }
        //public string decInvoiceRate": 0.0
        //public string decCashbackRate": 0.0
        public string strSource { get; set; }

        public CouponV2 Convert()
        {
            var x = this;
            return new CouponV2()
            {
                amount = x.dValue + "",
                batch_id = x.strBatchNo,
                canpayback = "",
                CouponChannel = 4,
                CouponID = 0,
                couponkind = "",
                coupon_name = x.strBatchName,
                coupon_no = x.strCouponNo,
                coupon_pic_url = "",
                coupon_type_code = "",
                coupon_type_name = "",
                eff_date = x.strSdate + "",
                expire_prompt = "",
                exp_date = x.strEdate + "",
                facemode = "",
                facevalue = "",
                last_orderno = "",
                occur_date = null,
                promotion_type_code = "",
                simple_usage_desc = "",
                simple_usage_rule = "",
                status = "01",
                usertype = strValueType
            };
        }
    }

    public class coupon_detail_angjie
    {
        /// <summary>
        /// 券号
        /// </summary>
        public string c_couponno { get; set; }
        /// <summary>
        /// 优惠券批次编码
        /// </summary>
        public string c_batch_no { get; set; }
        /// <summary>
        /// 优惠券批次名称
        /// </summary>
        public string c_batch_name { get; set; }
        /// <summary>
        /// 券状态（初始、正常、已用、作废）
        /// </summary>
        public string c_status { get; set; }
        /// <summary>
        /// 介质内容
        /// </summary>
        public string c_mid { get; set; }
        /// <summary>
        /// 价值
        /// </summary>
        public double c_value { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        public string c_s_date { get; set; }
        /// <summary>
        /// 过期日期
        /// </summary>
        public string c_e_date { get; set; }
        /// <summary>
        /// 顾客编码
        /// </summary>
        public string c_customer { get; set; }
        /// <summary>
        /// 使用次数：对允许多次使用的优惠券，可记录使用次数
        /// </summary>
        public string c_use_times { get; set; }
        /// <summary>
        /// 制作机构代码
        /// </summary>
        public string c_mk_store_id { get; set; }
        /// <summary>
        /// 有效机构代码
        /// </summary>
        public string c_store_id { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string c_note { get; set; }
        /// <summary>
        /// 最后变更人
        /// </summary>
        public string c_modified_userno { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public string c_modified_dt { get; set; }
        /// <summary>
        /// guid
        /// </summary>
        public string c_def_guid { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public string c_type { get; set; }
        public string c_pro_scope { get; set; }
        /// <summary>
        /// 最多使用次数：满使用次数后自动作废
        /// </summary>
        public int c_max_times { get; set; }
        /// <summary>
        /// 分类（折扣券、体验券、换购券、特价券、礼品券）
        /// </summary>
        public string c_cust_info { get; set; }
        public string c_apply_note { get; set; }
        /// <summary>
        /// 是否可转赠
        /// </summary>
        public string c_is_present { get; set; }
        /// <summary>
        /// 券成本价值
        /// </summary>
        public double c_cost_value { get; set; }
        /// <summary>
        /// 券价值类型
        /// </summary>
        public string c_value_type { get; set; }
        /// <summary>
        /// 起始券号
        /// </summary>
        public string c_st_no { get; set; }
        /// <summary>
        /// 结束券号
        /// </summary>
        public string c_en_no { get; set; }
        /// <summary>
        /// 会员手机号
        /// </summary>
        public string c_mobile { get; set; }
        /// <summary>
        /// 券校验方式
        /// </summary>
        public string c_validation_type { get; set; }
        /// <summary>
        /// 验证码发送方式
        /// </summary>
        public string c_code_send_type { get; set; }
        /// <summary>
        /// 验证码验证方式
        /// </summary>
        public string c_code_validation_type { get; set; }
        /// <summary>
        /// 发券时间
        /// </summary>
        public string c_mk_dt { get; set; }
        /// <summary>
        /// 顾客姓名
        /// </summary>
        public string c_cust_name { get; set; }
        public string c_source { get; set; }
        /// <summary>
        /// （01=未使用；02=已使用；03=已过期；04=已作废）
        /// </summary>
        /// <returns></returns>
        public string CStatus()
        {
            switch (this.c_status)
            {
                case "正常":
                    return "01";
                case "已用":
                    return "02";
                case "作废":
                    return "04";
                case "初始":
                default:
                    return "05";
            }
        }

        public WSCouponInfoModel Convert(string qrcode)
        {
            return new WSCouponInfoModel()
            {
                amount = c_value + "",
                coupon_name = c_batch_name,
                coupon_no = c_couponno,
                coupon_type_code = c_type,
                detail_usage_desc = c_apply_note,
                detail_usage_rule = c_apply_note,
                eff_date = c_s_date,
                exp_date = c_e_date,
                facevalue = c_value + "",
                simple_usage_desc = c_apply_note,
                qrcode = qrcode,
                //simple_usage_rule = c_apply_note,
                status = CStatus(),
                usertype = c_value_type
            };
        }
    }
}

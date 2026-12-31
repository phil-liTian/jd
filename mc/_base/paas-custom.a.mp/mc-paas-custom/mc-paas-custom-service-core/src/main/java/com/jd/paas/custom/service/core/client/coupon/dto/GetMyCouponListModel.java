package com.jd.paas.custom.service.core.client.coupon.dto;


import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class GetMyCouponListModel {


    /**
     * 项目券模板编号
     */
    public String RuleNo;


    /**
     * 集团券模板编号
     */
    public String GroupRuleNo;
    /**
     * 商户券模板编号
     */


    public String ShopRuleNo;
    /**
     * 券名称(标题)
     */
    public String Name;
    /**
     * 副标题
     */
    public String Subtitle;
    /**
     * 单张成本[元]
     */
    public Double SingleCosts;
    /**
     * 减免金额【代金券专用】
     */
    public Double ReduceMoney;
    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    public Double Deductible;
    /**
     * 折扣额度【折扣券专用】
     */
    public Double DiscountAmount;
    /**
     * 抵用金额(元)
     */
    public Double InsteadMoney;
    /**
     * 抵消时常(分钟)
     */
    public Long InsteadTime;
    /**
     * 单张补贴
     */
    public Double Subsidy;
    /**
     * 展示类型
     * <p>
     * <p>
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 二维码|1
     * 条形码|2
     * 第三方条形码|3
     * 第三方二维码|4
     * 按钮 | 5
     */
    public Integer ShowType;
    /**
     * 卡券类型
     * <p>
     * <p>
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 代金券|1
     * 折扣券|2
     * 兑换券|3
     * 优惠券|4
     * 停车券|5
     * 团购券|6
     * 入场券|7
     */
    public Integer Type;
    /**
     * 参与项目集合（核销项目）
     */
    public List<JoinMall> JoinMallList;
    /**
     * 参与商家集合（核销商户）
     */
    public List<JoinShop> JoinShopList;
    /**
     * 券ID
     */
    public Long CouponID;
    /**
     * 启用时间
     */
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss")
    public LocalDateTime EnableTime;
    /**
     * 过期时间
     */
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss")
    public LocalDateTime OverdueTime;
    /**
     * 券有效期描述【老，为了兼容老版本的小程序】
     */
    public String ValidityPeriodDesc;
    /**
     * 券有效期描述【新】
     */
    public String ValidityPeriodDescNew;
    /**
     * 券码
     */
    public String VCode;
    /**
     * 卡券展示码（相对地址，需要自己加上 “m-t.mallcoo.cn/a/home/service/”（示例） 拼接后使用）
     */
    public String CodeUrl;
    /**
     * 使用状态（单券状态）
     * <p>
     * <p>
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 已使用|1
     * 已过期|2
     * 未使用|3
     * 转赠|4
     * 领取撤销（券作废）|5
     * 废弃|6(发券时选择必须全部成功才能成功，但是有部分失败。成功的那部分状态就变为废弃啦)
     */
    public Integer UseState;
    /**
     * 状态
     * <p>
     * <p>
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 删除|1
     * 冻结|2
     * 正常|3
     */
    public Integer State;
    /**
     * 券投放ID
     */
    public Long PICMID;
    /**
     * 第三方ID【一级渠道ID】
     */
    public String ThirdPartyID;
    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    public String ThirdPartyItemID;
    /**
     * 事务ID【三级渠道ID】
     */
    public String BussinessID;
    /**
     * 项目Logo
     */
    public String MallLogo;
    /**
     * 核销方（1:不用核销 2：项目 3：商家）
     * <p>
     * <p>
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 不用核销|1
     * 项目核销|2
     * 商家核销|3
     */
    public Integer Verification;
    /**
     * 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
     */
    public Boolean IsPartTimeUse;
    /**
     * 券平台类别
     * <p>
     * <p>
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 猫酷券 | 1 猫酷券 改名为 项目券
     * 微信券 | 3
     * 武商券 | 5
     */
    public Integer PlatformType;
    /**
     * 是否支持优惠金额补差 true：支持，否则不支持
     */
    public Boolean IsCompensation;
    /**
     * 是否第三方券（true：第三方券，null或者false：非第三方券）
     */
    public Boolean IsThirdVCode;

    public Integer getUseState() {
        return UseState;
    }

    /**
     * 适用项目
     */
    public static class JoinMall {
        /**
         * 项目ID
         */
        public Long ID;
        /**
         * 项目名称
         */
        public String Name;
        /**
         * 项目Logo
         */
        public String Logo;

    }

    /**
     * 核销商家
     */
    public static class JoinShop {

        /**
         * 项目ID（商家对应的项目ID）
         */
        public Long MallID;
        /**
         * 商家ID
         */
        public Long ID;
        /**
         * 商家名称
         */
        public String Name;
        /**
         * 商家Logo
         */
        public String Logo;
        /**
         * 补差比例（例：75%在此处值为 75.0）
         */
        public Double CompenScale;
    }
}

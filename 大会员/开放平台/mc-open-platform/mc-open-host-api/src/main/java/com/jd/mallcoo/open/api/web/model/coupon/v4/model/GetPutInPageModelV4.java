package com.jd.mallcoo.open.api.web.model.coupon.v4.model;

import com.jd.mallcoo.open.api.web.model.coupon.entity.DailyPartTime;
import com.jd.mallcoo.open.api.web.model.coupon.entity.JoinShop;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;
import java.util.List;

/**
 * [获取所有券规则与对应投放库存信息接口]返回结果V4
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPutInPageModelV4 {

    /**
     * 商场Logo
     */
    private String mallLogo;

    /**
     * 商场名称
     */
    private String mallName;

    // 券投放信息

    /**
     * 投放ID
     */
    private String picmID;

    /**
     * 库存总数(大于等于0)
     */
    private Integer storeCount;

    /**
     * 剩余库存
     */
    private Integer storeOverCount;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    private Integer epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    private Boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    private Integer edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    private Boolean isEDMaxGetInfinite;

    /**
     * 每日最多领取数量剩余（输入数字正整数）
     */
    private Integer edMaxGetOverplus;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    private Integer epedMaxGet;

    /**
     * 是否开启每人每日无限领取（加"?"是为了兼容老的数据和操作）
     */
    private Boolean isEPEDMaxGetInfinite;

    // 券模板信息

    /**
     * 卡券模板编号
     */
    private String ruleNo;

    /**
     * 券标题(名称)
     */
    private String name;

    /**
     * 券副标题
     */
    private String subtitle;

    /**
     * 单张成本[元]
     */
    private Double singleCosts;

    /**
     * 单张补贴
     */
    private Double subsidy;

    /**
     * 卡券类型
     */
    private Integer type;

    /**
     * 减免金额【代金券专用】
     */
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    private Double discountAmount;

    // 停车券专用字段

    /**
     * 抵用金额(元)
     */
    private Double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    private Long insteadTime;

    /**
     * 简介
     */
    private String desc;

    /**
     * 客服电话
     */
    private String consumerHotline;

    /**
     * 有效期类别
     */
    private Integer indateType;

    /**
     * 有效期友好中文描述
     */
    private String indateDesc;

    /**
     * 固定日期[开始]
     */
    private Date fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    private Date fixedDateEnd;

    /**
     * 延后生效天数
     */
    private Integer delayEffectiveDays;

    /**
     * 延后生效天数的时分秒 (格式: HH:mm:ss)
     */
    private String delayEffectiveTime;

    /**
     * 有效天数
     */
    private Integer effectiveDays;

    /**
     * 有效天数的时分秒 (格式: HH:mm:ss)
     */
    private String effectiveTime;

    /**
     * 相对有效期周期类别
     */
    private Integer dateCycleType;

    /**
     * 可用时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    private List<Integer> partTimeList;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    private Integer verification;

    /**
     * 参与商家集合（核销商户）
     */
    private List<JoinShop> joinShopList;

    /**
     * 兑换说明
     */
    private String exchangeInfo;

    /**
     * 优惠说明
     */
    private String youHuiInfo;

    /**
     * 每日可用时段
     */
    private List<DailyPartTime> dptList;

    /**
     * 使用须知(请包含兑换的具体时间（几点到几点），兑换的地点，与注意事项)
     */
    private String useDesc;
}

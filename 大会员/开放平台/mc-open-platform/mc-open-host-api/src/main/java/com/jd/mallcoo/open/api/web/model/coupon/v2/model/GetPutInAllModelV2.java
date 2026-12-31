package com.jd.mallcoo.open.api.web.model.coupon.v2.model;

import com.jd.mallcoo.open.api.web.model.coupon.entity.DailyPartTime;
import com.jd.mallcoo.open.api.web.model.coupon.entity.JoinShop;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;
import java.util.List;

/**
 * [获取所有券规则与对应投放库存信息接口]返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPutInAllModelV2 {

    /**
     * 商场ID
     */
    private Long mallID;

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
    private Integer storeOverGount;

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

    // 券规则信息

    /**
     * 卡券规则编号
     */
    private String couponRuleNo;

    /**
     * 券标题(名称)
     */
    private String couponName;

    /**
     * 券副标题
     */
    private String couponSubtitle;

    /**
     * 卡券类型
     */
    private Integer couponType;

    /**
     * 简介
     */
    private String couponDesc;

    /**
     * 客服电话
     */
    private String consumerHotline;

    /**
     * 是否固定日期
     */
    private Boolean isFixedDate;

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
     * 是否开启口令验证
     */
    private Boolean isPwdForVerify;

    /**
     * 展示类型 二维码|1 条形码|2
     */
    private Integer showType;

    /**
     * 每日可用时段
     */
    private List<DailyPartTime> dptList;

    /**
     * 操作提示(例如：到店请主动出示券，由店员核销。)
     */
    private String operationTips;

    /**
     * 使用须知(请包含兑换的具体时间（几点到几点），兑换的地点，与注意事项)
     */
    private String useDesc;
}

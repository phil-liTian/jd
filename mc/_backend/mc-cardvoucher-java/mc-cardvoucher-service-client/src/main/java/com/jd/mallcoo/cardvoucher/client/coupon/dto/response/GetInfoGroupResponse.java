package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.jd.mallcoo.cardvoucher.coupon.model.UseButtonDto;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 获取分组优惠券响应
 */
@Data
@Accessors(chain = true)
public class GetInfoGroupResponse {

    /**
     * 卡券模板编号
     */
    private String RuleNo;

    /**
     * 卡券名称
     */
    private String Name;

    /**
     * 副标题
     */
    private String Subtitle;

    /**
     * 卡券类型
     */
    private Integer Type;

    /**
     * 券基本信息集合
     */
    private List<GetInfoGroupCoupon_Out> GetInfoGroupCouponList;

    /**
     * 展示类型
     */
    private Integer ShowType;

    /**
     * 可使用的券数量
     */
    private Integer NormalCount;

    /**
     * 总的券数量
     */
    private Integer SumCount;

    /**
     * 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
     */
    private Boolean IsPartTimeUse;

    /**
     * 券平台类别 (枚举类型: PlatformType)
     */
    private Integer PlatformType;

    /**
     * 减免金额【代金券专用】
     */
    private Double ReduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    private Double Deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    private Double DiscountAmount;

    /**
     * 抵用金额(元)
     */
    private Double InsteadMoney;

    /**
     * 抵消时常(分钟)
     */
    private Long InsteadTime;

    /**
     * 操作提示 / 使用提示说明
     */
    private String OperationTips;

    /**
     * 券使用按钮
     */
    private UseButtonDto UseButton;

    /**
     * 是否开启使用范围（true：开启，false：不开启）
     */
    private Boolean IsUseDist;

    /**
     * 可核销方组织架构节点集合
     */
    private List<NodeDto> UseNodeList;
}

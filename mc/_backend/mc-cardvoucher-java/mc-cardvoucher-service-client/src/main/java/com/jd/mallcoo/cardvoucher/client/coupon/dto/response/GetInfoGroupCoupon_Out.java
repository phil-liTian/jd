package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.JumpButton;
import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取分组优惠券信息输出
 */
@Data
@Accessors(chain = true)
public class GetInfoGroupCoupon_Out {

    /**
     * 券ID
     */
    private Long CouponID;

    /**
     * 券码
     */
    private String VCode;

    /**
     * 事务ID【三级渠道ID】
     */
    private String BussinessID;

    /**
     * 服务器时间
     */
    private LocalDateTime ServerTime;

    /**
     * 启用时间
     */
    private LocalDateTime EnableTime;

    /**
     * 过期时间
     */
    private LocalDateTime OverdueTime;

    /**
     * 核销时间
     */
    private LocalDateTime OperatorTime;

    /**
     * 券有效期描述
     */
    private String ValidityPeriod;

    /**
     * 接近过期的描述
     */
    private String ValidityPeriodNear;

    /**
     * 使用状态（单券状态）
     */
    private Integer UseState;

    /**
     * 状态
     */
    private Integer State;

    /**
     * 跳转按钮 (枚举类型: JumpButton)
     */
    private JumpButton JumpButton;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    private List<Integer> PartTimeList;

    /**
     * 每日可用时段
     */
    private List<DailyPartTime> DPTList;

    /**
     * 可用时段描述
     */
    private String PartTimeDesc;
}
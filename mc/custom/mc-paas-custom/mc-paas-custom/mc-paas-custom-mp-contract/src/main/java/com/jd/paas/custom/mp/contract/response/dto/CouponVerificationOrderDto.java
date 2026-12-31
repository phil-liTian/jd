package com.jd.paas.custom.mp.contract.response.dto;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.CouponVerificationOrderStatusEnum;
import com.jd.paas.custom.mp.contract.base.BaseDTO;
import lombok.Data;
import org.apache.commons.collections4.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 17:30
 * @Desc 券核销管理DTO
 */
@Data
public class CouponVerificationOrderDto extends BaseDTO {
    /**
     * 核销单号
     */
    @ExcelProperty("核销单号")
    private String verificationNo;

    /**
     * 订单编号
     */
    @ExcelProperty("订单编号")
    private String orderNo;

    /**
     * 用户ID
     */
    @ExcelProperty("用户ID")
    private Long uid;

    /**
     * 会员卡号
     */
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 手机号
     */
    @ExcelProperty("手机号")
    private String mobile;

    /**
     * 商户名称
     */
    @ExcelProperty("商户名称")
    private String shopName;

    /**
     * 商户ID
     */
    @ExcelProperty("商户ID")
    private Long shopId;

    /**
     * 商户编码
     */
    @ExcelProperty("商户编码")
    private String shopCode;

    /**
     * 订单金额
     */
    @ExcelProperty("订单金额")
    private double orderAmount;

    /**
     * 抵扣金额
     */
    @ExcelProperty("抵扣金额")
    private double deductionAmount;

    /**
     * 抵扣张数
     */
    @ExcelProperty("抵扣张数")
    private int deductionCount;

    /**
     * 订单状态
     */
    @ExcelIgnore
    private int orderStatus;

    /**
     * 订单状态名称
     */
    @ExcelProperty("订单状态")
    private String orderStatusName;

    public String getOrderStatusName() {
        return CommonEnum.getEnum(orderStatus, CouponVerificationOrderStatusEnum.class).getDesc();
    }

    public void setOrderStatusName(String orderStatusName) {
        this.orderStatusName = orderStatusName;
    }

    /**
     * 创建时间
     */
    @ExcelProperty("创建时间")
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @ExcelProperty("最后修改时间")
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    /**
     * 核销券信息
     */
    @ExcelIgnore
    private List<VerifyCouponDto> coupons;

    /**
     * 操作类型说明
     */
    @ExcelProperty("核销券信息")
    private String couponInfo;

    public String getCouponInfo() {
        if(CollectionUtils.isNotEmpty(coupons))
        {
            return coupons.stream().map(e->(e.getCouponTemplateCode()
                    +"_"+e.getCouponTitle()+"_"+e.getVCode()))
                    .collect(Collectors.joining(";"));
        }
        return "";
    }

    public void setCouponInfo(String couponInfo) {
        this.couponInfo = couponInfo;
    }

    @Data
    public static class VerifyCouponDto {
        /**
         * 券核销规则ID
         */
        private Long couponVerifyRuleId;

        /**
         * 券模板ID
         */
        private Long couponTemplateId;

        /**
         * 券模板编号
         */
        private String couponTemplateCode;

        /**
         * 券标题
         */
        private String couponTitle;

        /**
         * 券码
         */
        private String vCode;

        /**
         * 抵扣条件
         * 例如：满多少元可用
         */
        private Double deductible;

        /**
         * 抵扣金额
         */
        private double deductionAmount;

        /**
         * 券有效期-开始
         */
        private LocalDateTime effectiveTimeStart;

        /**
         * 券有效期-结束
         */
        private LocalDateTime effectiveTimeEnd;

        /**
         * 规则说明
         */
        private String ruleDesc;
    }
}

package com.jd.mallcoo.cardvoucher.entity.basic;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 卡券系统配置
 */
@Data
@TableName(value = "CouponConfig", autoResultMap = true)
public class CouponConfig {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 组织架构节点ID
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 是否启用微信券体系
     */
    @Deprecated
    @TableField("IsWXCoupon")
    private boolean isWXCoupon;

    /**
     * 是否强制关注微信公众号(IsWXAttentionPublicNumber)
     */
    @Deprecated
    @TableField("IsWXAPN")
    private boolean isWXAPN;

    /**
     * 是否需要校验使用者手机
     */
    @TableField("IsVerifyPhone")
    private boolean isVerifyPhone;

    /**
     * 是否允许撤销核销
     */
    @TableField("IsAllowCancelRecord")
    private boolean isAllowCancelRecord;

    /**
     * 券核销之后多少小时之内能撤销核销（默认24小时）
     */
    @TableField("AllowRevokeHours")
    private int allowRevokeHours;

    /**
     * 允许撤销核销次数（0代表无上限）
     */
    @TableField("AllowRevokeCount")
    private int allowRevokeCount;

    /**
     * 长效二维码
     */
    @Deprecated
    @TableField("LongDayQRCode")
    private int longDayQRCode;

    /**
     * 口令核销开启的券类型集合
     */
    @TableField(value = "TypeList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> typeList;

    /**
     * 第三方卡券类型 1. 猫酷券系统  2：集团券系统
     */
    @Deprecated
    @TableField("CouponSysType")
    private int couponSysType;

    /**
     * 是否需要审核商户券（true：需要审核：false或没有该字段：不需要审核）
     */
    @Deprecated
    @TableField("IsAuditShopRule")
    private boolean isAuditShopRule;

    /**
     * 默认构造函数
     */
    public CouponConfig() {
        this.typeList = new ArrayList<>();
    }

    public boolean getIsWXCoupon() {
        return this.isWXCoupon;
    }

    public void setIsWXCoupon(boolean WXCoupon) {
        this.isWXCoupon = WXCoupon;
    }

    public boolean getIsWXAPN() {
        return this.isWXAPN;
    }

    public void setIsWXAPN(boolean WXAPN) {
        this.isWXAPN = WXAPN;
    }

    public boolean getIsVerifyPhone() {
        return this.isVerifyPhone;
    }

    public void setIsVerifyPhone(boolean verifyPhone) {
        this.isVerifyPhone = verifyPhone;
    }

    public boolean getIsAllowCancelRecord() {
        return this.isAllowCancelRecord;
    }

    public void setIsAllowCancelRecord(boolean allowCancelRecord) {
        this.isAllowCancelRecord = allowCancelRecord;
    }

    public boolean getIsAuditShopRule() {
        return this.isAuditShopRule;
    }

    public void setIsAuditShopRule(boolean auditShopRule) {
        this.isAuditShopRule = auditShopRule;
    }
}
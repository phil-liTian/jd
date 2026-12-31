package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import lombok.Data;

import java.io.Serializable;

/**
 * 券核销撤销（进行核销撤销的券的结果），返回
 */
@Data
public class CouponInfoCancelVerifi implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     *
     * @deprecated 改用 {@link #nodeID}（组织架构核销方节点ID）
     */
    @Deprecated
    private Long mallID;

    /**
     * 核销方节点ID（组织架构）
     */
    private Long nodeID;

    /**
     * 用户ID
     */
    private Long userID;

    /**
     * 券码
     */
    private String vCode;

    /**
     * 券ID
     */
    private Long cviiD;

    /**
     * 券模板ID
     */
    private Long cvrid;

    /**
     * 操作是否成功
     */
    private Boolean isSuccess;

    /**
     * 撤销核销次数
     */
    private Long cancelCount;

    /**
     * 使用状态（单券状态）
     */
    private int useState;

    /**
     * 类型
     */
    private Integer code;

    /**
     * 操作描述
     */
    private String msg;

    public CouponInfoCancelVerifi() {
        this.code = 1;
        this.msg = "Success";
    }
}

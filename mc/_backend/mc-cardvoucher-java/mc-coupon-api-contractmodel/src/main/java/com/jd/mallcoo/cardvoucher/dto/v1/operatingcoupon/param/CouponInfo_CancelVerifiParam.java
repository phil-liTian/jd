package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 要核销的券信息【参数】
 */
@Data
public class CouponInfo_CancelVerifiParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     *
     * @deprecated 改用 {@link #nodeID}（组织架构核销方节点ID）
     */
    @Deprecated
    private Long mallID;

    /**
     * 商家(商家帐号登录时传入)
     *
     * @deprecated 改用 {@link #nodeID}（组织架构核销方节点ID）
     */
    @Deprecated
    private Long shopID;

    /**
     * 核销方节点ID（组织架构）
     * <p>
     * 回退：nodeID &gt; shopID &gt; mallID
     */
    private Long nodeID;

    /**
     * 用户ID（撤销核销必传，撤销核销check接口可以不传）
     * 废弃，撤销核销和撤销核销Check时不必传入
     */
    private Long userID;

    /**
     * 券码【必填】
     */
    private String vCode;

    /**
     * 撤销原因类型（撤销核销check接口可以不传）
     */
    private List<Integer> cancelTypeList;

    /**
     * 撤销核销原因描述（撤销核销check接口可以不传）
     */
    private String cancelDesc;

    public CouponInfo_CancelVerifiParam() {
        this.cancelTypeList = new java.util.ArrayList<>();
    }
}

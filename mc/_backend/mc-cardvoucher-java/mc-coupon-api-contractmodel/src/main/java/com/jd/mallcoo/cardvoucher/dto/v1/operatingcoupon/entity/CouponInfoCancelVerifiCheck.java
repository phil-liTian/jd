package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 撤销核销 Check 实体
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CouponInfoCancelVerifiCheck extends CouponInfoCancelVerifi implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 卡券类型
     */
    private int type;

    /**
     * 卡券名称
     */
    private String name;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 卡券副标题
     */
    private String subtitle;

    /**
     * 核销时间（如果已核销的话，则有核销时间）
     */
    private LocalDateTime operatorTime;

    /**
     * 券核销节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    private int useNodeType;

    /**
     * 券核销节点ID
     */
    private long useNodeID;

    /**
     * 券核销节点名
     */
    private String useNodeName;

    /**
     * 核销业务（核销来源：1猫管家 2后台 3口令核销 4系统 6开放平台）
     */
    private int verificationSource;

    /**
     * 用户昵称
     */
    private String nickName;
}

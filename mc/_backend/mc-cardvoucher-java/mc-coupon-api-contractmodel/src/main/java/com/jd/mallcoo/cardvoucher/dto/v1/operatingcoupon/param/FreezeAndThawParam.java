package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import lombok.Data;

import java.io.Serializable;

/**
 * [券冻结和解冻接口]参数
 */
@Data
public class FreezeAndThawParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     * @deprecated 已废弃，改用 {@link #nodeID}，本接口不再读取
     */
    @Deprecated
    private Long mallID;

    /**
     * 操作方节点ID【必填】（冻结/解冻操作方节点ID，按券上 SendNodeID 匹配）
     */
    private Long nodeID;

    /**
     * 用户ID【选填（填则查询此用户下的，不填则不分用户）】
     */
    private Long userID;

    /**
     * 事务ID【二者选其一】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）
     */
    private String bussinessID;

    /**
     * 券ID【二者选其一】（此字段优先级最高，一旦有值则只使用此字段并且忽略【事物ID】字段，请谨慎操作）
     */
    private Long couponID;

    /**
     * 是否冻结【必填】（true：冻结 false：解冻[恢复正常]）
     */
    private Boolean isFreeze;

    /**
     * 变更渠道【必填】（CouponChangeChannelV2枚举）
     */
    private int changeChannel;

    /**
     * 变更平台【必填】（CouponChangePlatformV2枚举）
     */
    private int changePlatform;

    /**
     * 变更人ID【必填】（如果是系统操作这里填写【1】）
     */
    private Long changePeopleID;

    /**
     * 变更人【必填】（如果是系统操作这里填写【团购系统、券系统...】）
     */
    private String changePeople;
}

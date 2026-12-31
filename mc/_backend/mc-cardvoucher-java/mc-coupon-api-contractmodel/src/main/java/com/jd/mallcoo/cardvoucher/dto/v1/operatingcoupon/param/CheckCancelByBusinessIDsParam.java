package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;
import java.io.Serializable;
import java.util.List;

/**
 * 校验多BusinessID取消参数
 */
@Data
public class CheckCancelByBusinessIDsParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     *
     * @deprecated 已废弃，改用 {@link #nodeID}（与券上 SendNodeID 匹配）
     */
    @Deprecated
    private Long mallID;

    /**
     * 操作方节点ID【必填】（与券上 CardVoucherInfoV2.SendNodeID 匹配）
     */
    private Long nodeID;

    /**
     * 用户ID【选填（填则查询此用户下的，不填则不分用户）】
     */
    private Long uid;

    /**
     * 事务ID【必填】
     */
    private List<String> bussinessIDs;
}

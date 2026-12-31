package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 按券码批量撤销参数
 */
@Data
@Schema(description = "按券码批量撤销参数")
public class CancelByVCodesParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     *
     * @deprecated 已废弃，改用 {@link #nodeID}（与券上 SendNodeID 匹配）
     */
    @Deprecated
    @Schema(description = "商场ID【已废弃，改用 nodeID】")
    private Long mallID;

    /**
     * 操作方节点ID【必填】（与券上 CardVoucherInfoV2.SendNodeID 匹配）
     */
    @Schema(description = "操作方节点ID【必填】（与券上 SendNodeID 匹配）")
    private Long nodeID;

    /**
     * 用户ID【选填（填则查询此用户下的，不填则不分用户）】
     */
    @Schema(description = "用户ID【选填（填则查询此用户下的，不填则不分用户）】")
    private Long uid;

    /**
     * 券码集合【必填】
     */
    @Schema(description = "券码集合【必填】")
    private List<String> vCodes;

    /**
     * 变更渠道【必填】
     */
    @Schema(description = "变更渠道【必填】")
    private Integer changeChannel;

    /**
     * 变更人ID【必填】
     */
    @Schema(description = "变更人ID【必填】")
    private Long changePeopleID;

    /**
     * 变更人【必填】
     */
    @Schema(description = "变更人【必填】")
    private String changePeople;

    /**
     * 变更平台【必填】
     */
    @Schema(description = "变更平台【必填】")
    private Integer changePlatform;
}

package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetGroupOrderListModel {

    /**
     * 主键
     */
    @JsonProperty("ID")
    @Schema(description = "主键")
    private Long ID;

    /**
     * 拼单编号
     */
    @JsonProperty("GroupOrderId")
    @Schema(description = "拼单编号")
    private String groupOrderId;

    /**
     * 成团方式
     */
    @JsonProperty("FoundGroupWayDesc")
    @Schema(description = "成团方式")
    private String foundGroupWayDesc;

    // 团购信息
    /**
     * 团购Id
     */
    @JsonProperty("TuanId")
    @Schema(description = "团购Id")
    private Long tuanId;

    /**
     * 团购名称
     */
    @JsonProperty("GoodsName")
    @Schema(description = "团购名称")
    private String goodsName;

    /**
     * 成团人数
     */
    @JsonProperty("GroupPeopleNumber")
    @Schema(description = "成团人数")
    private Integer groupPeopleNumber;

    /**
     * 参团人数
     */
    @JsonProperty("OfferedNumber")
    @Schema(description = "参团人数")
    private Integer offeredNumber;

    /**
     * 是否有拼主价
     */
    @JsonProperty("HasMasterPriceDesc")
    @Schema(description = "是否有拼主价")
    private String hasMasterPriceDesc;

    // 状态
    /**
     * 拼单状态描述
     */
    @JsonProperty("GroupStatusDesc")
    @Schema(description = "拼单状态描述")
    private String groupStatusDesc;

    // 时间
    /**
     * 开团时间
     */
    @JsonProperty("OpenGroupTime")
    @Schema(description = "开团时间")
    private String openGroupTime;

    /**
     * 成团时间
     */
    @JsonProperty("FoundGroupSuccessTime")
    @Schema(description = "成团时间")
    private String foundGroupSuccessTime;

    // 团长信息
    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场Id")
    private Long mallId;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;
}

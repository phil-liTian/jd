package com.jd.mallcoo.cardvoucher.contract.dto.mp.donation;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券转赠记录列表分页Request
 */
@Data
@Schema(description = "券转赠记录列表分页Request")
public class DonationPageListView {

    /**
     * 组织节点ID列表（服务端从登录态注入，前端不传）
     */
    @Schema(description = "组织节点ID列表（服务端注入）", hidden = true)
    private List<Long> nodeIdList;

    /**
     * 券明细ID列表（服务端按券明细筛选条件解析，前端不传）
     */
    @Schema(description = "券明细ID列表（服务端注入）", hidden = true)
    private List<Long> couponIdList;

    /**
     * 券模板编号
     */
    @JsonProperty("CVRNo")
    @Schema(description = "券模板编号")
    private String cvrNo;

    /**
     * 券名称
     */
    @JsonProperty("CVIName")
    @Schema(description = "券名称")
    private String cviName;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 券ID（后台通过 VCode 查询券表得来）
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID（后台通过 VCode 查询券表得来）", hidden = true)
    private Long couponID;

    /**
     * 券渠道（猫酷券、微信券、……）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券渠道（猫酷券、微信券、……）")
    private Integer platformType;

    /**
     * 商场券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "商场券模板ID")
    private Long cvrid;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 赠与人UID
     */
    @JsonProperty("BestowUserID")
    @Schema(description = "赠与人UID")
    private Long bestowUserID;

    /**
     * 赠与人手机号
     */
    @JsonProperty("BestowMobile")
    @Schema(description = "赠与人手机号")
    private String bestowMobile;

    /**
     * 受赠人UID
     */
    @JsonProperty("AcceptUserID")
    @Schema(description = "受赠人UID")
    private Long acceptUserID;

    /**
     * 受赠人手机号
     */
    @JsonProperty("AcceptMobile")
    @Schema(description = "受赠人手机号")
    private String acceptMobile;

    /**
     * 转赠状态
     * <p>枚举类型: DonationState</p>
     */
    @JsonProperty("DonationState")
    @Schema(description = "转赠状态")
    private Integer donationState;

    /**
     * 发券时间-开始
     */
    @JsonProperty("IssueTimeBegin")
    @Schema(description = "发券时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime issueTimeBegin;

    /**
     * 发券时间-结束
     */
    @JsonProperty("IssueTimeEnd")
    @Schema(description = "发券时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime issueTimeEnd;

    /**
     * 券发放方类型（OrgNodeType）
     */
    @JsonProperty("SendNodeType")
    @Schema(description = "券发放方类型")
    private Integer sendNodeType;

    /**
     * 发放方名称
     */
    @JsonProperty("SendNodeName")
    @Schema(description = "发放方")
    private String sendNodeName;

    /**
     * 发放业务（中文描述或渠道ID，服务端解析）
     */
    @JsonProperty("SendBusiness")
    @Schema(description = "发放业务")
    private String sendBusiness;

    /**
     * 发放业务枚举值（服务端从 SendBusiness 解析，前端可不传）
     */
    @Schema(description = "发放业务枚举值（服务端注入）", hidden = true)
    private Integer sendChannel;

    /**
     * 发放业务一级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID1")
    @Schema(description = "发放业务一级渠道ID")
    private String thirdPartyChannelID1;

    /**
     * 发放业务二级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID2")
    @Schema(description = "发放业务二级渠道ID")
    private String thirdPartyChannelID2;

    /**
     * 发放业务三级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID3")
    @Schema(description = "发放业务三级渠道ID")
    private String thirdPartyChannelID3;

    /**
     * 发放业务四级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID4")
    @Schema(description = "发放业务四级渠道ID")
    private String thirdPartyChannelID4;

    /**
     * 赠与发起时间-开始
     */
    @JsonProperty("CreateTimeBegin")
    @Schema(description = "赠与发起时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeBegin;

    /**
     * 赠与发起时间-结束
     */
    @JsonProperty("CreateTimeEnd")
    @Schema(description = "赠与发起时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeEnd;

    /**
     * 受赠领取时间-开始
     */
    @JsonProperty("AcceptTimeBegin")
    @Schema(description = "受赠领取时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime acceptTimeBegin;

    /**
     * 受赠领取时间-结束
     */
    @JsonProperty("AcceptTimeEnd")
    @Schema(description = "受赠领取时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime acceptTimeEnd;

    /**
     * 当前页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "当前页码")
    private Integer pageIndex;

    /**
     * 显示条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "显示条数")
    private Integer pageSize;

    public DonationPageListView() {
        this.pageSize = 10;
        this.pageIndex = 1;
    }

}

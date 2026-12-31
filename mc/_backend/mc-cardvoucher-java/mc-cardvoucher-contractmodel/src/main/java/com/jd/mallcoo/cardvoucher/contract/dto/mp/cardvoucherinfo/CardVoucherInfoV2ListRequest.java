package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BasePageListParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;

/**
 * 券明细V2分页查询请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券明细V2分页查询请求")
public class CardVoucherInfoV2ListRequest extends BasePageListParam {

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券码来源（是否第三方券码）")
    private Boolean isThirdVCode;

    @Schema(description = "券创建方类型")
    private Integer createNodeType;

    @Schema(description = "券创建方")
    private Long createNodeId;

    @Schema(description = "三方名")
    private String thirdPartyName;

    @Schema(description = "券类型")
    private Integer type;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券码")
    private String vCode;

    @Schema(description = "券状态")
    private Integer state;

    @Schema(description = "转赠功能状态")
    private Boolean isDonation;

    @Schema(description = "券码生效时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTimeBegin;

    @Schema(description = "券码生效时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTimeEnd;

    @Schema(description = "券码失效时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime overdueTimeBegin;

    @Schema(description = "券码失效时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime overdueTimeEnd;

    @Schema(description = "手机号")
    private String mobile;

    @Schema(description = "用户昵称")
    private String nickName;

    @Schema(description = "UID")
    private Long userID;

    @Schema(description = "券使用须知")
    private String useInfo;

    @Schema(description = "券可核销业务")
    private Integer verificationSource;

    @Schema(description = "券模板可核销方")
    private Long orgVerifyNodeId;

    @Schema(description = "券可发放业务")
    private Long putInChannelId;

    @Schema(description = "券模板可发放方")
    private Long orgSendNodeId;

    @Schema(description = "发放时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeBegin;

    @Schema(description = "发放时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeEnd;

    @Schema(description = "券发放方类型")
    private Integer sendNodeType;

    @Schema(description = "券发放方")
    private Long sendNodeId;

    @Schema(description = "发放业务")
    private String thirdPartyID;

    @Schema(description = "发放业务一级渠道ID")
    private String thirdPartyChannelID1;

    @Schema(description = "发放业务二级渠道ID")
    private String thirdPartyChannelID2;

    @Schema(description = "发放业务三级渠道ID")
    private String thirdPartyChannelID3;

    @Schema(description = "发放业务四级渠道ID")
    private String thirdPartyChannelID4;

    @Schema(description = "券使用状态")
    private Integer useState;

    @Schema(description = "券核销方类型")
    private Integer useNodeType;

    @Schema(description = "券核销方")
    private Long useNodeId;

    @Schema(description = "核销业务")
    private String useChannelID1;

    @Schema(description = "核销时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeBegin;

    @Schema(description = "核销时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeEnd;

    @Schema(description = "核销人账号")
    private String operatorName;

    @Schema(description = "核销业务一级渠道ID")
    private String useChannelID1Filter;

    @Schema(description = "核销业务二级渠道ID")
    private String useChannelID2;

    @Schema(description = "核销业务三级渠道ID")
    private String useChannelID3;

    @Schema(description = "核销业务四级渠道ID")
    private String useChannelID4;
}

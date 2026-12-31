package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券明细V2分页列表单条记录
 */
@Data
@Schema(description = "券明细V2列表项")
public class CardVoucherInfoV2ListItemDTO {

    @Schema(description = "券明细ID")
    private Long id;

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券码来源")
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

//    @Schema(description = "券说明信息")
//    private String couponDesc;

    @Schema(description = "券码有效期-生效时间")
    private LocalDateTime enableTime;

    @Schema(description = "券码有效期-失效时间")
    private LocalDateTime overdueTime;

    @Schema(description = "可用时段")
    private String availableTime;

    @Schema(description = "单张成本（元）")
    private Double singleCosts;

    @Schema(description = "单张补贴（元）")
    private Double subsidy;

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


    @Schema(description = "发放时间")
    private LocalDateTime createTime;

    @Schema(description = "券发放方类型")
    private Integer sendNodeType;

    @Schema(description = "券发放方")
    private Long sendNodeId;

    @Schema(description = "券发放方")
    private String sendNodeName;

    @Schema(description = "发放业务")
    private int sendSource;


    @Schema(description = "发放业务一级渠道ID")
    private String thirdPartyChannelID1;

    @Schema(description = "发放业务二级渠道ID")
    private String thirdPartyChannelID2;

    @Schema(description = "发放业务三级渠道ID")
    private String thirdPartyChannelID3;

    @Schema(description = "发放业务四级渠道ID")
    private String thirdPartyChannelID4;

    @Schema(description = "三方券模板编号")
    private String tprNo;

    @Schema(description = "三方券业务参数")
    private String tprCustomParam;

    @Schema(description = "转赠功能状态")
    private Boolean isDonation;

    @Schema(description = "转赠上限")
    private Integer donationCount;

    @Schema(description = "券使用状态")
    private Integer useState;

    @Schema(description = "券核销方类型")
    private Integer useNodeType;

    @Schema(description = "券核销主体")
    private Long useNodeId;

    @Schema(description = "券核销方")
    private String useNodeName;


    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

    @Schema(description = "核销人账号")
    private String operatorName;

    @Schema(description = "核销业务")
    private int useSource;

    @Schema(description = "核销业务一级渠道ID")
    private String useChannelID1;

    @Schema(description = "核销业务二级渠道ID")
    private String useChannelID2;

    @Schema(description = "核销业务三级渠道ID")
    private String useChannelID3;

    @Schema(description = "核销业务四级渠道ID")
    private String useChannelID4;

    @Schema(description = "可核销业务（中文名称列表）")
    private List<String> useChannels;

    @Schema(description = "可发放业务")
    private List<String> sendChannels;

    @Schema(description = "可发放方列表")
    private List<CardVoucherRuleOrgDTO> sendOrgs;

    @Schema(description = "可核销方列表")
    private List<CardVoucherRuleOrgDTO> verifyOrgs;
}

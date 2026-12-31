package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "团购信息")
public class GroupFoundDto {

    @Schema(description = "主键")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "团长头像")
    @JsonProperty("LeaderAvatar")
    private String leaderAvatar;

    @Schema(description = "团长昵称")
    @JsonProperty("LeaderNickName")
    private String leaderNickName;

    @Schema(description = "成团人数")
    @JsonProperty("GroupPeopleNumber")
    private Integer groupPeopleNumber;

    @Schema(description = "参团人数")
    @JsonProperty("OfferedNumber")
    private Integer offeredNumber;

    @Schema(description = "过期时间")
    @JsonProperty("ExpireTime")
    private Long expireTime;

    @Schema(description = "拼单成功时间")
    @JsonProperty("FormSuccessTime")
    private Long formSuccessTime;

    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private Long mallId;

    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private Long tuanId;

    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    @Schema(description = "是否已经参与")
    @JsonProperty("IsOffered")
    private Boolean isOffered;

    @Schema(description = "判断该客户是否拼主")
    @JsonProperty("IsMaster")
    private Boolean isMaster;

    @Schema(description = "参团订单号")
    @JsonProperty("OfferedOrderID")
    private String offeredOrderId;

    @Schema(description = "拼团状态")
    @JsonProperty("GroupStatus")
    private Integer groupStatus;

    @JsonProperty("GroupMemberInfos")
    private List<GroupMemberInfo> groupMemberInfos;

}



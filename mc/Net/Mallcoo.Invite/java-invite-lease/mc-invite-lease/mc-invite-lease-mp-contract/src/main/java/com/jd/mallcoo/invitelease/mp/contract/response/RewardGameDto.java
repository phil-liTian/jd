package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 奖励游戏DTO
 * @author mallcoo
 */
@Schema(description = "奖励游戏DTO")
public class RewardGameDto extends BaseDTO {

    @Schema(description = "游戏编号")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "游戏类型")
    @JsonProperty("TypeName")
    private String typeName;

    @Schema(description = "类型id")
    @JsonProperty("TypeId")
    private Integer typeId;

    @Schema(description = "游戏名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "有效期-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("EStartTime")
    private LocalDateTime eStartTime;

    @Schema(description = "有效期-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("EEndTime")
    private LocalDateTime eEndTime;

    @Schema(description = "机会数")
    @JsonProperty("RewardCount")
    private Integer rewardCount;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "游戏地址")
    @JsonProperty("Url")
    private String url;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public Integer getTypeId() {
        return typeId;
    }

    public void setTypeId(Integer typeId) {
        this.typeId = typeId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public LocalDateTime geteStartTime() {
        return eStartTime;
    }

    public void seteStartTime(LocalDateTime eStartTime) {
        this.eStartTime = eStartTime;
    }

    public LocalDateTime geteEndTime() {
        return eEndTime;
    }

    public void seteEndTime(LocalDateTime eEndTime) {
        this.eEndTime = eEndTime;
    }

    public Integer getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(Integer rewardCount) {
        this.rewardCount = rewardCount;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
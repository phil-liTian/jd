package com.jd.mallcoo.custom.contract.dto.szytjr;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class QueryMallCardResponse {

    @ApiModelProperty(value = "是否钻卡",name = "HasDiamond")
    @JsonProperty("HasDiamond")
    private Boolean hasDiamond;

    @ApiModelProperty(value = "性别",name = "Gender")
    @JsonProperty("Gender")
    private Integer gender;

    @ApiModelProperty(value = "积分",name = "Bonus")
    @JsonProperty("Bonus")
    private Double bonus;

    @ApiModelProperty(value = "会员姓名",name = "UserName")
    @JsonProperty("UserName")
    private String userName;

    @ApiModelProperty(value = "会员注册时间",name = "CreateTime")
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    public Boolean getHasDiamond() {
        return hasDiamond;
    }

    public void setHasDiamond(Boolean hasDiamond) {
        this.hasDiamond = hasDiamond;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}

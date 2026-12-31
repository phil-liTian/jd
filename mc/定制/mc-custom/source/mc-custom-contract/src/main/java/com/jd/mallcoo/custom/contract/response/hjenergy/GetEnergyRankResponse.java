package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

public class GetEnergyRankResponse {
    @ApiModelProperty(value = "昵称")
    private String nickName;

    @ApiModelProperty(value = "姓名")
    private String userName;

    @ApiModelProperty(value = "总能量值")
    private Long totalEnergyValue;

    @ApiModelProperty(value = "排名")
    private Integer rank;


    @ApiModelProperty(value = "排行描述")
    private String rankDes;

    public String getRankDes() {
        return rankDes;
    }

    public void setRankDes(String rankDes) {
        this.rankDes = rankDes;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(Long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }
}

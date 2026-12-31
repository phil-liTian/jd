package com.jd.mallcoo.custom.core.client.thirdapi.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.HashMap;
import java.util.List;

public class GetBonusListModel extends  BaseModel {
    /**
     * 积分详情列表
     */
    @JsonProperty("Details")
    private List<BonusDetailModel> details;

    /**
     * 总数量
     */
    @JsonProperty("Count")
    private Integer count;

    /**
     * 总积分 (调用接口单独获取)
     */
    @JsonProperty("Bonus")
    private Double bonus;

    @JsonProperty("MemberInfo")

    private MemberInfoModel memberInfo;
    /**
     * 扩展参数
     */
    @JsonProperty("Extends")
    private HashMap<String, Object> Extends;

    public List<BonusDetailModel> getDetails() {
        return details;
    }

    public void setDetails(List<BonusDetailModel> details) {
        this.details = details;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public MemberInfoModel getMemberInfo() {
        return memberInfo;
    }

    public void setMemberInfo(MemberInfoModel memberInfo) {
        this.memberInfo = memberInfo;
    }

    public HashMap<String, Object> getExtends() {
        return Extends;
    }

    public void setExtends(HashMap<String, Object> anExtends) {
        Extends = anExtends;
    }
}

package com.jd.mallcoo.custom.mp.contract.dto.taikoo;

import com.jd.mallcoo.custom.mp.contract.response.taikoo.TglCardLevelDto;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/9 15:41
 * @Desc TODO
 */
public class MemberSpLevelDto {

    /**
     * 所属商场ID
     */
    private Long relatedMallId;

    /**
     * 所属商场
     */
    private String relatedMallCode;

    /**
     * 所属商场名称
     */
    private String relatedMallName;

    /**
     * 会员卡级别
     */
    private List<TglCardLevelDto> memberLevels;

    public Long getRelatedMallId() {
        return relatedMallId;
    }

    public void setRelatedMallId(Long relatedMallId) {
        this.relatedMallId = relatedMallId;
    }

    public String getRelatedMallCode() {
        return relatedMallCode;
    }

    public void setRelatedMallCode(String relatedMallCode) {
        this.relatedMallCode = relatedMallCode;
    }

    public String getRelatedMallName() {
        return relatedMallName;
    }

    public void setRelatedMallName(String relatedMallName) {
        this.relatedMallName = relatedMallName;
    }

    public List<TglCardLevelDto> getMemberLevels() {
        return memberLevels;
    }

    public void setMemberLevels(List<TglCardLevelDto> memberLevels) {
        this.memberLevels = memberLevels;
    }
}

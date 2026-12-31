package com.jd.mallcoo.crm.contract.response.dto;

import java.util.ArrayList;
import java.util.List;

/**
 * @author zzc
 */
public class GradeMarginConditionDTO {
    /**
     * 目标会员卡名称
     */
    public String memberCardName;
    /**
     * 目标会员卡ID
     */
    public long memberCardId;
    /**
     * 当前会员卡ID
     */
    public long currentMemberCardId;
    /**
     * 当前会员卡名称
     */
    public String currentMemberCardName;
    /**
     * 升级会员卡条件集合
     */
    public List<GradeConditionDTO> gradeConditionList;

    public GradeMarginConditionDTO() {
        this.gradeConditionList = new ArrayList<>();
    }
}

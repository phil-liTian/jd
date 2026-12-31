package com.jd.mallcoo.crm.contract.response.dto;

import com.baomidou.mybatisplus.annotation.TableField;

public class GradeMarginConditionDTOV2 extends GradeMarginConditionDTO{
    /**
     * 条件类型，1代表“或”，2代表“且”
     */
    public Integer conditionType;
}

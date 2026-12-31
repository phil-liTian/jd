package com.jd.mallcoo.datarepair.domain;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @author yuanchengman
 * @date 2023-01-03
 */
public class BonusSimpleExcelModel {
    @ExcelProperty(value = "bonus_pool_id")
    private Long bonusPoolId;
    @ExcelProperty(value = "user_id")
    private Long userId;

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}

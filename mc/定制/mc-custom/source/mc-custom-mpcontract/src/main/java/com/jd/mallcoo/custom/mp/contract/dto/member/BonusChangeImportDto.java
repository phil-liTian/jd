package com.jd.mallcoo.custom.mp.contract.dto.member;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 11:05
 * @desc : 文件描述
 */
public class BonusChangeImportDto {

    /**
     * 手机号
     */
    @ExcelProperty("手机号")
    private String mobile;

    /**
     *积分值(正数为加，反之为减)
     */
    @ExcelProperty("扣减积分")
    private Integer decBonus;

    /**
     *积分值
     */
    @ExcelProperty("增加积分")
    private Integer addBonus;

    /**
     * 积分调整原因
     */
    @ExcelProperty("扣减原因")
    private String decReason;

    /**
     * 积分调整原因
     */
    @ExcelProperty("增加原因")
    private String addReason;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getDecBonus() {
        return decBonus;
    }

    public void setDecBonus(Integer decBonus) {
        this.decBonus = decBonus;
    }

    public Integer getAddBonus() {
        return addBonus;
    }

    public void setAddBonus(Integer addBonus) {
        this.addBonus = addBonus;
    }


    public String getDecReason() {
        return decReason;
    }

    public void setDecReason(String decReason) {
        this.decReason = decReason;
    }

    public String getAddReason() {
        return addReason;
    }

    public void setAddReason(String addReason) {
        this.addReason = addReason;
    }
}

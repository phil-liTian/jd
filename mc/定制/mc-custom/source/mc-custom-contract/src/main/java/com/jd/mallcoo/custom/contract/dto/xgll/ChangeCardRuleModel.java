package com.jd.mallcoo.custom.contract.dto.xgll;

/**
 * @author : penghaiqing3
 * @date : 2023/6/12 11:53
 * @desc : 文件描述
 */
public class ChangeCardRuleModel {
    /**
     * 酒店卡级编码
     */
    public String SlcGrade;
    /**
     * 猫酷当前卡级
     */
    public int McCurrent;
    /**
     * 猫酷目标卡级别
     */
    public int McTarget;
    /**
     * 是否生成保级记录
     */
    public Boolean IsRetention;
    /**
     * 保级延长时间(月份)
     */
    public int DelayMonths;
}

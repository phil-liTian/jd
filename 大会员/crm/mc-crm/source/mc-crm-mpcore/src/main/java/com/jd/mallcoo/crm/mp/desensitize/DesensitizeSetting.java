package com.jd.mallcoo.crm.mp.desensitize;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-02-18
 */
public class DesensitizeSetting {
    /**
     * 开启数据控制的业务代码列表
     */
    private List<Integer> bizCodes;
    /**
     * 允许查询的数据月数。
     */
    private Integer month;
    /**
     * 脱敏字段列表
     */
    private List<String> filedNames;

    public List<Integer> getBizCodes() {
        return bizCodes;
    }

    public void setBizCodes(List<Integer> bizCodes) {
        this.bizCodes = bizCodes;
    }

    public Integer getMonth() {
        return month;
    }

    public void setMonth(Integer month) {
        this.month = month;
    }

    public List<String> getFiledNames() {
        return filedNames;
    }

    public void setFiledNames(List<String> filedNames) {
        this.filedNames = filedNames;
    }
}

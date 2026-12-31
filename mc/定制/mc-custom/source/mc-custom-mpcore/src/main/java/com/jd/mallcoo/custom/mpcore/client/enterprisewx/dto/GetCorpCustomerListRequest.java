package com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:37
 * @desc : 文件描述
 */
public class GetCorpCustomerListRequest {
    /**
     * 查询游标，第一次不传。
     */
    private String cursor = "";
    /**
     * 	查询条数，最大值100（不传默认值100）
     */
    private int limit = 100;
    private int mallId = 0;
    /**
     * 客户经理ID集合
     */
    private List<String> qywxUserIds;

    public String getCursor() {
        return cursor;
    }

    public void setCursor(String cursor) {
        this.cursor = cursor;
    }

    public int getLimit() {
        return limit;
    }

    public void setLimit(int limit) {
        this.limit = limit;
    }

    public int getMallId() {
        return mallId;
    }

    public void setMallId(int mallId) {
        this.mallId = mallId;
    }

    public List<String> getQywxUserIds() {
        return qywxUserIds;
    }

    public void setQywxUserIds(List<String> qywxUserIds) {
        this.qywxUserIds = qywxUserIds;
    }
}

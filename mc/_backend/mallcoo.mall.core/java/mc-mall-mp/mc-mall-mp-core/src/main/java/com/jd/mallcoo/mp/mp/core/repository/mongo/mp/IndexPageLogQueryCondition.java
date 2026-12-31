package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import lombok.Getter;
import lombok.Setter;

/**
 * 页面日志查询条件
 * 用于封装页面日志列表查询的条件参数
 */
@Getter
@Setter
public class IndexPageLogQueryCondition {

    /** 商场ID */
    private Long mallID;

    /** 平台类型 */
    private Integer platForm;

    /** 页面类型 */
    private Integer pageType;

    /** 排序字段 */
    private String sortField;

    /** 排序方向 asc/desc */
    private String sortDirection;

    /** 页码（从1开始） */
    private Integer pageIndex = 1;

    /** 每页大小 */
    private Integer pageSize = 10;

    /**
     * 快速创建查询条件
     */
    public static IndexPageLogQueryCondition builder() {
        return new IndexPageLogQueryCondition();
    }

    public IndexPageLogQueryCondition mallID(Long mallID) {
        this.mallID = mallID;
        return this;
    }

    public IndexPageLogQueryCondition platForm(Integer platForm) {
        this.platForm = platForm;
        return this;
    }

    public IndexPageLogQueryCondition pageType(Integer pageType) {
        this.pageType = pageType;
        return this;
    }

    public IndexPageLogQueryCondition sortField(String sortField) {
        this.sortField = sortField;
        return this;
    }

    public IndexPageLogQueryCondition sortDirection(String sortDirection) {
        this.sortDirection = sortDirection;
        return this;
    }

    public IndexPageLogQueryCondition pageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
        return this;
    }

    public IndexPageLogQueryCondition pageSize(Integer pageSize) {
        this.pageSize = pageSize;
        return this;
    }
}
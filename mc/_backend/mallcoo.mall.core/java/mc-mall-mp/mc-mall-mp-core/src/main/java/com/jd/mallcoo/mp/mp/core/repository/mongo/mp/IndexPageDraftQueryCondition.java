package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import lombok.Getter;
import lombok.Setter;

/**
 * 页面草稿查询条件
 * 用于封装页面草稿列表查询的条件参数
 */
@Getter
@Setter
public class IndexPageDraftQueryCondition {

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

    /** 关键字（匹配页面名称/AppID/页面ID） */
    private String key;

    /**
     * 快速创建查询条件
     */
    public static IndexPageDraftQueryCondition builder() {
        return new IndexPageDraftQueryCondition();
    }

    public IndexPageDraftQueryCondition mallID(Long mallID) {
        this.mallID = mallID;
        return this;
    }

    public IndexPageDraftQueryCondition platForm(Integer platForm) {
        this.platForm = platForm;
        return this;
    }

    public IndexPageDraftQueryCondition pageType(Integer pageType) {
        this.pageType = pageType;
        return this;
    }

    public IndexPageDraftQueryCondition sortField(String sortField) {
        this.sortField = sortField;
        return this;
    }

    public IndexPageDraftQueryCondition sortDirection(String sortDirection) {
        this.sortDirection = sortDirection;
        return this;
    }

    public IndexPageDraftQueryCondition pageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
        return this;
    }

    public IndexPageDraftQueryCondition pageSize(Integer pageSize) {
        this.pageSize = pageSize;
        return this;
    }

    public IndexPageDraftQueryCondition key(String key) {
        this.key = key;
        return this;
    }
}
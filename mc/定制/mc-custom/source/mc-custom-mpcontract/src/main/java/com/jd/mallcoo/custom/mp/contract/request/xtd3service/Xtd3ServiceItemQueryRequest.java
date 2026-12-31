package com.jd.mallcoo.custom.mp.contract.request.xtd3service;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

/**
 * 新天地V3 MP 服务项分页查询请求
 */
public class Xtd3ServiceItemQueryRequest extends BasePageRequestV2 {

    /** 分类ID筛选（可选） */
    private Long categoryId;

    /** 关键字模糊搜索（服务名称） */
    private String keyword;

    /** 状态筛选（可选）：1=启用 2=停用 */
    private Integer bizStatus;

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}

package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/1/9 15:40
 * @Desc TODO
 */
public class MemberSpLevelsRequest extends BaseMallIDRequest {

    /**
     * 二级分类ID
     */
    private Long subCategoryId;

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }
}

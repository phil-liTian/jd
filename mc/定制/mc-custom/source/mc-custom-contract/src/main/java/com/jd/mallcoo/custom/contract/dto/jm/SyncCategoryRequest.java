package com.jd.mallcoo.custom.contract.dto.jm;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.contract.IValidate;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class SyncCategoryRequest implements ICustomValidate {
    /**
     * 业态父级id
     */
    private String categoryParentId;
    /**
     * 业态id
     */
    private String categoryId;
    /**
     * 业态名称
     */
    private String categoryName;
    /**
     * 启用状态
     * 1：启用
     * 0：禁用
     */
    private Integer isEnabledFlag;
    /**
     * 审核状态
     * 审核通过：30
     */
    private Integer approvalStatus;
    private String updator;
//    private Long updatorId;

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
//
//    public long getUpdatorId() {
//        return updatorId;
//    }
//
//    public void setUpdatorId(long updatorId) {
//        this.updatorId = updatorId;
//    }

    public String getCategoryParentId() {
        return categoryParentId;
    }

    public void setCategoryParentId(String categoryParentId) {
        this.categoryParentId = categoryParentId;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public Integer getIsEnabledFlag() {
        return isEnabledFlag;
    }

    public void setIsEnabledFlag(Integer isEnabledFlag) {
        this.isEnabledFlag = isEnabledFlag;
    }

    public Integer getApprovalStatus() {
        return approvalStatus;
    }

    public void setApprovalStatus(Integer approvalStatus) {
        this.approvalStatus = approvalStatus;
    }

    @Override
    public String validate() {
        if (StrUtil.isEmpty(categoryId)) {
            return "业态id不能为空";
        }
        if (StrUtil.isEmpty(categoryName)) {
            return "业态名称不能为空";
        }
        if (isEnabledFlag == null) {
            isEnabledFlag = 1;
        }
        if (approvalStatus == null) {

        }
        return null;
    }
}

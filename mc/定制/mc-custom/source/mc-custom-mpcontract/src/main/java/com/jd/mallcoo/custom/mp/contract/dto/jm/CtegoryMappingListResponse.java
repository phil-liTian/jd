package com.jd.mallcoo.custom.mp.contract.dto.jm;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.HashMap;

public class CtegoryMappingListResponse extends BaseDto {

    public Long mallid;
    
    private String categoryParentId;
    
    private String categoryId;
    
    private String categoryName;
    
    private Integer approvalStatus;

    
    private HashMap<Long, JMMallCooCategory> mallCooCategoryHashMap;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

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

    public Integer getApprovalStatus() {
        return approvalStatus;
    }

    public void setApprovalStatus(Integer approvalStatus) {
        this.approvalStatus = approvalStatus;
    }

    public HashMap<Long, JMMallCooCategory> getMallCooCategoryHashMap() {
        return mallCooCategoryHashMap;
    }

    public void setMallCooCategoryHashMap(HashMap<Long, JMMallCooCategory> mallCooCategoryHashMap) {
        this.mallCooCategoryHashMap = mallCooCategoryHashMap;
    }

    public static class JMMallCooCategory {
        
        private Long parentId;
        
        private Long id;

        public Long getParentId() {
            return parentId;
        }

        public void setParentId(Long parentId) {
            this.parentId = parentId;
        }

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }
    }
}

package com.jd.mallcoo.custom.pojo.mongo.custom.jm;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.HashMap;

@Document(value = "JMCategoryMapping")
@AutoRepository
public class JMCategoryMapping extends BusinessLongEntity {
    @Field("CategoryParentId")
    private String categoryParentId;
    @Field("CategoryId")
    private String categoryId;
    @Field("CategoryName")
    private String categoryName;
    @Field("ApprovalStatus")
    private Integer approvalStatus;

    @Field("MallCooCategoryHashMap")
    private HashMap<Long, JMMallCooCategory> mallCooCategoryHashMap;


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
        @Field("ParentId")
        private Long parentId;
        @Field("Id")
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

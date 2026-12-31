package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "HJSearchTypeBI")
public class HJSearchTypeBI extends HJSearckKeyBI {
    /**
     * 查找类型
     */
    @Field(value = "SearchType")
    private String searchType;
    /**
     * 选择项id
     */
    @Field(value = "ChekedId")
    private Long chekedId;
    /**
     * 选择项title
     */
    @Field(value = "CheckedTitle")
    private String checkedTitle;

    public String getSearchType() {
        return searchType;
    }

    public void setSearchType(String searchType) {
        this.searchType = searchType;
    }

    public Long getChekedId() {
        return chekedId;
    }

    public void setChekedId(Long chekedId) {
        this.chekedId = chekedId;
    }

    public String getCheckedTitle() {
        return checkedTitle;
    }

    public void setCheckedTitle(String checkedTitle) {
        this.checkedTitle = checkedTitle;
    }

}

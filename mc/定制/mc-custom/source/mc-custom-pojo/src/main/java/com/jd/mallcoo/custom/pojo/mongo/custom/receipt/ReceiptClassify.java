package com.jd.mallcoo.custom.pojo.mongo.custom.receipt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 活动分类
 */
@Document(collection = "ReceiptClassify")
public class ReceiptClassify extends BaseMallIdEntity {

    /**
     * 分类名称
     */
    @Field("ClassifyName")
    private String classifyName;

    /**
     * 启用状态
     * 1：启用
     * 0：禁用
     */
    @Field("Status")
    private Integer status;

    /**
     * 分类描述
     */
    @Field("Desc")
    private String desc;

    public String getClassifyName() {
        return classifyName;
    }

    public void setClassifyName(String classifyName) {
        this.classifyName = classifyName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}
package com.jd.mallcoo.custom.pojo.mongo.custom.receipt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 礼宾台
 */
@Document(collection = "ReceiptConcierge")
public class ReceiptConcierge extends BaseMallIdEntity {

    /**
     * 礼宾台名称
     */
    @Field("ConciergeName")
    private String conciergeName;

    /**
     * 启用状态
     * 1：启用
     * 0：禁用
     */
    @Field("Status")
    private Integer status;

    /**
     * 礼宾台描述
     */
    @Field("Desc")
    private String desc;

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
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
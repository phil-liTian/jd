package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @Author penghaiqing3
 * @Date 2025/4/28 16:10
 * @Desc 业态映射表
 */
@Document(collection = "CommercialMapper")
public class CommercialMapper extends BaseIDEntity{
    /**
     * 来源商场MallId
     */
    private long sourceMallId;

    /**
     * 父级业态ID
     */
    private int parentCommercialId;

    /**
     * 来源父级业态Id
     */
    private int sourceParentCommercialId;

    /**
     * 业态Id
     */
    private int commercialId;

    /**
     * 来源二级业态Id
     */
    private int sourceCommercialId;

    /**
     * 业态名称
     */
    private String commercialName;

    public String getCommercialName() {
        return commercialName;
    }

    public void setCommercialName(String commercialName) {
        this.commercialName = commercialName;
    }

    public long getSourceMallId() {
        return sourceMallId;
    }

    public void setSourceMallId(long sourceMallId) {
        this.sourceMallId = sourceMallId;
    }

    public int getParentCommercialId() {
        return parentCommercialId;
    }

    public void setParentCommercialId(int parentCommercialId) {
        this.parentCommercialId = parentCommercialId;
    }

    public int getSourceParentCommercialId() {
        return sourceParentCommercialId;
    }

    public void setSourceParentCommercialId(int sourceParentCommercialId) {
        this.sourceParentCommercialId = sourceParentCommercialId;
    }

    public int getCommercialId() {
        return commercialId;
    }

    public void setCommercialId(int commercialId) {
        this.commercialId = commercialId;
    }

    public int getSourceCommercialId() {
        return sourceCommercialId;
    }

    public void setSourceCommercialId(int sourceCommercialId) {
        this.sourceCommercialId = sourceCommercialId;
    }
}

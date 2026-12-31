package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-11-02
 */
@Document(collection = "XingHeBillboardDetails")
public class BillboardDetails extends BaseMallIdEntity {

    /**
     * 榜单Id
     */
    @Field(value = "ListId")
    private long listId;

    /**
     * 业务数据Id
     */
    @Field(value = "RefId")
    private long  refId;

    /**
     * 业务名称
     */
    @Field(value = "RefName")
    private String refName;
    /**
     * 上标签
     */
    @Field(value = "UpperLabel")
    private String  upperLabel;

    /**
     * 下标签
     */
    @Field(value = "LowerLabel")
    private String lowerLabel;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private Long rank;

    public Long getRank() {
        return rank;
    }

    public void setRank(Long rank) {
        this.rank = rank;
    }
    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public long getListId() {
        return listId;
    }

    public void setListId(long listId) {
        this.listId = listId;
    }

    public long getRefId() {
        return refId;
    }

    public void setRefId(long refId) {
        this.refId = refId;
    }

    public String getUpperLabel() {
        return upperLabel;
    }

    public void setUpperLabel(String upperLabel) {
        this.upperLabel = upperLabel;
    }

    public String getLowerLabel() {
        return lowerLabel;
    }

    public void setLowerLabel(String lowerLabel) {
        this.lowerLabel = lowerLabel;
    }
}

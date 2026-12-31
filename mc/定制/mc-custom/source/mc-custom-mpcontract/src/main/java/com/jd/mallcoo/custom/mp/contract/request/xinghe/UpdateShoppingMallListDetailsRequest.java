package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-11-02
 */
public class UpdateShoppingMallListDetailsRequest extends BaseMallIDRequest {
    /**
     * 榜单Id
     */
    @JsonProperty(value = "ListId")
    private long listId;
    /**
     * 业务数据Id
     */
    @JsonProperty(value = "Id")
    private long  id;
    /**
     * 业务数据Id
     */
    @JsonProperty(value = "RefId")
    private long  refId;

    /**
     * 业务名称
     */
    @JsonProperty(value = "RefName")
    private String refName;
    /**
     * 上标签
     */
    @JsonProperty(value = "UpperLabel")
    private String  upperLabel;

    /**
     * 下标签
     */
    @JsonProperty(value = "LowerLabel")
    private String lowerLabel;
    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private Long rank;

    public Long getRank() {
        return rank;
    }

    public void setRank(Long rank) {
        this.rank = rank;
    }

    public long getListId() {
        return listId;
    }

    public void setListId(long listId) {
        this.listId = listId;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getRefId() {
        return refId;
    }

    public void setRefId(long refId) {
        this.refId = refId;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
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

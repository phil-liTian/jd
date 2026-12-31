package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-11-02
 */
public class ShoppingMallListDetailsPageListRequest  extends BasePageRequest {
    /**
     * 榜单Id
     */
    @JsonProperty("ListId")
    private long listId;

    /**
     * 业务名称
     */
    @JsonProperty(value = "RefName")
    private String refName;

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
}

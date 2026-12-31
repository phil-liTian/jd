package com.jd.mallcoo.cardvoucher.client.org.dto.request;

import java.util.List;

/**
 * 根据businessID集合获取节点基础信息集合 请求
 */
public class GetNodeInfosByBusinessIDsRequest {
    private List<Long> BusinessIDList;

    public List<Long> getBusinessIDList() {
        return this.BusinessIDList;
    }

    public void setBusinessIDList(List<Long> businessIDList) {
        this.BusinessIDList = businessIDList;
    }
}

package com.jd.mallcoo.custom.mpcore.client.cmx.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:15
 * @desc : 文件描述
 */
public class GetCustomerListByManagerRequest {
    private Long MallID;
    private Integer SearchCount;
    private List<ManagerItemDto> ManagerItems;

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public Integer getSearchCount() {
        return SearchCount;
    }

    public void setSearchCount(Integer searchCount) {
        SearchCount = searchCount;
    }

    public List<ManagerItemDto> getManagerItems() {
        return ManagerItems;
    }

    public void setManagerItems(List<ManagerItemDto> managerItems) {
        ManagerItems = managerItems;
    }
}

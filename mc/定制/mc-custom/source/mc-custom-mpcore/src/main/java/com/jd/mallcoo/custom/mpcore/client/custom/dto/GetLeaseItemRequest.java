package com.jd.mallcoo.custom.mpcore.client.custom.dto;

public class GetLeaseItemRequest {

    public GetLeaseItemRequest(long mallID, int index, int size) {
        MallID = mallID;
        PageIndex = index;
        PageSize = size;
    }

    public long MallID;

    public int PageIndex;

    public int PageSize;
}

package com.jd.mallcoo.cardvoucher.mp.repository.log.model;

import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;

import java.util.List;

public class GetDataResult {
    private List<Object> dataList;
    private long count;
    private List<OperatingLog> opeList;

    public GetDataResult(List<Object> dataList, long count, List<OperatingLog> opeList) {
        this.dataList = dataList;
        this.count = count;
        this.opeList = opeList;
    }

    public List<Object> getDataList() { return dataList; }
    public long getCount() { return count; }
    public List<OperatingLog> getOpeList() { return opeList; }
}

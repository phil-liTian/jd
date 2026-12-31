package com.jd.mallcoo.custom.contract.dto.xadyc;

import java.util.List;

public class GetFreeSpaceNumByMallIDListResponse<T> {
    private List<T> list;
    private Long sum;

    public List<T> getList() {
        return list;
    }

    public void setList(List<T> list) {
        this.list = list;
    }

    public Long getSum() {
        return sum;
    }

    public void setSum(Long sum) {
        this.sum = sum;
    }
}

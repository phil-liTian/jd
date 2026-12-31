package com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:40
 * @desc : 文件描述
 */
public class GetCorpCustomerListResponse {
    private List<CorpCustomerDto> data;


    public List<CorpCustomerDto> getData() {
        return data;
    }

    public void setData(List<CorpCustomerDto> data) {
        this.data = data;
    }
}

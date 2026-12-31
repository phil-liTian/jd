package com.jd.mallcoo.custom.mpcore.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonAlias;

public class GetMallListModel {
    @JsonAlias("MallID")
    public Long mallId;

    @JsonAlias("MallName")
    public String mallName;

    @JsonAlias("Status")
    public Integer status;
}

package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonAlias;

public class GetMallListModel {
    @JsonAlias("MallID")
    public Long mallId;

    @JsonAlias("MallName")
    public String mallName;

    @JsonAlias("Status")
    public Integer status;
}

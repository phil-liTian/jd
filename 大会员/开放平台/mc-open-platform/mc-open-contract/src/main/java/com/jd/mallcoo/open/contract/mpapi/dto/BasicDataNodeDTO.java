package com.jd.mallcoo.open.contract.mpapi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.contract.mpapi.pojo.BasicDataNode;

public class BasicDataNodeDTO {

    @JsonProperty("nodeTree")
    private BasicDataNode node;

    public BasicDataNode getNode() {
        return node;
    }

    public void setNode(BasicDataNode node) {
        this.node = node;
    }
}

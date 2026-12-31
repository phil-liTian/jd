package com.jd.mallcoo.custom.contract.dto.hj;

public class OrderTypeResponse {
    private Integer typeRank;
    private Integer id;
    private String typeName;

    public Integer getTypeRank() {
        return typeRank;
    }

    public void setTypeRank(Integer typeRank) {
        this.typeRank = typeRank;
    }


    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }
}

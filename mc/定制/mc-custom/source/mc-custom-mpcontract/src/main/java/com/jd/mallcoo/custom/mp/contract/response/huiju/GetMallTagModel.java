package com.jd.mallcoo.custom.mp.contract.response.huiju;

public class GetMallTagModel {

    /// <summary>
    /// 名称
    /// </summary>
    private String name;

    /// <summary>
    /// 对应ID
    /// </summary>
    private long id;

    public GetMallTagModel() {
    }

    public GetMallTagModel(long id, String name) {
        this.name = name;
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}


package com.jd.mallcoo.invoicecenter.service.core.client.mall.dto;

public class RegionModel {
    //
    // 摘要:
    //     是否是否已开发（Depth=2）
    public boolean HasDeveloped;

    //
    // 摘要:
    //     是否是热门城市（Depth=2）
    public boolean IsHot;

    //
    // 摘要:
    //     ID
    public long ID;

    //
    // 摘要:
    //     父类ID
    public long ParentID;

    //
    // 摘要:
    //     名称
    public String Name;

    //
    // 摘要:
    //     级|省=1，市=2，区=3
    public int Depth;

    //
    // 摘要:
    //     邮编
    public String ZipCode;

}

package com.jd.mallcoo.invoicecenter.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 17:13
 * @desc : 文件描述
 */
public class MallItem {
    public MallItem(){}
    public MallItem(long mid,String name)
    {
        this.mallID=mid;
        this.mallName=name;
    }


    /**
     * 项目ID
     */
    private Long mallID;

    /**
     * 项目名称
     */
    private String mallName;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}

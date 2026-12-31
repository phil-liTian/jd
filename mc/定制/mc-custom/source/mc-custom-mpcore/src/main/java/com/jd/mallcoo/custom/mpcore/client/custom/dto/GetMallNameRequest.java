package com.jd.mallcoo.custom.mpcore.client.custom.dto;

import java.io.Serializable;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：
 */
public class GetMallNameRequest implements Serializable {

    private Long MallID;

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }


}

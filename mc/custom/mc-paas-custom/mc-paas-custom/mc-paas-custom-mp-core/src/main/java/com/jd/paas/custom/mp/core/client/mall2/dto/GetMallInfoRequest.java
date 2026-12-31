package com.jd.paas.custom.mp.core.client.mall2.dto;


/**
 * 获取商场信息请求参数
 *
 * @author xingyuyang
 * @date 20210524
 */
public class GetMallInfoRequest {

    /**
     * 商场Id
     */
    private long mallId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}

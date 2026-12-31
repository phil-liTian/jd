package com.jd.mallcoo.invoicecenter.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;

/**
 * @author : penghaiqing3
 * @date : 2023/7/28 11:04
 * @desc : 文件描述
 */
@ApiModel
public class BaseMallIdPageRequest extends BasePageRequest {
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long mallId;


    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}

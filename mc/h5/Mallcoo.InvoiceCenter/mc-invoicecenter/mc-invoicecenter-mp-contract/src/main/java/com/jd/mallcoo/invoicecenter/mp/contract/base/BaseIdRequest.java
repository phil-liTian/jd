package com.jd.mallcoo.invoicecenter.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;

/**
 * @author : penghaiqing3
 * @date : 2023/7/28 11:05
 * @desc : 文件描述
 */
@ApiModel
public class BaseIdRequest<T> extends BaseMallIdRequest{

    /**
     * 业务数据ID
     */
    @JsonProperty("ID")
    private T id;

    public T getId() {
        return id;
    }

    public void setId(T id) {
        this.id = id;
    }
}

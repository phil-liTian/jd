package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BasePageRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 17:01
 * @desc : 获取基础数据配置项
 */
public class BasicDataConfigListRequest extends BaseMallIdRequest {
    /**
     * 商场id
     */
    @JsonProperty("DataType")
    private Integer dataType;

    public Integer getDataType() {
        return dataType;
    }

    public void setDataType(Integer dataType) {
        this.dataType = dataType;
    }
}

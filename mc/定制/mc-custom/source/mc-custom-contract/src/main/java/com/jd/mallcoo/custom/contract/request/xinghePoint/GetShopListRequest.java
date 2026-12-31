package com.jd.mallcoo.custom.contract.request.xinghePoint;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetShopListRequest extends BaseMallIDRequest {


    @ApiModelProperty(value = "抵扣活动ID")
    private long id;

    @ApiModelProperty(value = "关键字")
    private String key;

    @ApiModelProperty(value = "楼层：1 ；业态：2")
    private Integer type;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}

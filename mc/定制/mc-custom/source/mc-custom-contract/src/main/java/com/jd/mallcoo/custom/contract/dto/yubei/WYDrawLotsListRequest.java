package com.jd.mallcoo.custom.contract.dto.yubei;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class WYDrawLotsListRequest extends BasePageRequest {

    /**
     * 0:可预约或即将可预约数据； 1:过期数据
     */
    @ApiModelProperty(value = "数据类型")
    private int dataType;

    public int getDataType() {
        return dataType;
    }

    public void setDataType(int dataType) {
        this.dataType = dataType;
    }
}

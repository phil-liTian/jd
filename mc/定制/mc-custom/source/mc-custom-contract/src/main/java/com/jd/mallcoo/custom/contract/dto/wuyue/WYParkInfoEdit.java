package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseDto;
import com.jd.mallcoo.custom.contract.base.Position;
import io.swagger.annotations.ApiModelProperty;

public class WYParkInfoEdit extends BaseDto {
    /**
     * 车场Id
     */
    @ApiModelProperty(value = "车场Id")
    private String parkId;

    /**
     * 车场名称
     */
    @ApiModelProperty(value = "车场名称")
    private String parkName;
    /**
     * 车场编号
     */
    @ApiModelProperty(value = "车场编号")
    private String parkNum;
    /**
     * 车场中心坐标
     */
    @ApiModelProperty(value = "车场中心坐标")
    private Position position;
    /**
     * 车场供应商
     */
    @ApiModelProperty(value = "车场供应商")
    private String parkSupplier;
}

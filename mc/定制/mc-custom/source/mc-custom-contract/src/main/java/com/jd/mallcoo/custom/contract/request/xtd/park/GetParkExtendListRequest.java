package com.jd.mallcoo.custom.contract.request.xtd.park;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 停车场配置列表查询请求（C端）
 *
 * @author liuxiaoqing45
 */
public class GetParkExtendListRequest extends BaseMallIDRequest {

    @ApiModelProperty("停车场名称（模糊搜索）")
    @JsonProperty("ParkName")
    private String parkName;

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }
}
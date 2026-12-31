package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel(value = "根据条件查询商场列表")
public class GetMallListByQueryRequest extends PageBaseRequest {
    @ApiModelProperty(value = "商场id列表")
    private List<Long> mallIds;

    @ApiModelProperty(value = "商场id")
    private Long mallId;

    @ApiModelProperty(value = "城市id")
    private Long cityId;

    @ApiModelProperty(value = "商场类型")
    private Integer mallType;

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    public Long getCityId() {
        return cityId;
    }

    public void setCityId(Long cityId) {
        this.cityId = cityId;
    }

    public Integer getMallType() {
        return mallType;
    }

    public void setMallType(Integer mallType) {
        this.mallType = mallType;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}

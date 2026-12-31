package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 礼宾台列表查询请求
 */
@ApiModel(value = "礼宾台列表查询请求")
public class ConciergeListRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "礼宾台名称（模糊查询）")
    private String conciergeName;

    @ApiModelProperty(value = "状态：1-启用，0-禁用")
    private Integer status;

    @ApiModelProperty(value = "礼宾台id列表")
    private List<Long> conciergeIds;

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public List<Long> getConciergeIds() {
        return conciergeIds;
    }

    public void setConciergeIds(List<Long> conciergeIds) {
        this.conciergeIds = conciergeIds;
    }
}
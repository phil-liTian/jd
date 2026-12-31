package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 根据分类ID获取权益信息响应DTO
 *
 * @author mallcoo
 */
@ApiModel
public class RightsByCategoryResponse {

    /**
     * 权益列表
     */
    @JsonProperty("rightsList")
    @ApiModelProperty(value = "权益列表")
    private List<XingdongRightsDto> rightsList;

    /**
     * 总记录数
     */
    @JsonProperty("totalCount")
    @ApiModelProperty(value = "总记录数")
    private long totalCount;

    public List<XingdongRightsDto> getRightsList() {
        return rightsList;
    }

    public void setRightsList(List<XingdongRightsDto> rightsList) {
        this.rightsList = rightsList;
    }

    public long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(long totalCount) {
        this.totalCount = totalCount;
    }
}
package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-07-27
 */
public class AppCommentLabelDto extends BaseDto {

    /**
     * 标签名称
     */
    @ApiModelProperty(value = "标签名称",name = "Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 状态
     * 1:启用
     * 0:禁用
     */
    @ApiModelProperty(value = "状态(1:启用,0:禁用)",name = "Status")
    @JsonProperty("Status")
    private  Integer status;
    /**
     * 权重
     */
    @ApiModelProperty(value = "权重",name = "Rank")
    @JsonProperty("Rank")
    private  long rank;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}

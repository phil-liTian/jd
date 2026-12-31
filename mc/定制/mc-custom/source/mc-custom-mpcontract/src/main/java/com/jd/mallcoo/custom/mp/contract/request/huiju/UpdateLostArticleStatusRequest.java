package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-21
 */
@ApiModel("更新失物状态")
public class UpdateLostArticleStatusRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    /**
     * 失物状态
     * -1:未找到
     * 0：无意义
     * 1:已找到
     */
    @ApiModelProperty(value = "失物状态( -1:未找到,0：无意义,  1:已找到)",name="LostArticleStatus")
    @JsonProperty("LostArticleStatus")
    private  Integer lostArticleStatus;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getLostArticleStatus() {
        return lostArticleStatus;
    }

    public void setLostArticleStatus(Integer lostArticleStatus) {
        this.lostArticleStatus = lostArticleStatus;
    }
}

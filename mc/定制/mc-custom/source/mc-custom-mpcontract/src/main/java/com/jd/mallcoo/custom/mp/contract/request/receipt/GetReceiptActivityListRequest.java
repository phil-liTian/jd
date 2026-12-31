package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 指定礼宾台
 * 有效期内的小票活动列表查询请求
 */
@ApiModel(value = "有效期内的小票活动列表查询请求")
public class GetReceiptActivityListRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "活动名称，支持模糊查询")
    private String activityName;

    @ApiModelProperty(value = "礼宾台ID")
    private Long conciergeId;

    @ApiModelProperty(value = "活动分类ID")
    private Long classifyId;

    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

}
package com.jd.mallcoo.custom.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-06-08
 */
@ApiModel(value = "打卡")
public class punchInRequest extends BaseMallIDRequest {
    /**
     * ActivityId
     */
    @ApiModelProperty(value = "活动ID")
    @JsonProperty("ActivityId")
    private  long activityId;

    @ApiModelProperty(value = "宣言")
    @JsonProperty("Declaration")
    private String declaration;
    @ApiModelProperty(value = "图片")
    @JsonProperty("Picture")
    private String picture;
    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getDeclaration() {
        return declaration;
    }

    public void setDeclaration(String declaration) {
        this.declaration = declaration;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }
}

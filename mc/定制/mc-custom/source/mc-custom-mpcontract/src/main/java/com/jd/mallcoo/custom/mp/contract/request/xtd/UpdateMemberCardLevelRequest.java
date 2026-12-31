package com.jd.mallcoo.custom.mp.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class UpdateMemberCardLevelRequest extends BaseMallIDRequest {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号",name ="Mobile" )
    private String mobile;
    /**
     * 标签ID
     */
    @JsonProperty("TagId")
    @ApiModelProperty(value = "标签ID",name ="TagId" )
    private Long tagId;
    /**
     * 卡级ID
     */
    @JsonProperty("MemberCardConfigId")
    @ApiModelProperty(value = "卡级ID",name ="MemberCardConfigId" )
    private Integer memberCardConfigId;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public Integer getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Integer memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }
}

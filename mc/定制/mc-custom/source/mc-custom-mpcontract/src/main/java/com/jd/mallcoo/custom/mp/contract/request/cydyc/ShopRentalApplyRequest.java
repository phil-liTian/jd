package com.jd.mallcoo.custom.mp.contract.request.cydyc;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalApplyRequest extends BasePageRequest {

    @ApiModelProperty(value = "品牌名称")
    private String companyName;

    @ApiModelProperty(value = "关注类型")
    private Integer followType;

    @ApiModelProperty(value = "申请提交时间 开始")
    private String createTimeStart;

    @ApiModelProperty(value = "申请提交时间 结束")
    private String createTimeEnd;

    public String getCompanyName() {
        return companyName;
    }

    public void setCompanyName(String companyName) {
        this.companyName = companyName;
    }

    public Integer getFollowType() {
        return followType;
    }

    public void setFollowType(Integer followType) {
        this.followType = followType;
    }

    public String getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(String createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public String getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(String createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}

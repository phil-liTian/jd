package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-21
 */
@ApiModel("变更领取状态")
public class UpdateLostArticleRegistrationStatusRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "Ids",name = "Ids")
    @JsonProperty("Ids")
    private List<Long> ids;
    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private Long id;
    /**
     * 招领状态
     * -2：已销毁
     * -1：已移交
     * 0：无意义
     * 1：未领取
     * 2:已领取
     */
    @ApiModelProperty(value = "招领状态（-2：已销毁，-1：已移交，0：无意义，1：未领取，2:已领取）",name = "RecruitmentStatus")
    @JsonProperty("RecruitmentStatus")
    private  int recruitmentStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public List<Long> getIds() {
        return ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }

    public int getRecruitmentStatus() {
        return recruitmentStatus;
    }

    public void setRecruitmentStatus(int recruitmentStatus) {
        this.recruitmentStatus = recruitmentStatus;
    }
}

package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.hj.HuiJuPageDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@ApiModel(value = "分页获取失物登记记录")
public class LostArticleRegistrationRecordRequest extends BaseMallIDRequest {
    /**
     * 分页数据
     */
    @ApiModelProperty(value = "分页数据",name = "Page")
    @JsonProperty("Page")
    private HuiJuPageDto page;

    /**
     * 1：客服台失物招领
     * 2：失物登记
     *项目类型
     */
    @ApiModelProperty(value = "项目类型（1：客服台失物招领，2：失物登记）",name="ProjectType")
    @JsonProperty("ProjectType")
    private  int projectType;

    /**
     * 失物状态
     * -1:未找到
     * 0：无意义
     * 1:已找到
     */
    @ApiModelProperty(value = "失物状态( -1:未找到,0：无意义,1:已找到)",name="LostArticleStatus")
    @JsonProperty("LostArticleStatus")
    private  Integer lostArticleStatus;

    public Integer getLostArticleStatus() {
        return lostArticleStatus;
    }

    public void setLostArticleStatus(Integer lostArticleStatus) {
        this.lostArticleStatus = lostArticleStatus;
    }

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }

    public HuiJuPageDto getPage() {
        return page;
    }

    public void setPage(HuiJuPageDto page) {
        this.page = page;
    }
}

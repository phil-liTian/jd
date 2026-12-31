package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-08-02
 */
public class LostArticleRegistrationRecordByParameterCodeRequest extends BaseMallIDRequest {
    /**
     * 原始ID
     */
    @JsonProperty("Id")
    private long id;

    /**
     * 1：客服台失物招领
     * 2：失物登记
     *项目类型
     */
    @JsonProperty("ProjectType")
    private  int projectType;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }
}

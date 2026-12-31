package com.jd.mallcoo.service.inner.contract.v1.taskz.param;

import com.jd.mallcoo.service.inner.contract.v1.taskz.entity.ChannelInformEntity_In;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 异步发券结果通知业务 接口入参DTO
 */
@ApiModel("异步发券结果通知业务 接口入参DTO")
public class ChannelInformParam {

    @ApiModelProperty(value = "异步发券任务发放结果", required = false)
    private List<ChannelInformEntity_In> resultInformList;

    public List<ChannelInformEntity_In> getResultInformList() {
        return resultInformList;
    }

    public void setResultInformList(List<ChannelInformEntity_In> resultInformList) {
        this.resultInformList = resultInformList;
    }
}

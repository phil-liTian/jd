package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.FailVCode;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 导入第三方券码 出参
 */
@ApiModel("导入第三方券码 出参")
public class ThirdVCodeBatchAddModel {

    @ApiModelProperty(value = "总数据量", required = false)
    private int SumCount;

    @ApiModelProperty(value = "失败的数量", required = false)
    private int FailureCount;

    @ApiModelProperty(value = "失败的券码集合", required = false)
    private List<FailVCode> FailureList;

    @ApiModelProperty(value = "成功的数量", required = false)
    private int SuccessCount;

    public int getSumCount() {
        return SumCount;
    }

    public void setSumCount(int sumCount) {
        SumCount = sumCount;
    }

    public int getFailureCount() {
        return FailureCount;
    }

    public void setFailureCount(int failureCount) {
        FailureCount = failureCount;
    }

    public List<FailVCode> getFailureList() {
        return FailureList;
    }

    public void setFailureList(List<FailVCode> failureList) {
        FailureList = failureList;
    }

    public int getSuccessCount() {
        return SuccessCount;
    }

    public void setSuccessCount(int successCount) {
        SuccessCount = successCount;
    }
}

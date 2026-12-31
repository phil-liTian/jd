package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Autor： ygm
 * @date： 2022/4/12
 * @description：
 */
public class UpdateTaskInfoByIdReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "主键ID")
    private Long id;

    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;

    @ApiModelProperty(value = "结算状态")
    private Integer settlementStatus;

    @Override
    public String validate() {
        if (id == null) {
            throw new BizException(-1, "主键ID不能为空");
        }
        if (examineStatus == null && settlementStatus == null) {
            throw new BizException(-1, "更新条件不能为空");
        }
        return null;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

    public Integer getSettlementStatus() {
        return settlementStatus;
    }

    public void setSettlementStatus(Integer settlementStatus) {
        this.settlementStatus = settlementStatus;
    }
}

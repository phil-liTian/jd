package com.jdd.mallcoo.risk.control.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
@ApiModel
public class RiskUserRecordUpdateRequest {
    /**
     * id
     */
    @ApiModelProperty(value = "id", required = true)
    private long id;
    /**
     * 操作类型，0：无操作，1：移入黑名单，2：移入白名单，3：移出黑名单，4：移出白名单
     */
    @InList(value = {0, 1, 2, 3, 4})
    @ApiModelProperty(value = "操作类型，0：无操作，1：移入黑名单，2：移入白名单，3：移出黑名单，4：移出白名单", required = true)
    private int operateType;
    /**
     * 操作备注
     */
    @Length(max = 150)
    @ApiModelProperty(value = "操作备注", required = true)
    private String remark;
    /**
     * 开始时间
     */

    @ApiModelProperty(value = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    private LocalDateTime endTime;

    /**
     * 黑名单规则Id集合
     */
    @ApiModelProperty(value = "黑名单规则Id集合")
    private List<Long> ruleIds;

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public List<Long> getRuleIds() {
        return ruleIds;
    }

    public void setRuleIds(List<Long> ruleIds) {
        this.ruleIds = ruleIds;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getOperateType() {
        return operateType;
    }

    public void setOperateType(int operateType) {
        this.operateType = operateType;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}

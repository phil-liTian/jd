package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车申请单列表分页查询
 */
public class QryWYApplicationFormInfoPageReq extends BasePageRequest implements Serializable {

    @ApiModelProperty("ID")
    private Long id;

    @ApiModelProperty("申请单编号")
    private String formId;

    @ApiModelProperty("申请单下单开始时间")
    private String formOrderTimeStart;

    @ApiModelProperty("申请单下单结束时间")
    private String formOrderTimeEnd;

    @ApiModelProperty(value = "申请单类型")
    private Integer formType;

    @ApiModelProperty(value = "用户id")
    private Long userId;

    @ApiModelProperty("审核状态")
    private Integer examineStatus;

    @ApiModelProperty(value = "审核开始时间")
    private String examineTimeStart;

    @ApiModelProperty(value = "审核结束时间")
    private String examineTimeEnd;

    @ApiModelProperty(value = "审核人员")
    private String examinePerson;

    @ApiModelProperty(value = "用户组")
    private String userGroup;

    @ApiModelProperty(value = "包月规则")
    private String monthlyRule;

    @ApiModelProperty(value = "申请单状态")
    private Integer formStatus;

    @ApiModelProperty("推送状态")
    private Integer pushStatus;

    @ApiModelProperty("mallIds")
    private List<Long> mallIds;

    @ApiModelProperty("车牌号")
    private String carNum;

    @Override
    public String validate() {
        if (StringUtils.isNotBlank(this.formOrderTimeStart) && StringUtils.isBlank(this.formOrderTimeEnd)) {
            throw new BizException(-1, "申请单下单结束时间不能为空");
        }
        if (StringUtils.isBlank(this.formOrderTimeStart) && StringUtils.isNotBlank(this.formOrderTimeEnd)) {
            throw new BizException(-1, "申请单下单开始时间不能为空");
        }
        if (StringUtils.isNotBlank(this.examineTimeStart) && StringUtils.isBlank(this.examineTimeEnd)) {
            throw new BizException(-1, "审核结束时间不能为空");
        }
        if (StringUtils.isBlank(this.examineTimeStart) && StringUtils.isNotBlank(this.examineTimeEnd)) {
            throw new BizException(-1, "审核开始时间不能为空");
        }
        return null;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    public Integer getFormType() {
        return formType;
    }

    public void setFormType(Integer formType) {
        this.formType = formType;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getExamineTimeStart() {
        return examineTimeStart;
    }

    public void setExamineTimeStart(String examineTimeStart) {
        this.examineTimeStart = examineTimeStart;
    }

    public String getExamineTimeEnd() {
        return examineTimeEnd;
    }

    public void setExamineTimeEnd(String examineTimeEnd) {
        this.examineTimeEnd = examineTimeEnd;
    }

    public String getExaminePerson() {
        return examinePerson;
    }

    public void setExaminePerson(String examinePerson) {
        this.examinePerson = examinePerson;
    }

    public String getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(String userGroup) {
        this.userGroup = userGroup;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public Integer getFormStatus() {
        return formStatus;
    }

    public void setFormStatus(Integer formStatus) {
        this.formStatus = formStatus;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public String getFormOrderTimeStart() {
        return formOrderTimeStart;
    }

    public void setFormOrderTimeStart(String formOrderTimeStart) {
        this.formOrderTimeStart = formOrderTimeStart;
    }

    public String getFormOrderTimeEnd() {
        return formOrderTimeEnd;
    }

    public void setFormOrderTimeEnd(String formOrderTimeEnd) {
        this.formOrderTimeEnd = formOrderTimeEnd;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

    public Integer getPushStatus() {
        return pushStatus;
    }

    public void setPushStatus(Integer pushStatus) {
        this.pushStatus = pushStatus;
    }
}

package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车支付订单列表分页查询
 */
public class QryWYPayOrderInfoPageReq extends BasePageRequest implements Serializable {

    /**
     * 支付订单下单开始时间
     */
    @ApiModelProperty(value = "支付订单下单开始时间")
    private String payOrderTimeStart;

    /**
     * 支付订单下单结束时间
     */
    @ApiModelProperty(value = "支付订单下单结束时间")
    private String payOrderTimeEnd;

    /**
     * 缴费单号
     */
    @ApiModelProperty(value = "缴费单号")
    private String payOrderNum;

    /**
     * 支付状态
     */
    @ApiModelProperty(value = "支付状态")
    private Integer payStatus;

    /**
     * 支付开始时间
     */
    @ApiModelProperty(value = "支付开始时间")
    private String payTimeStart;

    /**
     * 支付结束时间
     */
    @ApiModelProperty(value = "支付结束时间")
    private String payTimeEnd;

    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    private String formId;

    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    private String carNum;

    /**
     * 推送状态
     */
    @ApiModelProperty(value = "推送状态")
    private Integer pushStatus;

    private List<Long> mallIds;

    @Override
    public String validate() {
        if (StringUtils.isNotBlank(this.payOrderTimeStart) && StringUtils.isBlank(this.payOrderTimeEnd)) {
            throw new BizException(-1, "支付订单下单结束时间不能为空");
        }
        if (StringUtils.isBlank(this.payOrderTimeStart) && StringUtils.isNotBlank(this.payOrderTimeEnd)) {
            throw new BizException(-1, "支付订单下单开始时间不能为空");
        }
        if (StringUtils.isNotBlank(this.payTimeStart) && StringUtils.isBlank(this.payTimeEnd)) {
            throw new BizException(-1, "支付结束时间不能为空");
        }
        if (StringUtils.isBlank(this.payTimeStart) && StringUtils.isNotBlank(this.payTimeEnd)) {
            throw new BizException(-1, "支付开始时间不能为空");
        }
        return null;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    public String getPayOrderTimeStart() {
        return payOrderTimeStart;
    }

    public void setPayOrderTimeStart(String payOrderTimeStart) {
        this.payOrderTimeStart = payOrderTimeStart;
    }

    public String getPayOrderTimeEnd() {
        return payOrderTimeEnd;
    }

    public void setPayOrderTimeEnd(String payOrderTimeEnd) {
        this.payOrderTimeEnd = payOrderTimeEnd;
    }

    public String getPayOrderNum() {
        return payOrderNum;
    }

    public void setPayOrderNum(String payOrderNum) {
        this.payOrderNum = payOrderNum;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public String getPayTimeStart() {
        return payTimeStart;
    }

    public void setPayTimeStart(String payTimeStart) {
        this.payTimeStart = payTimeStart;
    }

    public String getPayTimeEnd() {
        return payTimeEnd;
    }

    public void setPayTimeEnd(String payTimeEnd) {
        this.payTimeEnd = payTimeEnd;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public Integer getPushStatus() {
        return pushStatus;
    }

    public void setPushStatus(Integer pushStatus) {
        this.pushStatus = pushStatus;
    }
}

package com.jd.mallcoo.custom.contract.response.hjLease;

import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.ServiceChargeConfig;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

public class GetLeaseOrderDetailResponse extends GetLeaseOrderListResponse{
    /**
     * 订单 使用费总金额
     */
    @ApiModelProperty(value = "使用费订单金额")
    private BigDecimal ufOrderAmount;

    public BigDecimal getUfOrderAmount() {
        return ufOrderAmount;
    }

    public void setUfOrderAmount(BigDecimal ufOrderAmount) {
        this.ufOrderAmount = ufOrderAmount;
    }

    /**
     * 支付使用费金额
     */
    @ApiModelProperty(value = "支付使用费金额")
    private BigDecimal ufPayAmount;

    public BigDecimal getUfPayAmount() {
        return ufPayAmount;
    }

    public void setUfPayAmount(BigDecimal ufPayAmount) {
        this.ufPayAmount = ufPayAmount;
    }

    /**
     * 当前卡级可 优惠时长/抵扣时长 （按时收费）
     */
    @ApiModelProperty(value = "当前卡级抵扣时长")
    private Integer discountDuration;


    /**
     * 当前卡级可 抵扣金额 （按次收费）
     */
    @ApiModelProperty(value = "当前卡级抵扣金额")
    private BigDecimal discountAmount;

    /**
     * 当前订单是否使用会员抵扣
     */
    @ApiModelProperty(value = "当前订单是否使用会员抵扣")
    private boolean hasMemberDiscount;


    /**
     * 抵扣 使用积分值
     */
    @ApiModelProperty(value = "使用积分值")
    private Double ufPayBonus;

    /**
     * 积分抵扣金额值
     */
    @ApiModelProperty(value = "积分抵扣金额值")
    private BigDecimal bonusDeductionAmount;

    /**
     * 记录状态
     * -2： 回退失败
     * -1： 失败
     *  1： 成功
     *  2： 回退成功
     */
    @ApiModelProperty(value = "积分抵扣状态  -2： 回退失败  -1： 失败  1： 成功  2： 回退成功")
    private int bonusStatus;

    //1: 大柜 2中柜 3小柜
    @ApiModelProperty(value = "储物柜类型")
    private Integer subDeviceType;

    /**
     * 设备子编号
     */
    @ApiModelProperty(value = "设备子编号")
    private String subDeviceNo;

    /**
     * 柜子编号
     */
    @ApiModelProperty(value = "柜子编号")
    private String cabinetNo;

    /**
     * 租借方式
     * 0: 无需归还
     * 1: 需要归还
     */
    @ApiModelProperty(value = "租借方式")
    private Integer returnType;

    /**
     * 服务费方式
     * 0: 按次收费
     * 1: 按时长收费
     * 2: 分柜按时计费
     */
    @ApiModelProperty(value = "服务费方式")
    private Integer serviceType;

    @ApiModelProperty(value = "服务费配置")
    private List<ServiceChargeConfig> serviceChargeList;

    @ApiModelProperty(value = "租借地址")
    private String leaseAddress;

    @ApiModelProperty(value = "归还地址")
    private String remandAddress;


    public String getLeaseAddress() {
        return leaseAddress;
    }

    public void setLeaseAddress(String leaseAddress) {
        this.leaseAddress = leaseAddress;
    }

    public String getRemandAddress() {
        return remandAddress;
    }

    public void setRemandAddress(String remandAddress) {
        this.remandAddress = remandAddress;
    }

    public String getCabinetNo() {
        return cabinetNo;
    }

    public void setCabinetNo(String cabinetNo) {
        this.cabinetNo = cabinetNo;
    }

    public Integer getReturnType() {
        return returnType;
    }

    public void setReturnType(Integer returnType) {
        this.returnType = returnType;
    }

    public Integer getSubDeviceType() {
        return subDeviceType;
    }

    public void setSubDeviceType(Integer subDeviceType) {
        this.subDeviceType = subDeviceType;
    }

    public String getSubDeviceNo() {
        return subDeviceNo;
    }

    public void setSubDeviceNo(String subDeviceNo) {
        this.subDeviceNo = subDeviceNo;
    }

    public Integer getDiscountDuration() {
        return discountDuration;
    }

    public void setDiscountDuration(Integer discountDuration) {
        this.discountDuration = discountDuration;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public boolean isHasMemberDiscount() {
        return hasMemberDiscount;
    }

    public void setHasMemberDiscount(boolean hasMemberDiscount) {
        this.hasMemberDiscount = hasMemberDiscount;
    }

    public Double getUfPayBonus() {
        return ufPayBonus;
    }

    public void setUfPayBonus(Double ufPayBonus) {
        this.ufPayBonus = ufPayBonus;
    }

    public BigDecimal getBonusDeductionAmount() {
        return bonusDeductionAmount;
    }

    public void setBonusDeductionAmount(BigDecimal bonusDeductionAmount) {
        this.bonusDeductionAmount = bonusDeductionAmount;
    }

    public int getBonusStatus() {
        return bonusStatus;
    }

    public void setBonusStatus(int bonusStatus) {
        this.bonusStatus = bonusStatus;
    }

    public Integer getServiceType() {
        return serviceType;
    }

    public void setServiceType(Integer serviceType) {
        this.serviceType = serviceType;
    }

    public List<ServiceChargeConfig> getServiceChargeList() {
        return serviceChargeList;
    }

    public void setServiceChargeList(List<ServiceChargeConfig> serviceChargeList) {
        this.serviceChargeList = serviceChargeList;
    }
}

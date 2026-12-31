package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-06-11
 */
public class MQUseCancelNotifyRequest implements ICustomValidate {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId ;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private long userId ;
    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    private long couponId ;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    private long cvrId ;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    private String vCode ;

    /**
     * 券投放渠道枚举
     */
    @JsonProperty("ChannelEnumValue")
    private Integer channelEnumValue ;
    
    /**
     * 撤销核销时间
     */
    @JsonProperty("UseCancelTime")
    private String useCancelTime ;

    /**
     * 撤销核销次数
     */
    @JsonProperty("CancelCount")
    private int cancelCount ;

    /**
     * 使用状态（单券状态）
     */
    @JsonProperty("UseState")
    private Integer useState ;

    /**
     * 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
     */
    @JsonProperty("CancelTypeList")
    private List<Integer> cancelTypeList ;

    /**
     * 撤销核销原因描述
     */
    @JsonProperty("CancelDesc")
    private String cancelDesc ;

    /**
     * 操作人名称
     */
    @JsonProperty("OperatorName")
    private String operatorName ;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getCouponId() {
        return couponId;
    }

    public void setCouponId(long couponId) {
        this.couponId = couponId;
    }

    public long getCvrId() {
        return cvrId;
    }

    public void setCvrId(long cvrId) {
        this.cvrId = cvrId;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getChannelEnumValue() {
        return channelEnumValue;
    }

    public void setChannelEnumValue(Integer channelEnumValue) {
        this.channelEnumValue = channelEnumValue;
    }

    public String getUseCancelTime() {
        return useCancelTime;
    }

    public void setUseCancelTime(String useCancelTime) {
        this.useCancelTime = useCancelTime;
    }

    public int getCancelCount() {
        return cancelCount;
    }

    public void setCancelCount(int cancelCount) {
        this.cancelCount = cancelCount;
    }

    public Integer getUseState() {
        return useState;
    }

    public void setUseState(Integer useState) {
        this.useState = useState;
    }

    public List<Integer> getCancelTypeList() {
        return cancelTypeList;
    }

    public void setCancelTypeList(List<Integer> cancelTypeList) {
        this.cancelTypeList = cancelTypeList;
    }

    public String getCancelDesc() {
        return cancelDesc;
    }

    public void setCancelDesc(String cancelDesc) {
        this.cancelDesc = cancelDesc;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    @Override
    public  String validate() {
        return null;
    }
}

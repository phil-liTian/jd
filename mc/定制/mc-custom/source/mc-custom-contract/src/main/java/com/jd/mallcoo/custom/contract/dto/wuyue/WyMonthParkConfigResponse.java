package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseDto;
import com.jd.mallcoo.custom.contract.base.Position;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class WyMonthParkConfigResponse extends BaseDto {
    /**
     * 数据id
     */
    @ApiModelProperty(value = "数据id")
    private Long id;
    /**
     * 商场id
     */
    @ApiModelProperty(value = "商场id")
    private Long mallid;
    /**
     * 商场名称
     */
    @ApiModelProperty(value = "商场名称")
    private String mallName;

    /**
     * 车场名称
     */
    @ApiModelProperty(value = "车场名称")
    private String parkName;

    /**
     * 商场拼音
     */
    @ApiModelProperty(value = "商场拼音")
    private String mallPinyin;

    /**
     * 车场编号
     */
    @ApiModelProperty(value = "车场编号")
    private Long parkNum;

    /**
     * 车场中心坐标
     */
    @ApiModelProperty(value = "车场中心坐标")
    private Position position;

    /**
     * 车场供应商
     */
    @ApiModelProperty(value = "车场供应商")
    private String parkSupplier;
    /**
     * 每笔订单最少包月
     */
    @ApiModelProperty(value = "每笔订单最少包月")
    private Integer minMonthly;

    /**
     * 每笔订单最多包月
     */
    @ApiModelProperty(value = "每笔订单最多包月")
    private Integer maxMonthly;

    /**
     * 到期前多少天可续费
     */
    @ApiModelProperty(value = "到期前多少天可续费")
    private Integer beforeRenewalDay;

    /**
     * 一个用户最多允许绑定多少个车主车辆组合
     */
    @ApiModelProperty(value = "一个用户最多允许绑定多少个车主车辆组合")
    private Integer maxBindCarOwner;

    /**
     * 车主类型
     */
    @ApiModelProperty(value = "车主类型")
    private List<Integer> carOwnerTypes;

    /**
     * 客服电话
     */
    @ApiModelProperty(value = "客服电话")
    private String servicePhone;

    /**
     * 月租车包月规则说明
     */
    @ApiModelProperty(value = "月租车包月规则说明")
    private String monthlyExplain;
    /**
     * 车场信息
     */

    @ApiModelProperty(value = "车场信息")
    private List<WYParkInfo> parkInfos;

    /**
     * 协议名称
     */
    @ApiModelProperty(value = "协议名称")
    private String agreementName;

    /**
     * 协议内容
     */
    @ApiModelProperty(value = "协议内容")
    private String agreementContent;


    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public List<WYParkInfo> getParkInfos() {
        return parkInfos;
    }

    public void setParkInfos(List<WYParkInfo> parkInfos) {
        this.parkInfos = parkInfos;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public String getMallPinyin() {
        return mallPinyin;
    }

    public void setMallPinyin(String mallPinyin) {
        this.mallPinyin = mallPinyin;
    }

    public Long getParkNum() {
        return parkNum;
    }

    public void setParkNum(Long parkNum) {
        this.parkNum = parkNum;
    }

    public Position getPosition() {
        return position;
    }

    public void setPosition(Position position) {
        this.position = position;
    }

    public String getParkSupplier() {
        return parkSupplier;
    }

    public void setParkSupplier(String parkSupplier) {
        this.parkSupplier = parkSupplier;
    }

    public Integer getMinMonthly() {
        return minMonthly;
    }

    public void setMinMonthly(Integer minMonthly) {
        this.minMonthly = minMonthly;
    }

    public Integer getMaxMonthly() {
        return maxMonthly;
    }

    public void setMaxMonthly(Integer maxMonthly) {
        this.maxMonthly = maxMonthly;
    }

    public Integer getBeforeRenewalDay() {
        return beforeRenewalDay;
    }

    public void setBeforeRenewalDay(Integer beforeRenewalDay) {
        this.beforeRenewalDay = beforeRenewalDay;
    }

    public Integer getMaxBindCarOwner() {
        return maxBindCarOwner;
    }

    public void setMaxBindCarOwner(Integer maxBindCarOwner) {
        this.maxBindCarOwner = maxBindCarOwner;
    }

    public List<Integer> getCarOwnerTypes() {
        return carOwnerTypes;
    }

    public void setCarOwnerTypes(List<Integer> carOwnerTypes) {
        this.carOwnerTypes = carOwnerTypes;
    }

    public String getServicePhone() {
        return servicePhone;
    }

    public void setServicePhone(String servicePhone) {
        this.servicePhone = servicePhone;
    }

    public String getMonthlyExplain() {
        return monthlyExplain;
    }

    public void setMonthlyExplain(String monthlyExplain) {
        this.monthlyExplain = monthlyExplain;
    }

    public String getAgreementName() {
        return agreementName;
    }

    public void setAgreementName(String agreementName) {
        this.agreementName = agreementName;
    }

    public String getAgreementContent() {
        return agreementContent;
    }

    public void setAgreementContent(String agreementContent) {
        this.agreementContent = agreementContent;
    }
}

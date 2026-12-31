package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.PositionInfo;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.UpdateWYMallManagerInfoReq;
import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;
import java.util.List;


/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：
 */
public class QryWYMallManagerInfoRes extends BaseDto {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID")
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
     * 商场车场列表
     */
    @ApiModelProperty(value = "商场车场列表")
    private List<WYParkInfoRes> parkInfos;

    /**
     * 车场编号
     */
    @ApiModelProperty(value = "车场编号")
    private String parkNum;

    /**
     * 车场中心坐标
     */
    @ApiModelProperty(value = "车场中心坐标字符串")
    private String positionStr;

    /**
     * 车场供应商
     */
    @ApiModelProperty(value = "车场供应商")
    private String parkSupplier;

    /**
     * 是否启用月租车功能
     */
    @ApiModelProperty(value = "是否启用月租车功能")
    private Boolean enableMonthCar;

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
     * 是否开启消息通知
     */
    @ApiModelProperty(value = "是否开启消息通知")
    private Boolean enableMessageNotify;

    /**
     * 通知对象
     */
    @ApiModelProperty(value = "通知对象")
    private List<String> notifyPhones;

    /**
     * 通知内容模板
     */
    @ApiModelProperty(value = "通知内容模板")
    private String notifyContent;

    /**
     * 是否支持开票
     */
    @ApiModelProperty(value = "是否支持开票")
    private Boolean supportInvoicing;

    /**
     * 商品分类编码
     */
    @ApiModelProperty(value = "商品分类编码")
    private String goodsClassCode;

    /**
     * 商品编码
     */
    @ApiModelProperty(value = "商品编码")
    private String goodsCode;

    /**
     * 商品名称
     */
    @ApiModelProperty(value = "商品名称")
    private String goodsName;

    /**
     * 税率
     */
    @ApiModelProperty(value = "税率")
    private String rate;

    @ApiModelProperty(value = "通知对象")
    private List<Phones> notifyPhonesEntity;

    @ApiModelProperty(value = "协议名称")
    private String agreementName;

    @ApiModelProperty(value = "协议内容")
    private String agreementContent;

    @ApiModelProperty(value = "已勾选商场信息")
    private List<SelectedMallInfoRes> selectedMallInfoResList;

    public List<SelectedMallInfoRes> getSelectedMallInfoResList() {
        return selectedMallInfoResList;
    }

    public void setSelectedMallInfoResList(List<SelectedMallInfoRes> selectedMallInfoResList) {
        this.selectedMallInfoResList = selectedMallInfoResList;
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

    public List<Phones> getNotifyPhonesEntity() {
        return notifyPhonesEntity;
    }

    public void setNotifyPhonesEntity(List<Phones> notifyPhonesEntity) {
        this.notifyPhonesEntity = notifyPhonesEntity;
    }

    public static class Phones implements Serializable {

        private String value;

        public String getValue() {
            return value;
        }

        public void setValue(String value) {
            this.value = value;
        }
    }

    public String getPositionStr() {
        return positionStr;
    }

    public void setPositionStr(String positionStr) {
        this.positionStr = positionStr;
    }

    public List<WYParkInfoRes> getParkInfos() {
        return parkInfos;
    }

    public void setParkInfos(List<WYParkInfoRes> parkInfos) {
        this.parkInfos = parkInfos;
    }

    public String getParkNum() {
        return parkNum;
    }

    public void setParkNum(String parkNum) {
        this.parkNum = parkNum;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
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

    public String getParkSupplier() {
        return parkSupplier;
    }

    public void setParkSupplier(String parkSupplier) {
        this.parkSupplier = parkSupplier;
    }

    public Boolean getEnableMonthCar() {
        return enableMonthCar;
    }

    public void setEnableMonthCar(Boolean enableMonthCar) {
        this.enableMonthCar = enableMonthCar;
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

    public Boolean getEnableMessageNotify() {
        return enableMessageNotify;
    }

    public void setEnableMessageNotify(Boolean enableMessageNotify) {
        this.enableMessageNotify = enableMessageNotify;
    }

    public List<String> getNotifyPhones() {
        return notifyPhones;
    }

    public void setNotifyPhones(List<String> notifyPhones) {
        this.notifyPhones = notifyPhones;
    }

    public String getNotifyContent() {
        return notifyContent;
    }

    public void setNotifyContent(String notifyContent) {
        this.notifyContent = notifyContent;
    }

    public Boolean getSupportInvoicing() {
        return supportInvoicing;
    }

    public void setSupportInvoicing(Boolean supportInvoicing) {
        this.supportInvoicing = supportInvoicing;
    }

    public String getGoodsClassCode() {
        return goodsClassCode;
    }

    public void setGoodsClassCode(String goodsClassCode) {
        this.goodsClassCode = goodsClassCode;
    }

    public String getGoodsName() {
        return goodsName;
    }

    public void setGoodsName(String goodsName) {
        this.goodsName = goodsName;
    }

    public String getGoodsCode() {
        return goodsCode;
    }

    public void setGoodsCode(String goodsCode) {
        this.goodsCode = goodsCode;
    }

    public String getRate() {
        return rate;
    }

    public void setRate(String rate) {
        this.rate = rate;
    }
}

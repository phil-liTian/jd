package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.Position;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 吾悦月租车商场管理
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车商场管理
 */
@Document(collection = "WYMallManage")
public class WYMallManageInfo extends BaseMallIdEntity {

    /**
     * 商场名称
     */
    @Field(value = "MallName")
    private String mallName;



    /**
     * 商场拼音
     */
    @Field(value = "MallPinyin")
    private String mallPinyin;

    /**
     * 商场车场列表
     */
    @Field(value = "ParkInfos")
    private List<WYParkInfo> parkInfos;

    /**
     * 是否启用月租车功能
     */
    @Field(value = "EnableMonthCar")
    private Boolean enableMonthCar;

    /**
     * 每笔订单最少包月
     */
    @Field(value = "MinMonthly")
    private Integer minMonthly;

    /**
     * 每笔订单最多包月
     */
    @Field(value = "MaxMonthly")
    private Integer maxMonthly;

    /**
     * 到期前多少天可续费
     */
    @Field(value = "BeforeRenewalDay")
    private Integer beforeRenewalDay;

    /**
     * 一个用户最多允许绑定多少个车主车辆组合
     */
    @Field(value = "MaxBindCarOwner")
    private Integer maxBindCarOwner;

    /**
     * 车主类型
     */
    @Field(value = "CarOwnerTypes")
    private List<Integer> carOwnerTypes;

    /**
     * 客服电话
     */
    @Field(value = "ServicePhone")
    private String servicePhone;

    /**
     * 月租车包月规则说明
     */
    @Field(value = "MonthlyExplain")
    private String monthlyExplain;

    /**
     * 是否开启消息通知
     */
    @Field(value = "EnableMessageNotify")
    private Boolean enableMessageNotify;

    /**
     * 通知对象
     */
    @Field(value = "NotifyPhones")
    private List<String> notifyPhones;

    /**
     * 通知内容模板
     */
    @Field(value = "NotifyContent")
    private String notifyContent;

    /**
     * 是否支持开票
     */
    @Field(value = "SupportInvoicing")
    private Boolean supportInvoicing;

    /**
     * 商品分类编码
     */
    @Field(value = "GoodsClassCode")
    private String goodsClassCode;

    /**
     * 商品编码
     */
    @Field(value = "GoodsCode")
    private String goodsCode;

    /**
     * 商品名称
     */
    @Field(value = "GoodsName")
    private String goodsName;

    /**
     * 税率
     */
    @Field(value = "Rate")
    private String rate;

    /**
     * 协议名称
     */
    @Field(value = "AgreementName")
    private String agreementName;

    /**
     * 协议内容
     */
    @Field(value = "AgreementContent")
    private String agreementContent;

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

    public List<WYParkInfo> getParkInfos() {
        return parkInfos;
    }

    public void setParkInfos(List<WYParkInfo> parkInfos) {
        this.parkInfos = parkInfos;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }



    public String getMallPinyin() {
        return mallPinyin;
    }

    public void setMallPinyin(String mallPinyin) {
        this.mallPinyin = mallPinyin;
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

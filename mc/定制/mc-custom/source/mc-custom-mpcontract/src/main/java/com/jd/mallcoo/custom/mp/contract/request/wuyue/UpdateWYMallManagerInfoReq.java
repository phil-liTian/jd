package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;
import org.springframework.util.CollectionUtils;

import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/14
 * @description：
 */
public class UpdateWYMallManagerInfoReq implements ICustomValidate {

    @ApiModelProperty("更新类型： 1：删除 2：编辑")
    private Integer updateType;

    @ApiModelProperty("ID")
    private Long id;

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
    private List<Phones> notifyPhonesEntity;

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

    @ApiModelProperty(value = "协议名称")
    private String agreementName;

    @ApiModelProperty(value = "协议内容")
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

    @Override
    public String validate() {
        if (this.updateType == null) {
            throw new BizException(-1, "更新类型不能为空");
        }
        if (this.id == null) {
            throw new BizException(-1, "ID不能为空");
        }
        if (this.updateType == 2) {
            if (this.enableMonthCar == null) {
                throw new BizException(-1, "是否启用月租车功能不能为空");
            }
            if (Boolean.TRUE.equals(this.enableMonthCar)) {
                if (this.minMonthly == null) {
                    throw new BizException(-1, "每笔订单最少包月不能为空");
                }
                if (this.maxMonthly == null) {
                    throw new BizException(-1, "每笔订单最多包月不能为空");
                }
                if (this.beforeRenewalDay == null) {
                    throw new BizException(-1, "到期前多少天可续约不能为空");
                }
                if (this.maxBindCarOwner == null) {
                    throw new BizException(-1, "用户最多绑定车主不能为空");
                }
                if (StringUtils.isBlank(this.servicePhone)) {
                    throw new BizException(-1, "客服电话不能为空");
                }
                if (StringUtils.isBlank(this.monthlyExplain)) {
                    throw new BizException(-1, "包月规则不能为空");
                }
                if (this.enableMessageNotify == null) {
                    throw new BizException(-1, "是否开启消息通知不能为空");
                }
                if (Boolean.TRUE.equals(this.enableMessageNotify)) {
                    if (CollectionUtils.isEmpty(this.notifyPhonesEntity)) {
                        throw new BizException(-1, "通知对象不能为空");
                    }
                    if (StringUtils.isBlank(this.notifyContent)) {
                        throw new BizException(-1, "内容模板不能为空");
                    }
                }
                if (this.supportInvoicing == null) {
                    throw new BizException(-1, "是否支持开票不能为空");
                }
                if (Boolean.TRUE.equals(this.supportInvoicing)) {
                    if (StringUtils.isBlank(this.goodsClassCode)) {
                        throw new BizException(-1, "商品分类编码不能为空");
                    }
                    if (StringUtils.isBlank(this.goodsCode)) {
                        throw new BizException(-1, "商品编码不能为空");
                    }
                    if (StringUtils.isBlank(this.goodsName)) {
                        throw new BizException(-1, "商品名称不能为空");
                    }
                    if (StringUtils.isBlank(this.rate)) {
                        throw new BizException(-1, "税率不能为空");
                    }
                }
                if (StringUtils.isBlank(this.agreementName)) {
                    throw new BizException(-1, "协议名称不能为空");
                }
                if (StringUtils.isBlank(this.agreementContent)) {
                    throw new BizException(-1, "协议内容不能为空");
                }
            }
        }
        return null;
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

    public List<Phones> getNotifyPhonesEntity() {
        return notifyPhonesEntity;
    }

    public void setNotifyPhonesEntity(List<Phones> notifyPhonesEntity) {
        this.notifyPhonesEntity = notifyPhonesEntity;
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

    public Integer getUpdateType() {
        return updateType;
    }

    public void setUpdateType(Integer updateType) {
        this.updateType = updateType;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

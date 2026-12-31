package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 消费积分记录详情
 *
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
@ApiModel("消费积分记录详情")
public class ConsBonusHistoryDetailDTO extends ConsBonusHistoryDTO {
    /**
     * 昵称
     */
    @ApiModelProperty("昵称")
    private String nickName;
    /**
     * 姓名
     */
    @ApiModelProperty("姓名")
    @Desensitized(SensitiveTypeEnum.CHINESE_NAME)
    private String userName;
    /**
     * 消费时卡等级名称
     */
    @ApiModelProperty("消费时卡等级名称")
    private String cardTitle;
    /**
     * 当前卡等级id
     */
    @ApiModelProperty("当前卡等级id")
    private Long currentCardTypeId;
    /**
     * 当前卡等级名称
     */
    @ApiModelProperty("当前卡等级名称")
    private String currentCardTitle;
    /**
     * 商品列表
     */
    @ApiModelProperty("商品列表")
    private List<ConsumeSkuDTO> consumeSkus;
    /**
     * 消费支付信息列表
     */
    @ApiModelProperty("消费支付信息列表")
    private List<ConsumePayDTO> consumePays;
    /**
     * 消费优惠列表
     */
    @ApiModelProperty("消费优惠列表")
    private List<ConsumePromotionDTO> consumePromotions;
    /**
     * 退货退积分列表
     */
    @ApiModelProperty("退货退积分列表")
    private List<ReturnBonusHistoryDTO> returnBonusHistories;

    /**
     * 购物小票列表
     */
    @ApiModelProperty("购物小票列表")
    private List<String> consumePhotoList;

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Long getCurrentCardTypeId() {
        return currentCardTypeId;
    }

    public void setCurrentCardTypeId(Long currentCardTypeId) {
        this.currentCardTypeId = currentCardTypeId;
    }

    public String getCurrentCardTitle() {
        return currentCardTitle;
    }

    public void setCurrentCardTitle(String currentCardTitle) {
        this.currentCardTitle = currentCardTitle;
    }

    public List<ConsumeSkuDTO> getConsumeSkus() {
        return consumeSkus;
    }

    public void setConsumeSkus(List<ConsumeSkuDTO> consumeSkus) {
        this.consumeSkus = consumeSkus;
    }

    public List<ConsumePayDTO> getConsumePays() {
        return consumePays;
    }

    public void setConsumePays(List<ConsumePayDTO> consumePays) {
        this.consumePays = consumePays;
    }

    public List<ConsumePromotionDTO> getConsumePromotions() {
        return consumePromotions;
    }

    public void setConsumePromotions(List<ConsumePromotionDTO> consumePromotions) {
        this.consumePromotions = consumePromotions;
    }

    public List<ReturnBonusHistoryDTO> getReturnBonusHistories() {
        return returnBonusHistories;
    }

    public void setReturnBonusHistories(List<ReturnBonusHistoryDTO> returnBonusHistories) {
        this.returnBonusHistories = returnBonusHistories;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }
}

package com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-08-19
 */
public class BaseNationalActivityDto {

    /**
     * id
     */
    @JsonProperty("Id")
    @ApiModelProperty(value = "id",name = "Id")
    private long id;
    /**
     * 券名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(value = "券名称",name = "Name")
    private  String name;

    /**
     * 可用库存
     */
    @JsonProperty("UsableCount")
    @ApiModelProperty(value = "可用库存",name = "UsableCount")
    private  long  usableCount;

    /**
     * 缩略图
     */
    @JsonProperty("Thumbnail")
    @ApiModelProperty(value = "缩略图",name = "Thumbnail")
    private String thumbnail;

    /**
     * 卡等级ID集合
     */
    @JsonProperty("CardTypeIds")
    @ApiModelProperty(value = "卡等级ID集合",name = "CardTypeIds")
    private List<Long> cardTypeIds;

    /**
     * 卡等级名称（以,隔开）
     */
    @JsonProperty("CardTypeNames")
    @ApiModelProperty(value = "卡等级名称（以,隔开）",name = "CardTypeNames")
    private String cardTypeNames;
    /**
     * 会员专享
     */
    @JsonProperty("IsMembersExclusive")
    @ApiModelProperty(value = "会员专享",name = "IsMembersExclusive")
    private  boolean hasMembersExclusive;

    /**
     * 限定卡级
     */
    @JsonProperty("IsCardLevelLimited")
    @ApiModelProperty(value = "限定卡级",name = "IsCardLevelLimited")
    private  boolean hasCardLevelLimited;
    /**
     * 积分
     */
    @JsonProperty("Bonus")
    @ApiModelProperty(value = "积分",name = "Bonus")
    private long bonus;

    /**
     * 简介
     */
    @JsonProperty("Blurb")
    @ApiModelProperty(value = "简介",name = "Blurb")
    private String blurb;

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public String getBlurb() {
        return blurb;
    }

    public void setBlurb(String blurb) {
        this.blurb = blurb;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getCardTypeNames() {
        return cardTypeNames;
    }

    public void setCardTypeNames(String cardTypeNames) {
        this.cardTypeNames = cardTypeNames;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getUsableCount() {
        return usableCount;
    }

    public void setUsableCount(long usableCount) {
        this.usableCount = usableCount;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public List<Long> getCardTypeIds() {
        return cardTypeIds;
    }

    public void setCardTypeIds(List<Long> cardTypeIds) {
        this.cardTypeIds = cardTypeIds;
    }

    public boolean isHasMembersExclusive() {
        return CollectionUtils.isEmpty(this.cardTypeIds);
    }

    public void setHasMembersExclusive(boolean hasMembersExclusive) {
        this.hasMembersExclusive = hasMembersExclusive;
    }

    public boolean isHasCardLevelLimited() {
        return !CollectionUtils.isEmpty(this.cardTypeIds);
    }

    public void setHasCardLevelLimited(boolean hasCardLevelLimited) {
        this.hasCardLevelLimited = hasCardLevelLimited;
    }
}

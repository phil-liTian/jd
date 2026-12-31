package com.jd.mallcoo.custom.mp.contract.dto.sanlitun;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

public class SavemedalConfigRequest extends BaseMallIDRequest {
    private  Long id;
    private Long medalId;
    private String icon;
    private String color;
    private String name_en;
    private String gifUrl;
    private String dynamicBadge;
    private Long imsPlanId;
    private List<MedalConfigListResponse.Reward> rewardList;

    private String greyMedalImg;

    public String getGreyMedalImg() {
        return greyMedalImg;
    }

    public void setGreyMedalImg(String greyMedalImg) {
        this.greyMedalImg = greyMedalImg;
    }

    public List<MedalConfigListResponse.Reward> getRewardList() {
        return rewardList;
    }

    public void setRewardList(List<MedalConfigListResponse.Reward> rewardList) {
        this.rewardList = rewardList;
    }

    public Long getImsPlanId() {
        return imsPlanId;
    }

    public void setImsPlanId(Long imsPlanId) {
        this.imsPlanId = imsPlanId;
    }

    public Long getId() {
        if(id==null){
            return 0L;
        }
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMedalId() {
        return medalId;
    }

    public void setMedalId(Long medalId) {
        this.medalId = medalId;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }

    public String getName_en() {
        return name_en;
    }

    public void setName_en(String name_en) {
        this.name_en = name_en;
    }

    public String getGifUrl() {
        return gifUrl;
    }

    public void setGifUrl(String gifUrl) {
        this.gifUrl = gifUrl;
    }

    public String getDynamicBadge() {
        return dynamicBadge;
    }

    public void setDynamicBadge(String dynamicBadge) {
        this.dynamicBadge = dynamicBadge;
    }

    @Override
    public String validate() {
        if(medalId==null||medalId<=0){
            return "未选择勋章";
        }
        if(StrUtil.isEmpty(icon)){
            return "跑马灯不能为空";
        }
        if(StrUtil.isEmpty(color)){
            return "颜色不能为空";
        }
        if(StrUtil.isEmpty(name_en)){
            return "英文名不能为空";
        }
        if(StrUtil.isEmpty(gifUrl)){
            return "动图效果不能为空";
        }
        if(StrUtil.isEmpty(dynamicBadge)){
            return "动态徽章不能为空";
        }
        return super.validate();
    }
}

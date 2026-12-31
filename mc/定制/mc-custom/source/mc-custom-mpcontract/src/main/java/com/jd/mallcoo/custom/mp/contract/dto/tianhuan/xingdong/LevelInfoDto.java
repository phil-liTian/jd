package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;

public class LevelInfoDto {
    /**
     * 等级名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 等级图标
     */
    @JsonProperty("Image")
    private  String image;

    /**
     * 勋章ID
     */
    @JsonProperty("MedalId")
    private  long medalId;
    /**
     * 皮肤编号
     */
    @JsonProperty("SkinIndex")
    private  int  skinIndex;

    /**
     * 背景图
     */
    @JsonProperty("BackgroundImage")
    private  String backgroundImage;
    /**
     * 是否是编辑
     */
    @JsonProperty("IsEdit")
    private  boolean hasEdit;

    public boolean isHasEdit() {
        return false;
    }

    public void setHasEdit(boolean hasEdit) {
        this.hasEdit = hasEdit;
    }

    public String getBackgroundImage() {
        return backgroundImage;
    }

    public void setBackgroundImage(String backgroundImage) {
        this.backgroundImage = backgroundImage;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public long getMedalId() {
        return medalId;
    }

    public void setMedalId(long medalId) {
        this.medalId = medalId;
    }

    public int getSkinIndex() {
        return skinIndex;
    }

    public void setSkinIndex(int skinIndex) {
        this.skinIndex = skinIndex;
    }
}

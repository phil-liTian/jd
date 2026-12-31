package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 * 等级信息
 */
public class LevelInfoDto {
    /**
     * 等级名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(value = "等级名称", name = "Name")
    private String name;

    /**
     * 等级图标
     */
    @JsonProperty("Image")
    @ApiModelProperty(value = "等级图标", name = "Image")
    private String image;

    /**
     * 勋章ID
     */
    @JsonProperty("MedalId")
    @ApiModelProperty(value = "勋章ID", name = "MedalId")
    private long medalId;


    @JsonProperty("NeedMedal")
    @ApiModelProperty(value = "是否有勋章", name = "needMedal")
    private  boolean needMedal;

    /**
     * 皮肤编号
     */
    @JsonProperty("SkinIndex")
    @ApiModelProperty(value = "皮肤编号", name = "SkinIndex")
    private int skinIndex;

    /**
     * 背景图
     */
    @JsonProperty("BackgroundImage")
    @ApiModelProperty(value = "背景图", name = "BackgroundImage")
    private  String backgroundImage;


    /**
     * 进度状态
     */
    @JsonProperty("ProgressStatus")
    @ApiModelProperty(value = "进度状态（0：未达标，1：已达标，2：等级不符合）", name = "ProgressStatus")
    private  int progressStatus;

    public int getProgressStatus() {
        return progressStatus;
    }

    public void setProgressStatus(int progressStatus) {
        this.progressStatus = progressStatus;
    }

    public boolean isNeedMedal() {
        return needMedal;
    }

    public void setNeedMedal(boolean needMedal) {
        this.needMedal = needMedal;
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
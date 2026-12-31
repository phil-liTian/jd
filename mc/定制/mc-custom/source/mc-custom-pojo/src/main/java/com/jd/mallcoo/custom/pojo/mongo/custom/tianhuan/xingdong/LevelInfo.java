package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong;

import org.springframework.data.mongodb.core.mapping.Field;

public class LevelInfo {

    /**
     * 等级名称
     */
    @Field("Name")
    private String name;
    /**
     * 等级图标
     */
    @Field("Image")
    private  String image;

    /**
     * 勋章ID
     */
    @Field("MedalId")
    private  long medalId;
    /**
     * 皮肤编号
     */
    @Field("SkinIndex")
    private  int  skinIndex;


    /**
     * 背景图
     */
    @Field("BackgroundImage")
    private  String backgroundImage;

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

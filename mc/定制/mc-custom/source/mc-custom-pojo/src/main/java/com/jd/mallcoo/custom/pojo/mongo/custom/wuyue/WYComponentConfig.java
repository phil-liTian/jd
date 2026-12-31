package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 吾悦小程序首页组件配置
 */
@Document(collection = "WYComponentConfig")
public class WYComponentConfig extends BaseMallIdEntity {

    /**
     * 组件类型
     */
    @Field(value = "ComponentType")
    private int componentType;

    /**
     * 标题
     */
    @Field(value = "Title")
    private String title ;

    /**
     * 副标题
     */
    @Field(value = "SubTitle")
    private String subTitle;

    /**
     * 标题图片
     */
    @Field(value = "TitleImg")
    private String titleImg;


    /**
     * 更多打开 链接
     */
    @Field(value = "Url")
    private String url;

    /**
     * 打开 链接
     */
    @Field(value = "SysID")
    private String sysID;

    public int getComponentType() {
        return componentType;
    }

    public void setComponentType(int componentType) {
        this.componentType = componentType;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public String getTitleImg() {
        return titleImg;
    }

    public void setTitleImg(String titleImg) {
        this.titleImg = titleImg;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }
}

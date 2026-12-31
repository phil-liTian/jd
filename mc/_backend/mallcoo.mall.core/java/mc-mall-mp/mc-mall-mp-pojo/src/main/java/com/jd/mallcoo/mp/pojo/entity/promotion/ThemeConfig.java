package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 主题色配置
 */
@Data
@Document(collection = "ThemeConfig")
public class ThemeConfig implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 所在商场ID
     */
    @Field("MallId")
    private Long mallId;

    /**
     * 主色
     */
    @Field("Theme")
    private String theme;

    /**
     * 主不透明色
     */
    @Field("ThemeOpacity")
    private String themeOpacity;

    /**
     * 主渐变色
     */
    @Field("ThemeGradient")
    private String themeGradient;

    /**
     * 主要文字
     */
    @Field("MainFont")
    private String mainFont;

    /**
     * 次要文字
     */
    @Field("LessFont")
    private String lessFont;

    /**
     * 辅助文字
     */
    @Field("SubFont")
    private String subFont;

    /**
     * 反白文字
     */
    @Field("SideFont")
    private String sideFont;

    /**
     * 等待提示色
     */
    @Field("WaitStatus")
    private String waitStatus;

    /**
     * 正确提示色
     */
    @Field("SuccessStatus")
    private String successStatus;

    /**
     * 错误提示色
     */
    @Field("DangerStatus")
    private String dangerStatus;

    /**
     * 警告提示色
     */
    @Field("WarningStatus")
    private String warningStatus;

    /**
     * 卡片背景
     */
    @Field("FrontBackground")
    private String frontBackground;

    /**
     * 卡片背景 - 背景图地址
     */
    @Field("FrontBackgroundImage")
    private String frontBackgroundImage;

    /**
     * 卡片背景 - 背景图重复方式
     */
    @Field("FrontBackgroundRepeat")
    private String frontBackgroundRepeat;

    /**
     * 卡片背景 - 背景图定位方式
     */
    @Field("FrontBackgroundPosition")
    private String frontBackgroundPosition;

    /**
     * 分割线
     */
    @Field("SplitLine")
    private String splitLine;

    /**
     * 页面背景
     */
    @Field("FloorBackground")
    private String floorBackground;

    /**
     * 页面背景 - 背景图地址
     */
    @Field("FloorBackgroundImage")
    private String floorBackgroundImage;

    /**
     * 页面背景 - 背景图重复方式
     */
    @Field("FloorBackgroundRepeat")
    private String floorBackgroundRepeat;

    /**
     * 页面背景 - 背景图定位方式
     */
    @Field("FloorBackgroundPosition")
    private String floorBackgroundPosition;

    /**
     * 页面标题背景
     */
    @Field("HeadBackground")
    private String headBackground;

    /**
     * 页面标题背景 - 背景图地址
     */
    @Field("HeadBackgroundImage")
    private String headBackgroundImage;

    /**
     * 页面标题背景 - 背景图重复方式
     */
    @Field("HeadBackgroundRepeat")
    private String headBackgroundRepeat;

    /**
     * 页面标题背景 - 背景图定位方式
     */
    @Field("HeadBackgroundPosition")
    private String headBackgroundPosition;
}
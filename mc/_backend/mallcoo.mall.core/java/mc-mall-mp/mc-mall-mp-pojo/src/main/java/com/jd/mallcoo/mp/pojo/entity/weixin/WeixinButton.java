package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

/**
 * 微信3x5菜单按钮
 */
@Data
public class WeixinButton {

    /**
     * 按钮类型：url:跳转URL|text：返回文本|article：返回图文列表|custom：自定义 |sysfunc：系统功能（发布时以url发布）
     */
    @Field("CmsType")
    private String cmsType;

    /**
     * 关联内容的ID
     */
    @Field("RefID")
    private Long refID;

    /**
     * 状态，（1：上线(显示)，0：下线(不显示)）
     */
    @Field("MenuStatus")
    private Integer menuStatus;

    /**
     * 按钮返回文本消息
     */
    @Field("Text")
    private String text;

    /**
     * 菜单名称
     */
    @Field("Name")
    private String name;

    /**
     * 菜单类型：click：点击推事件|view：跳转URL|scancode_push：扫码推事件|scancode_waitmsg：扫码推事件且弹出"消息接收中"提示框
     * |pic_sysphoto：弹出系统拍照发图|pic_photo_or_album：弹出拍照或者相册发图|pic_weixin：弹出微信相册发图器|location_select：弹出地理位置选择器
     */
    @Field("Type")
    private String type;

    /**
     * 菜单事件按钮返回值
     */
    @Field("Key")
    private String key;

    /**
     * 按钮跳转的url地址
     */
    @Field("Url")
    private String url;

    /**
     * 小程序路径appid
     */
    @Field("appid")
    private String appid;

    /**
     * 小程序路径
     */
    @Field("pagepath")
    private String pagepath;

    /**
     * 子菜单按钮集合
     */
    @Field("sub_button")
    private List<WeixinButton> subButton;

    /**
     * 系统功能资源ID
     */
    @Field("SysResID")
    private Long sysResID;

    /**
     * 具体系统功能，null表示非系统功能
     * <p>枚举类型: ActivityType</p>
     */
    @Field("ActivityType")
    private Integer activityType;

    /**
     * 活动优惠一级分类ID
     */
    @Field("CategoryID")
    private Long categoryID;

    /**
     * 活动优惠二级分类ID
     */
    @Field("SubCategoryID")
    private Long subCategoryID;

    /**
     * 小程序按钮
     */
    @Field("Miniprogram")
    private MiniprogramWeixinButton miniprogram;

    public WeixinButton() {
        this.subButton = new ArrayList<>();
    }
}

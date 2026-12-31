package com.jd.mallcoo.mp.pojo.entity.picks;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 首页模块配置
 */
@Data
@Document(collection = "IndexPage")
public class IndexPage extends BaseCommonEntity {

    /**
     * 配置应用于哪个平台
     */
    @Field("PlatForm")
    @JsonProperty("PlatForm")
    private Integer platForm;

    /**
     * 页面类型：首页、个人中心
     */
    @Field("PageType")
    @JsonProperty("PageType")
    private Integer pageType;

    /**
     * 首页模板样式
     */
    @Field("PageTemplateStyle")
    @JsonProperty("PageTemplateStyle")
    private Integer pageTemplateStyle;

    /**
     * 首页配置名称
     */
    @Field("PageSettingName")
    @JsonProperty("PageSettingName")
    private String pageSettingName;

    /**
     * 全局设置
     */
    @Field("GlobalSetting")
    @JsonProperty("GlobalSetting")
    private PageGlobalSetting globalSetting;

    /**
     * 第三方首页
     */
    @Field("ThirdIndexUrl")
    @JsonProperty("ThirdIndexUrl")
    private String thirdIndexUrl;

    /**
     * 是否全屏，当存在全屏滚屏时为true，否则为false
     */
    @Field("IsFullScreen")
    @JsonProperty("IsFullScreen")
    private Boolean isFullScreen;

    /**
     * 页面元素集合
     */
    @Field("PageItemList")
    @JsonProperty("PageItemList")
    private List<PageItem> pageItemList;

    /**
     * 固底菜单
     */
    @Field("BottomMenu")
    @JsonProperty("BottomMenu")
    private BottomMenu bottomMenu;

    /**
     * 会员信息
     */
    @Field("UserInfo")
    @JsonProperty("UserInfo")
    private UserInfoPageItem userInfo;

    /**
     * 会员卡
     */
    @Field("UserCard")
    @JsonProperty("UserCard")
    private UserCardPageItem userCard;

    /**
     * 付费会员卡
     */
    @Field("UserCardPlus")
    @JsonProperty("UserCardPlus")
    private UserCardPlusPageItem userCardPlus;

    /**
     * 电商推广
     */
    @Field("ECommerce")
    @JsonProperty("ECommerce")
    private ECommercePageItem eCommerce;

    /**
     * 电商团购
     */
    @Field("TuanSeckill")
    @JsonProperty("TuanSeckill")
    private TuanSeckillPageItem tuanSeckill;

    /**
     * 电商秒杀
     */
    @Field("Seckill")
    @JsonProperty("Seckill")
    private SeckillPageItem seckill;

    /**
     * 电商普通秒杀
     */
    @Field("GeneralSeckill")
    @JsonProperty("GeneralSeckill")
    private GeneralSeckillPageItem generalSeckill;

    /**
     * 电商浮标
     */
    @Field("Buoy")
    @JsonProperty("Buoy")
    private BuoyPageItem buoy;

    /**
     * 会员卡片
     */
    @Field("Member")
    @JsonProperty("Member")
    private MemberPageItem member;

    /**
     * 电商商户列表
     */
    @Field("Merchant")
    @JsonProperty("Merchant")
    private MerchantPageItem merchant;

    /**
     * 辅助空白组件
     */
    @Field("EmptyPageItems")
    @JsonProperty("EmptyPageItems")
    private List<EmptyPageItem> emptyPageItems;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    /**
     * 是否为当前生效配置（主要用于标记草稿）
     */
    @Field("IsActive")
    @JsonProperty("IsActive")
    private Boolean isActive = false;

    /**
     * 商场名字
     */
    @Field("MallName")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 针对特殊商场存在多个小程序 用AppId区分
     */
    @Field("AppId")
    @JsonProperty("AppId")
    private String appId;

    /**
     * 版本
     */
    @Field("Verson")
    @JsonProperty("Verson")
    private Integer verson;

    /**
     * 应用到的【首页、小程序等等】
     */
    @Field("PageApplyPlatformList")
    @JsonProperty("PageApplyPlatformList")
    private List<PageApplyPlatform> pageApplyPlatformList;

    /**
     * 页面描述
     */
    @Field("PageDesc")
    @JsonProperty("PageDesc")
    private String pageDesc;

    /**
     * 草稿箱ID
     */
    @Field("DraftID")
    @JsonProperty("DraftID")
    private Long draftID;

    /**
     * 小程序登录配置
     */
    @Field("AppletLoginConfigs")
    @JsonProperty("AppletLoginConfigs")
    private List<AppletTempForm> appletLoginConfigs;
}
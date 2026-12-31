package com.jd.mallcoo.mp.pojo.entity.picks;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageGlobalSetting;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 个人中心配置
 */
@Data
@Document(collection = "UserCenterSetting")
public class UserCenterSetting extends BaseCommonEntity {

    /**
     * 配置名称
     */
    @Field("SettingName")
    @JsonProperty("SettingName")
    private String settingName;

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
    private Boolean isActive;

    /**
     * 个人中心模板样式
     */
    @Field("TemplateStyle")
    @JsonProperty("TemplateStyle")
    private Integer templateStyle;

    /**
     * 个人中心页面元素列表
     */
    @Field("PageItemList")
    @JsonProperty("PageItemList")
    private List<UCBasePageItem> pageItemList;

    /**
     * 功能模块组
     */
    @Field("FunctionList")
    @JsonProperty("FunctionList")
    private List<FunctionModule> functionList;

    /**
     * 会员信息
     */
    @Field("UserInfo")
    @JsonProperty("UserInfo")
    private UserInfoModule userInfo;

    /**
     * 会员卡
     */
    @Field("UserCard")
    @JsonProperty("UserCard")
    private UserCardModule userCard;

    /**
     * 全局设置
     */
    @Field("GlobalSetting")
    @JsonProperty("GlobalSetting")
    private PageGlobalSetting globalSetting;

    /**
     * 富文本组件列表
     */
    @Field("ArticleList")
    @JsonProperty("ArticleList")
    private List<UCArticlePageItem> articleList;

    /**
     * 自定义组件列表
     */
    @Field("CustomList")
    @JsonProperty("CustomList")
    private List<UCCustomPageItem> customList;

    @Field("RowList")
    @JsonProperty("RowList")
    private List<String> rowList;
}
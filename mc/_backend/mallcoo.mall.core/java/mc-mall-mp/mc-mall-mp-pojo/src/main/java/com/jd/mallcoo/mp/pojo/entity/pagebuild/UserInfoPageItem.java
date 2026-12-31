package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 用户信息页面组件
 * 对应C#: UserInfoPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "UserInfoPageItem")
public class UserInfoPageItem extends BasePageItem {

    /**
     * 会员信息样式（1左头像无底图、2左头像加底图、3中头像加底图）
     */
    @Field("UserInfoStyle")
    @JsonProperty("UserInfoStyle")
    private Integer userInfoStyle;

    /**
     * 会员信息背景图类型
     *
     * <p>枚举类型: UserInfoBgType</p>
     *
     * @deprecated 已废弃
     */
    @Deprecated
    @Field("BgType")
    @JsonProperty("BgType")
    private Integer bgType;

    /**
     * 会员信息背景图
     */
    @Field("UserInfoBgPhoto")
    @JsonProperty("UserInfoBgPhoto")
    private String userInfoBgPhoto;

    /**
     * 登录后是否显示会员卡卡样,true为显示
     */
    @Field("HasCardBg")
    @JsonProperty("HasCardBg")
    private Boolean hasCardBg;

    /**
     * 会员信息中的按钮列表，收藏店铺、新消息、签到这三个按钮，此前的数据为null显示全部。
     * 新功能保存之后就算全部隐藏也是有数据的，只是display=false而已
     */
    @Field("ButtonList")
    @JsonProperty("ButtonList")
    private List<UserInfoButton> buttonList;

    /**
     * 扩展图片列表，目前用于样式4的图片列表
     */
    @Field("ButtonListExt")
    @JsonProperty("ButtonListExt")
    private List<FunctionButton> buttonListExt;

    /**
     * 辅助文字颜色
     */
    @Field("SubFontColor")
    @JsonProperty("SubFontColor")
    private String subFontColor;

    /**
     * 账号设置图标
     */
    @Field("SetUpIcon")
    @JsonProperty("SetUpIcon")
    private String setUpIcon;

    /**
     * 会员卡使用图标
     */
    @Field("CardIcon")
    @JsonProperty("CardIcon")
    private String cardIcon;

    /**
     * 是否显示付费会员
     */
    @Field("IsSeniorMember")
    @JsonProperty("IsSeniorMember")
    private Boolean isSeniorMember;

    /**
     * 付费会员配置信息
     */
    @Field("SeniorMember")
    @JsonProperty("SeniorMember")
    private PaidMemberInfo seniorMember;

    /**
     * 会员等级背景颜色
     */
    @Field("GradeBgColor")
    @JsonProperty("GradeBgColor")
    private String gradeBgColor;

    /**
     * 构造函数，初始化页面组件类型和付费会员信息
     */
    public UserInfoPageItem() {
        this.setPageAsse(101); // PageAsse.UC_UserInfo = 101
        this.seniorMember = new PaidMemberInfo();
    }
}

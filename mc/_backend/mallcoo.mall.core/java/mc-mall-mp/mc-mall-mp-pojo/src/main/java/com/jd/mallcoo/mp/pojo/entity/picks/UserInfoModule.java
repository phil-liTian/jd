package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 会员信息
 */
@Data
public class UserInfoModule extends UCBasePageItem {

    /**
     * 会员信息样式
     */
    @Field("UserInfoStyle")
    private Integer userInfoStyle;

    /**
     * 会员信息背景图
     */
    @Field("UserInfoBgPhoto")
    private String userInfoBgPhoto;

    /**
     * 登录后是否显示会员卡卡样
     */
    @Field("HasCardBg")
    private Boolean hasCardBg;

    /**
     * 会员信息中的按钮列表
     */
    @Field("ButtonList")
    private List<UserInfoButton> buttonList;
}
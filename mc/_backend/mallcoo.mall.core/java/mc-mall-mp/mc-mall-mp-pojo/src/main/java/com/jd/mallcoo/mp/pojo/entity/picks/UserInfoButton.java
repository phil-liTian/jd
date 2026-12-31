package com.jd.mallcoo.mp.pojo.entity.picks;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员信息按钮
 */
@Data
public class UserInfoButton {

    /**
     * 按钮类型
     */
    @Field("ButtonType")
    private Integer buttonType;

    /**
     * true显示,false隐藏
     */
    @Field("Display")
    private Boolean display;
}
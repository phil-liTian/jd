package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserInfoPageItem;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 用户信息视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class UserInfoViewModel extends UserInfoPageItem {
    
    @JsonProperty("_UserInfoBgPhotoUrl")
    private String userInfoBgPhotoUrl;
    @JsonProperty("_DisplayBtnCount")
    private int displayBtnCount;
}

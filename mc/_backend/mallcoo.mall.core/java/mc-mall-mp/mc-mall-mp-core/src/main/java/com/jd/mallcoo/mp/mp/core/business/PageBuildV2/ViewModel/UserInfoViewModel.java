package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserInfoPageItem;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 用户信息视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class UserInfoViewModel extends UserInfoPageItem {
    
    private String userInfoBgPhotoUrl;
    private Integer displayBtnCount;
}

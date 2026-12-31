package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserCardPageItem;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 用户卡片视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class UserCardViewModel extends UserCardPageItem {
    
    private String imgKoubei;
    private String imgLoading;
}

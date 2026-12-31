package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IndexNavigator;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 导航视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class NaviViewModel extends IndexNavigator {
    
    private String centerUrl;
}

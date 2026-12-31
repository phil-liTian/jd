package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IndexNavigator;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 导航视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class NaviViewModel extends IndexNavigator {
    
    @JsonProperty("_CenterUrl")
    private String centerUrl;
}

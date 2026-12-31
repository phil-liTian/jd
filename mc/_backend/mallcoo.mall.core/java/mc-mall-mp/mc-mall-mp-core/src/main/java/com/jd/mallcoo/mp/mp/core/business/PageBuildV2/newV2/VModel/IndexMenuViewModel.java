package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 首页菜单视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class IndexMenuViewModel extends IndexMenu {
    
    @JsonProperty("_ClassCol")
    private String classCol;
    @JsonProperty("_PhotoSrc")
    private String photoSrc;
}

/**
 * 菜单项视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
class MenuItemViewModel extends MenuItem {

    @JsonProperty("_PhotoSrc")
    private String photoSrc;
}

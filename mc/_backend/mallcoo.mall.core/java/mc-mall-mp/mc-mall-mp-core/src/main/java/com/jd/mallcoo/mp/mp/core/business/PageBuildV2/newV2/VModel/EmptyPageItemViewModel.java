package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.EmptyPageItem;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 空页面项视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class EmptyPageItemViewModel extends EmptyPageItem {
    // 继承父类属性，无需额外字段
}

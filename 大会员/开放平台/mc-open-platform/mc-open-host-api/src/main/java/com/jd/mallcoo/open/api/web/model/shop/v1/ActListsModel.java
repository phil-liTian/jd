package com.jd.mallcoo.open.api.web.model.shop.v1;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 活动列表模型
 * Activity Lists Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ActListsModel {

    /**
     * 优惠列表
     */
    private List<SPModel> spModelList;

    /**
     * 活动列表
     */
    private List<SAModel> saModelList;

    /**
     * 团购列表
     */
    private List<SGModel> sgModelList;
}

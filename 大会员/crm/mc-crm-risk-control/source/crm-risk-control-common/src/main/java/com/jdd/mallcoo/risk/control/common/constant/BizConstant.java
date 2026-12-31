package com.jdd.mallcoo.risk.control.common.constant;

import cn.hutool.core.collection.ListUtil;

import java.util.List;

/**
 * 业务常量
 *
 * @author yuanchengman
 * @date 2020-12-10
 */
public class BizConstant {
    /**
     * crm 2.0 版本
     */
    public static final String CRM_V2 = "2.0";

    /**
     * crm 2.0 版本
     */
    public static final String CRM_V3 = "3.0";

    /**
     * crm 2.0 中有效的数据状态，0：冻结，1：正常。
     */
    public static final List<Integer> CRM_V2_AVAILABLE_STATUS = ListUtil.of(0, 1);

    /**
     * crm 2.0 的数据状态，1：正常。
     */
    public static final Integer CRM_V2_NORMAL_STATUS = 1;

    /**
     * crm 2.0 的数据状态，0：冻结。
     */
    public static final Integer CRM_V2_FREEZED_STATUS = 0;
}

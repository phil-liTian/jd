package com.jd.mallcoo.open.api.web.model.shop.v1;

import com.jd.mallcoo.open.api.web.enums.Status;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 更新商家模型
 * Update Shop Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UpdateShopModel {

    /**
     * ID
     */
    private String id;

    /**
     * 名称
     */
    private String name;

    /**
     * 别名
     */
    private String secondaryName;

    /**
     * 拼音
     */
    private String pinYin;

    /**
     * 商家类型
     */
    private com.jd.mallcoo.open.api.web.enums.ShopType shopType;

    /**
     * 业态ID 一级
     */
    private String commercialID;

    /**
     * 业态ID 二级
     */
    private String subCommercialID;

    /**
     * 简介
     */
    private String desc;

    /**
     * 地址
     */
    private String address;

    /**
     * 电话列表
     */
    private List<TelPhone> telphoneList;

    /**
     * 状态
     */
    private Status status;

    /**
     * 快速查询号
     */
    private String searchNum;

    /**
     * 电话模型
     * Telephone Model
     */
    @Data
    @NoArgsConstructor
    @AllArgsConstructor
    public static class TelPhone {

        /**
         * 电话号码
         */
        private String phone;

        /**
         * 电话备注
         */
        private String phoneRemark;
    }
}

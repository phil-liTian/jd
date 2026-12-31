package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import lombok.Getter;
import lombok.Setter;

/**
 * 商户查询条件
 * 用于封装商户列表查询的条件参数
 */
@Getter
@Setter
public class ShopQueryCondition {

    /** 商场ID */
    private Long mallId;

    /** 商户类型 */
    private Integer shopType;

    /** 业态类型ID */
    private Integer commercialTypeId;

    /** 状态 */
    private Integer status;

    /** 楼层ID */
    private Integer floorId;

    /** 门牌号 */
    private String doorNo;

    /** 信息完整度筛选 */
    private Integer infoId;

    /** 分区ID */
    private Integer blockId;

    /** 商户编码 */
    private String shopCode;

    /** 关键词（商户名称/拼音/简称） */
    private String keyword;

    /** 上架状态 1-未下架 2-已下架 */
    private Integer shelfOffStatus;

    /** 运营状态 */
    private Integer opStatus;

    /** 排序字段 */
    private String sortField;

    /** 排序方向 asc/desc */
    private String sortDirection;

    /** 页码（从1开始） */
    private int pageIndex = 1;

    /** 每页大小 */
    private int pageSize = 10;

    /**
     * 快速创建查询条件
     */
    public static ShopQueryCondition builder() {
        return new ShopQueryCondition();
    }

    public ShopQueryCondition mallId(Long mallId) {
        this.mallId = mallId;
        return this;
    }

    public ShopQueryCondition shopType(Integer shopType) {
        this.shopType = shopType;
        return this;
    }

    public ShopQueryCondition commercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
        return this;
    }

    public ShopQueryCondition status(Integer status) {
        this.status = status;
        return this;
    }

    public ShopQueryCondition floorId(Integer floorId) {
        this.floorId = floorId;
        return this;
    }

    public ShopQueryCondition doorNo(String doorNo) {
        this.doorNo = doorNo;
        return this;
    }

    public ShopQueryCondition keyword(String keyword) {
        this.keyword = keyword;
        return this;
    }

    public ShopQueryCondition shelfOffStatus(Integer shelfOffStatus) {
        this.shelfOffStatus = shelfOffStatus;
        return this;
    }

    public ShopQueryCondition opStatus(Integer opStatus) {
        this.opStatus = opStatus;
        return this;
    }

    public ShopQueryCondition pageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
        return this;
    }

    public ShopQueryCondition pageSize(int pageSize) {
        this.pageSize = pageSize;
        return this;
    }

    public ShopQueryCondition sortField(String sortField) {
        this.sortField = sortField;
        return this;
    }

    public ShopQueryCondition sortDirection(String sortDirection) {
        this.sortDirection = sortDirection;
        return this;
    }
}
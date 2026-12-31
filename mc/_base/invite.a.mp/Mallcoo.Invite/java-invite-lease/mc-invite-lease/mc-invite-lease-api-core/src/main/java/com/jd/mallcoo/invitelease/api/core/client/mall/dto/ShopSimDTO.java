package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

public class ShopSimDTO {
    //
    // 摘要:
    //     商家ID
    private long id;
    //
    // 摘要:
    //     商场ID
    private String name;
    //
    // 摘要:
    //     主数据系统项目id
    private long mallId;
    //
    // 摘要:
    //     商户类型：1普通,2餐饮,3影院,4KTV,5冰场
    private Integer shopType;
    //
    // 摘要:
    //     ShopCode(Crm)
    private String shopCode;

    //
    // 摘要:
    //     Logo
    private String logo;

    //
    // 摘要:
    //     营业状态：营业中|1，停止营业|2，装修中|3,即将开业|4
    private int opStatus;

    //
    // 摘要:
    //     删除|-1,冻结|0,正常|1
    private Integer status;

    //
    // 摘要:
    //     是否下架
    private boolean shelfOff;

    //
    // 摘要:
    //     商户模式：实体商户|1，虚拟商户|2
    private Integer shopMode;
    //
    // 摘要:
    //     主数据系统商家id
    private String mainId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public int getOpStatus() {
        return opStatus;
    }

    public void setOpStatus(int opStatus) {
        this.opStatus = opStatus;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public boolean isShelfOff() {
        return shelfOff;
    }

    public void setShelfOff(boolean shelfOff) {
        this.shelfOff = shelfOff;
    }

    public Integer getShopMode() {
        return shopMode;
    }

    public void setShopMode(Integer shopMode) {
        this.shopMode = shopMode;
    }

    public String getMainId() {
        return mainId;
    }

    public void setMainId(String mainId) {
        this.mainId = mainId;
    }
}

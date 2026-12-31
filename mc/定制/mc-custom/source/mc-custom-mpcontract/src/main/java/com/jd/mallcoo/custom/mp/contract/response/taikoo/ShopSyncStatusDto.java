package com.jd.mallcoo.custom.mp.contract.response.taikoo;

/**
 * @Author penghaiqing3
 * @Date 2025/5/9 13:56
 * @Desc 商户同步状态
 */
public class ShopSyncStatusDto {

    /**
     * 所属商场ID
     */
    private Long mallId;

    /**
     * 所属商场
     */
    private String mallCode;


    /**
     * 所属商场名称
     */
    private String mallName;

    /**
     * 业态是否同步
     */
    private boolean commercialSync;

    /**
     * 商户是否同步
     */
    private boolean shopSync;

    /**
     * 源商场商户数量
     */
    private long srcShopCount;

    /**
     * 同步商户数量
     */
    private long syncShopCount;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public boolean isCommercialSync() {
        return commercialSync;
    }

    public void setCommercialSync(boolean commercialSync) {
        this.commercialSync = commercialSync;
    }

    public boolean isShopSync() {
        return shopSync;
    }

    public void setShopSync(boolean shopSync) {
        this.shopSync = shopSync;
    }

    public long getSrcShopCount() {
        return srcShopCount;
    }

    public void setSrcShopCount(long srcShopCount) {
        this.srcShopCount = srcShopCount;
    }

    public long getSyncShopCount() {
        return syncShopCount;
    }

    public void setSyncShopCount(long syncShopCount) {
        this.syncShopCount = syncShopCount;
    }
}

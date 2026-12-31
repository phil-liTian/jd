package com.jd.mallcoo.mp.user.contract;

import com.google.common.base.MoreObjects;
import com.google.common.base.Objects;

/**
 * @author zzc
 */
public class GetPlatformInfoRequest {
    private long shopId;
    private long mallId;
    private long groupId;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }


    @Override
    public boolean equals(Object obj) {
        if (obj == null) {
            return false;
        }
        if (getClass() != obj.getClass()) {
            return false;
        }

        final GetPlatformInfoRequest other = (GetPlatformInfoRequest) obj;
        return
                Objects.equal(this.shopId, other.shopId) &&
                        Objects.equal(this.mallId, other.mallId) &&
                        Objects.equal(this.groupId, other.groupId);
    }

    @Override
    public int hashCode() {
        int result = 1;

        result = 31 * result + Long.hashCode(this.shopId);
        result = 31 * result + Long.hashCode(this.mallId);
        result = 31 * result + Long.hashCode(this.groupId);

        return result;
    }

    @Override
    public String toString() {
        return MoreObjects.toStringHelper(this)
                .add("shopId", shopId)
                .add("mallId", mallId)
                .add("groupId", groupId)
                .toString();
    }
}

package com.jd.mallcoo.cardvoucher.client.messagecenter2.entity;

/**
 * @author gelian
 * @date 2023/7/5
 */
public class OrderCollection {
    private String businessId;

    private String authApplyId;

    private String relationId;

    public String getBusinessId() {
        return this.businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getAuthApplyId() {
        return this.authApplyId;
    }

    public void setAuthApplyId(String authApplyId) {
        this.authApplyId = authApplyId;
    }

    public String getRelationId() {
        return this.relationId;
    }

    public void setRelationId(String relationId) {
        this.relationId = relationId;
    }
}

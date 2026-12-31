package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import lombok.Data;
import lombok.experimental.Accessors;
import java.util.ArrayList;
import java.util.List;

/**
 * 批量投放优惠券请求
 */
@Data
@Accessors(chain = true)
public class PutInCouponBatchRequest {
    
    /**
     * 集团ID【集团业务必填，否则请勿传入】
     */
    private long groupID;
    
    /**
     * 商场ID【商场业务必填，集团业务请勿传入】
     */
    private long mallID;
    
    /**
     * 商户ID【商户业务必填，其它业务请勿传入】
     */
    private long shopID;
    
    /**
     * 操作人ID【必填】
     */
    private long userID;
    
    /**
     * 操作人姓名【必填】
     */
    private String userName;
    
    /**
     * 新增的卡券投放【新增必填】
     */
    private List<PutInCouponEntity> addPutInCoupon = new ArrayList<>();
    
    /**
     * 修改的卡券投放信息【修改必填】
     */
    private List<PutInCouponEntity> updatePutInCoupon = new ArrayList<>();
    
    /**
     * 删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除【删除必填】
     */
    private List<PutInCouponEntity> deletePutInCoupon = new ArrayList<>();


    /**
     * 组织架构节点ID集合
     */
    private List<Long> nodeIDList;
    
    /**
     * 初始化
     */
    public PutInCouponBatchRequest() {
        this.addPutInCoupon = new ArrayList<>();
        this.updatePutInCoupon = new ArrayList<>();
        this.deletePutInCoupon = new ArrayList<>();
    }
}
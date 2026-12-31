package com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon;

import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 后台发券的每张券发放结果信息表 - 仓储
 * 对应 C#: MPPutInInfoTRuleInfoRepositoryAsync
 */
@Repository
public class MPPutInInfoTRuleInfoRepository extends CardVoucherBaseRepository<MPPutInInfoTRuleInfo, Long> {

    /**
     * 批量新增
     *
     * @param entities 实体列表
     */
    public void addBatch(List<MPPutInInfoTRuleInfo> entities) {
        insertBatch(entities);
    }
}

package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.jd.mallcoo.cardvoucher.entity.couponcenter.ShopRelationTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户与业务绑定关系变更表 仓储
 * 对应 C#: ShopRelationTaskRepository
 */
@Repository
public class ShopRelationTaskRepository extends CouponCenterBaseRepository<ShopRelationTask, String> {

    /**
     * 新增一条数据
     *
     * @param mallID         商场ID
     * @param cvrID          券规则ID
     * @param cvrNo          券规则编号
     * @param picmID         投放ID
     * @param tpID           第三方ID
     * @param shopIDList     商户ID列表
     * @param putInChannelID 投放渠道ID（PICID）
     * @param operateType    数据操作类型
     * @return 创建的任务实体
     */
    public ShopRelationTask add(long mallID, long cvrID, String cvrNo, long picmID, String tpID,
                                List<Long> shopIDList, long putInChannelID, int operateType) {
        ShopRelationTask task = new ShopRelationTask();
        task.setMallID(mallID);
        task.setCvrid(cvrID);
        task.setCvrNo(cvrNo);
        task.setPicmid(picmID);
        task.setThirdPartyID(tpID);
        task.setShopIDList(shopIDList);
        task.setPutInChannelID(putInChannelID);
        task.setOperateType(operateType);
        task.setTaskStatus(1);
        task.setCreateTime(LocalDateTime.now());
        task.setUpdateTime(LocalDateTime.now());

        insert(task);
        return task;
    }
}

package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.ShopRelationTask;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 商户与业务绑定关系变更表 仓储
 */
@Repository
public class ShopRelationTaskRepository extends CouponCenterBaseRepository<ShopRelationTask, String> {

    /**
     * 新增一条数据
     *
     * @param mallID
     * @param cvrID
     * @param cvrNo
     * @param picmID
     * @param tpID
     * @param shopIDList
     * @param putinChannelID 投放渠道ID（PICID）
     * @param operateType 数据操作类型
     * @return ShopRelationTask
     */
    public ShopRelationTask add(long mallID, long cvrID, String cvrNo, long picmID, String tpID, List<Long> shopIDList, long putinChannelID, int operateType) {
        ShopRelationTask task = new ShopRelationTask();
        task.setMallID(mallID);
        task.setCVRID(cvrID);
        task.setCVRNo(cvrNo);
        task.setPICMID(picmID);
        task.setThirdPartyID(tpID);
        task.setShopIDList(shopIDList);
        task.setPutInChannelID(putinChannelID);
        task.setOperateType(operateType);
        task.setTaskStatus(1);
        task.setCreateTime(LocalDateTime.now());
        task.setUpdateTime(LocalDateTime.now());

        insert(task);
        return task;
    }

    /**
     * 新增一条用来删除的数据（入参稀少）
     *
     * @param mallID
     * @param picmID
     * @param putinChannelID 投放渠道ID（PICID）
     * @return ShopRelationTask
     */
    public ShopRelationTask addForDelete(long mallID, long picmID, long putinChannelID) {
        return add(mallID, 0, null, picmID, null, null, putinChannelID, 1);
    }
}

package com.jd.mallcoo.task.core.repository.coupon;

import com.jd.mallcoo.pojo.info.CouponBeToExpireTimeRecord;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;

/**
 * 券即将过期时间记录表 仓储
 */
@Repository
public class CouponBeToExpireTimeRecordRepository extends CouponCenterBaseRepository<CouponBeToExpireTimeRecord, String> {

    /**
     * 获取一批当前需要发送的
     *
     * @param limit 限制数量
     * @return 券即将过期时间记录列表
     */
    public List<CouponBeToExpireTimeRecord> getListBySend(int limit) {
        //发放时间限定在当前之后15分钟
        LocalDateTime startSendTime = LocalDateTime.now();
        LocalDateTime endSendTime = startSendTime.plusMinutes(15);

        //查询条件没有UserID，但是索引是以UserID开头，是因为Sort中也可以命中该索引（跟DBA确认过的）
        Query query = new Query();
        query.addCriteria(Criteria.where("SendTime").gte(startSendTime).lte(endSendTime));
        query.limit(limit);
        
        query.fields().include("MallID").include("UserID").include("CouponID").include("SendTime");
        
        //注：不在mongodb中排序，改为取出来后在内存中排序，是因为查询条件只有SendTime，再加上排序会导致mongodb的性能出现问题
        List<CouponBeToExpireTimeRecord> entityList = super.getList(query);
        
        // 在内存中排序
        Collections.sort(entityList, new Comparator<CouponBeToExpireTimeRecord>() {
            @Override
            public int compare(CouponBeToExpireTimeRecord o1, CouponBeToExpireTimeRecord o2) {
                int userIdCompare = Long.compare(o1.getUserID(), o2.getUserID());
                if (userIdCompare != 0) {
                    return userIdCompare;
                }
                return o1.getSendTime().compareTo(o2.getSendTime());
            }
        });
        
        return entityList;
    }

    /**
     * 结束一批指定的任务
     *
     * @param ids ID集合
     */
    public void finish(List<String> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));
        
        super.delete(query);
    }
}
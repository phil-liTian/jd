package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.energy.ExportPreClearEnergyRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetUserEnergyListRequest;
import com.jd.mallcoo.custom.mp.contract.response.energy.ExportPreClearEnergyResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJPreClearEnergy;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJUserEnergy;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 绿能预清零数据Repository
 * 
 * @author JoyCode
 * @date 2024-11-27
 */
@Repository
public class HJPreClearEnergyRepository extends BaseIDRepository<HJPreClearEnergy> {


    /**
     * 检查是否存在重复记录
     * 根据用户ID和清零年度检查是否已存在记录
     *
     * @param userId 用户ID
     * @param clearYear 清零年度
     * @return 是否存在重复记录
     */
    public boolean existsByUserIdAndClearYear(Long mallId, Long userId, Integer clearYear){
        if (mallId == null ||userId == null || clearYear == null) {
            return false;
        }
        
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId)
                .and("ClearYear").is(clearYear).and(DBConsts.IS_DEL).is(false);
        
        return exist(criteria);
    }


    public Pager<ExportPreClearEnergyResponse> findByClearYearAndClearCycle(ExportPreClearEnergyRequest req, boolean isAllCount) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("ClearYear").is(req.getClearYear());

        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
        query.allowDiskUse(true);

        if (isAllCount){
            long totalCount = count(criteria);
            List<ExportPreClearEnergyResponse> dto = new ArrayList<>();
            return new Pager<>(0, 0, totalCount, dto);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), query, ExportPreClearEnergyResponse.class, null);
    }


    /**
     * 分页查询有剩余绿能的用户 (兼容性方法，内部使用游标分页优化)
     * @param pageSize 每页大小
     * @return 分页结果
     */
    public Pager<HJPreClearEnergy> getPreClearUsersWithEnergy(Long lastId, Integer clearYear, int pageSize) {

        // 使用游标分页优化
        Criteria criteria = Criteria.where("ClearYear").is(clearYear)
//                .and("Status").is(1) // 1-待清零 ; 执行过程中，可被改变
                .and(DBConsts.IS_DEL).is(false);

        // 添加游标条件：ID小于lastId（因为按ID降序排列）
        if (lastId != null && lastId > 0) {
            criteria.and(DBConsts.ID).gt(lastId);
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)); //从小到大
        query.limit(pageSize + 1); // 多查询一条用于判断是否还有下一页

        List<HJPreClearEnergy> list = mongoTemplate.find(query, getClassT());

        // 计算总数（仅在需要时计算，避免性能开销）

        // 判断是否还有下一页
        boolean hasNext = list.size() > pageSize;
        if (hasNext) {
            list = list.subList(0, pageSize); // 移除多查询的那一条
        }

        // 对于兼容性，这里返回pageIndex=1的固定值
        // 实际使用游标分页时，pageIndex概念不再适用
        return new Pager<>(1, pageSize, 0, list);

    }


}
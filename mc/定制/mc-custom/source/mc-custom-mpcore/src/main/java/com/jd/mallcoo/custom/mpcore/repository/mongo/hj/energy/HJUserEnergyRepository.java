package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.common.enums.hj.ExchangeTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetCarbonListRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetUserEnergyListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.CarbonDetailResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJUserEnergy;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Pageable;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;


@Repository
public class HJUserEnergyRepository extends BaseIDRepository<HJUserEnergy> {

    /**
     * 分页查询有剩余绿能的用户 (兼容性方法，内部使用游标分页优化)
     * @param pageSize 每页大小
     * @return 分页结果
     */
    public Pager<HJUserEnergy> getUsersWithRemainingEnergy(Long lastId, int pageSize) {

        // 使用游标分页优化
        Criteria criteria = Criteria.where("RemainingEnergyValue").gt(0).and(DBConsts.IS_DEL).is(false);

        // 添加游标条件：ID小于lastId（因为按ID降序排列）
        if (lastId != null && lastId > 0) {
            criteria.and(DBConsts.ID).gt(lastId);
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)); //从小到大
        query.limit(pageSize + 1); // 多查询一条用于判断是否还有下一页

        List<HJUserEnergy> list = mongoTemplate.find(query, getClassT());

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




    public Pager<UserEnergyResponse> qryUserEnergyListPage(GetUserEnergyListRequest req, boolean isAllCount) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        List<Criteria> orConditions = new ArrayList<>();

        if (req.getExchangeType() != null && req.getExchangeType() > 0) {
            // 1,兑换树苗; 3,兑换积分; 13,兑换树苗或积分; 14,兑换树苗和积分
            Criteria saplingWhere = Criteria.where("ExchangeSapling").gt(0);
            Criteria bonusWhere = Criteria.where("ExchangePoints").gt(0);
            switch (req.getExchangeType()){
                case 1:
                    criteria.and("ExchangeSapling").gt(0);
                    break;
                case 2:
                    criteria.and("ExchangePoints").gt(0);
                    break;
                case 13:
                    orConditions.add(
                            new Criteria().orOperator(
                                    saplingWhere,
                                    bonusWhere
                            )
                    );
                    break;
                case 14:
                    criteria.and("ExchangeSapling").gt(0);
                    criteria.and("ExchangePoints").gt(0);
                    break;
            }
        }

        if (req.getCarbonType() != null && req.getCarbonType() > 0) {
            if(req.getCarbonType() == 1){
                criteria.and("TotalCarbonValue").gt(0);
            }else{
                criteria.and("TotalCarbonValue").is(0);
            }
        }

        if(req.getTotalEnergyStart() != null && req.getTotalEnergyEnd() != null){
            criteria.and("TotalEnergyValue").gte(req.getTotalEnergyStart()).lte(req.getTotalEnergyEnd());

        }else{
            if(req.getTotalEnergyStart() != null){
                criteria.and("TotalEnergyValue").gte(req.getTotalEnergyStart());
            }else if(req.getTotalEnergyEnd() != null){
                criteria.and("TotalEnergyValue").lte(req.getTotalEnergyEnd());
            }
        }

        if(req.getRemainingEnergyStart() != null && req.getRemainingEnergyEnd() != null){
            criteria.and("RemainingEnergyValue").gte(req.getRemainingEnergyStart()).lte(req.getRemainingEnergyEnd());
        }else {
            if (req.getRemainingEnergyStart() != null) {
                criteria.and("RemainingEnergyValue").gte(req.getRemainingEnergyStart());
            } else if (req.getRemainingEnergyEnd() != null) {
                criteria.and("RemainingEnergyValue").lte(req.getRemainingEnergyEnd());
            }
        }

        //非会员信息查询
        if(StringUtils.isEmpty(req.getUserMobile())){
            if (req.getTimeStart() != null && req.getTimeEnd() != null) { //展示结束时间大于等于搜索开始时间
                criteria.and("ActivationTime").gte(req.getTimeStart()).lte(req.getTimeEnd());
            }
        }

        // 处理 UserMobile 的 OR 条件
        if (StringUtils.isNotEmpty(req.getUserMobile())) {
            try {
                Long userId = Long.parseLong(req.getUserMobile());
                orConditions.add(
                        new Criteria().orOperator(
                                Criteria.where("UserId").is(userId),
                                Criteria.where("Mobile").is(req.getUserMobile())
                        )
                );
            } catch (NumberFormatException e) {
                orConditions.add(
                        new Criteria().orOperator(
                                Criteria.where("Mobile").is(req.getUserMobile())
                        )
                );
            }
        }
        // 合并所有 OR 条件到主查询（AND 逻辑）
        if (!orConditions.isEmpty()) {
            criteria.andOperator(orConditions.toArray(new Criteria[0]));
        }

//        criteria.andOperator(taskOrCriteria, mobileOrCriteria);

        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.allowDiskUse(true);

        if (isAllCount){
            long totalCount = count(criteria);
            List<UserEnergyResponse> dto = new ArrayList<>();
            return new Pager<>(0, 0, totalCount, dto);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), query, UserEnergyResponse.class, null);
    }


    /**
     * 修改碳值
     */
    public Boolean modifyCarbonValue(long mallID, long userID, double carbonValue, Integer taskForm){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallID).and("UserId").is(userID).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.inc("TotalCarbonValue",carbonValue);
        if(taskForm == TaskFormEnum.Walking.getCode()){
            update.inc("WalkingCarbonValue",carbonValue);
            update.inc("WalkingCount",1);
        }else if(taskForm == TaskFormEnum.BringCup.getCode()){
            update.inc("CupCarbonValue",carbonValue);
            update.inc("CupCount",1);
        }else if(taskForm == TaskFormEnum.EXCHANGE.getCode()){
            update.inc("ExchangeCarbonValue",carbonValue);
            update.inc("ExchangeCount",1);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }


    /**
     * 修改指定账户能量值
     */
    public Boolean modifyGreenEnergy(long id, int integral){
        var where = Criteria.where(DBConsts.ID).is(id).and("RemainingEnergyValue").gte(-integral);
        Update update = new Update();
        update.inc("RemainingEnergyValue",integral);
        if(integral > 0){
            update.inc("TotalEnergyValue",integral);
        }

        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }


    //region 刷数据 用
    /**
     * 修改指定账户总能量，剩余可用能量
     */
    public Boolean dataModifyGreenEnergy(long id, long totalIntegral, long remainingIntegral){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("RemainingEnergyValue", remainingIntegral);
        update.inc("TotalEnergyValue", totalIntegral);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }

    /**
     * 修改指定账户兑树苗次数
     */
    public Boolean dataModifyExchangeSapling(long id, Integer sapling){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("ExchangeSapling",sapling);

        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }

    /**
     * 修改碳值
     */
    public Boolean dataModifyCarbonValue(long mallID, long userID, double carbonValue){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallID).and("UserId").is(userID).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.inc("TotalCarbonValue",carbonValue);
        update.inc("WalkingCarbonValue",carbonValue);

        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }


    //endregion

}

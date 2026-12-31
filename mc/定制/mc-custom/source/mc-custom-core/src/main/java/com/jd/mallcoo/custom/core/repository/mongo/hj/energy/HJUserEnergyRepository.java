package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskStatusEnum;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetTaskListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetEnergyRankResponse;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetTaskListResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJUserEnergy;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenUser;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.WeeklyIntegralRecord;
import com.mongodb.client.model.Aggregates;
import com.mongodb.client.model.Filters;
import com.mongodb.client.model.Sorts;
import org.apache.commons.lang3.StringUtils;
import org.bson.Document;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.aggregation.*;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.List;
import java.util.OptionalInt;
import java.util.stream.IntStream;


@Repository
public class HJUserEnergyRepository extends BaseIDRepository<HJUserEnergy> {

    /**
     * 修改指定账户能量值
     */
    public Boolean modifyGreenEnergyAndExchangeValue(long id, long integral, Integer bonus, Integer sapling, Integer fund){
        var where = Criteria.where(DBConsts.ID).is(id).and("RemainingEnergyValue").gte(-integral);
        Update update = new Update();
        update.inc("RemainingEnergyValue",integral);
        if(bonus != null){
            update.inc("ExchangePoints",bonus);
        }
        if(sapling != null){
            update.inc("ExchangeSapling",sapling);
        }
        if(fund != null){
            update.inc("ExchangeFund", fund);
        }

        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }

    /**
     * 增减指定账户 可用能量值
     */
    public Boolean modifyRemainingEnergy(long id, long integral){
        var where = Criteria.where(DBConsts.ID).is(id).and("RemainingEnergyValue").gte(-integral);
        Update update = new Update();
        update.inc("RemainingEnergyValue",integral);

        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }

    /**
     * 修改指定账户能量值
     */
    public Boolean modifyGreenEnergy(long id, long integral, String userName, String nickName){
        var where = Criteria.where(DBConsts.ID).is(id).and("RemainingEnergyValue").gte(-integral);
        Update update = new Update();
        update.inc("RemainingEnergyValue",integral);
        if(integral > 0){
            update.inc("TotalEnergyValue",integral);
        }
        if(StringUtils.isNotEmpty(userName)){
            update.set("UserName", userName);
        }
        if(StringUtils.isNotEmpty(nickName)){
            update.set("NickName", nickName);
        }

        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class) != null;
    }

    /**
     * 用户UID 领取能量
     */
    public void modifyGreenEnergy(long mallId, long userId, long integral, String userName, String nickName){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        update.inc("RemainingEnergyValue",integral);
        update.inc("TotalEnergyValue",integral);
        if(StringUtils.isNotEmpty(userName)){
            update.set("UserName", userName);
        }
        if(StringUtils.isNotEmpty(nickName)){
            update.set("NickName", nickName);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class);
    }


    public GetEnergyRankResponse getUserRankOrOffice(long mallId, long userId, boolean isOfficeMember){

        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId);
        HJUserEnergy userEnergy = queryOne(where);
        if(userEnergy != null){
            if(userEnergy.getTotalEnergyValue() == 0){
                var mallCount = Criteria.where(DBConsts.MAll_ID).is(mallId);
                long count = count(mallCount);
                var result = ModelConverterUtil.toVo(userEnergy, GetEnergyRankResponse.class);
                result.setRank((int)count + 1);
                return result;
            }
            var whereCount = Criteria.where(DBConsts.MAll_ID).is(mallId).and("TotalEnergyValue").gt(userEnergy.getTotalEnergyValue());
            if(isOfficeMember){
                whereCount.and("OfficeMember").is(true);
            }
            var count = count(whereCount);

            var whereEnergy = Criteria.where(DBConsts.MAll_ID).is(mallId).and("TotalEnergyValue").is(userEnergy.getTotalEnergyValue());
            if(isOfficeMember){
                whereEnergy.and("OfficeMember").is(true);
            }
            ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "ActivationTime"));
            List<HJUserEnergy> userEnergyList = query(new Query(whereEnergy), sortFunction);
            if(!CollectionUtils.isEmpty(userEnergyList)){
                OptionalInt index = IntStream.range(0, userEnergyList.size())
                        .filter(i -> userEnergyList.get(i).getUserId() == userId)
                        .findFirst();
                if(index.isPresent()){
                    count += index.getAsInt();
                }
            }
            var result = ModelConverterUtil.toVo(userEnergy, GetEnergyRankResponse.class);
            result.setRank((int)count + 1);
            return result;
        }
        return null;
    }


    public Pager<GetEnergyRankResponse> qryUserEnergyListPage(GetEnergyRankListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("TotalEnergyValue").gt(0).and(DBConsts.IS_DEL).is(false);
        if(req.isOfficeMember()){
            criteria.and("OfficeMember").is(true);
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "TotalEnergyValue")).with(Sort.by(Sort.Direction.ASC, "ActivationTime"));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetEnergyRankResponse.class, sortFunction, null);
    }


    /**
     * 修改碳值
     */
    public Boolean modifyCarbonValue(long mallID, long userID, double carbonValue, Integer taskForm){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallID).and("UserId").is(userID).and(DBConsts.IS_DEL).is(false);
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
     * 更新 办公楼会员表示
     */
    public void updateUserOfficeMember(long mallId, long userId, Boolean officeMember){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        update.set("OfficeMember", officeMember);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(false).upsert(false);
        mongoTemplate.findAndModify(new Query(where),update,options, HJUserEnergy.class);
    }

}

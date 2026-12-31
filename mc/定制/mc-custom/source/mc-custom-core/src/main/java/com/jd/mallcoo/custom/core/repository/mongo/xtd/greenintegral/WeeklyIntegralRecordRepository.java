package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.UserRankingDto;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenUser;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.WeeklyIntegralRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

/**
 * @author liuxiaoqing45
 * @date 2022-08-30
 */
@Repository
public class WeeklyIntegralRecordRepository extends BaseIDRepository<WeeklyIntegralRecord> {
    /**
     * 修改积分
     * @return
     */
    public WeeklyIntegralRecord updateIntegral(WeeklyIntegralRecord record){

        var where = Criteria.where("GroupId").is(record.getGroupId()).and("UserId").is(record.getUserId())
                .and("Year").is(record.getYear()).and("WeekOfYear").is(record.getWeekOfYear());
        if(mongoTemplate.exists(new Query(where),WeeklyIntegralRecord.class))
        {
            Update update = new Update();
            update.inc("Integral",record.getIntegral());
            update.set("NickName", record.getNickName());
            update.set("Avatar", record.getAvatar());
            return mongoTemplate.findAndModify(new Query(where),update,WeeklyIntegralRecord.class);
        }else{
            return saveEntity(record);
        }
    }

    /**
     * 修改积分
     * @return
     */
    public WeeklyIntegralRecord updateIntegral(long id,long integral){

        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Integral",integral);
        return mongoTemplate.findAndModify(new Query(where),update,WeeklyIntegralRecord.class);
    }

    /**
     * 获取周数据记录
     * @param groupId
     * @param userId
     * @return
     */
    public WeeklyIntegralRecord getWeeklyIntegralRecord(long groupId,long userId){
        try {
            var weeklyAndYearRes=getWeeklyAndYear();
            var weekOfYear= weeklyAndYearRes.getT2();
            var year= weeklyAndYearRes.getT1();
            var where = Criteria.where("GroupId").is(groupId).and("UserId").is(userId)
                    .and("Year").is(year).and("WeekOfYear").is(weekOfYear).and(DBConsts.IS_DEL).ne(true);
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where),WeeklyIntegralRecord.class);
        }catch (Exception ex){
            throw new BizException(0, "获取用户异常");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }

    }

    /**
     * 获取周积分排名
     * @param groupId
     * @param userId
     * @return
     */
    public String getWeeklyIntegralRanking(long groupId,long userId){
        var weeklyIntegralRecord= getWeeklyIntegralRecord(groupId,userId);
        var list=getIntegralDescLimit1000(weeklyIntegralRecord);
        int pos = IntStream.range(0, list.size())
                .filter(i -> list.get(i).getUserId() == userId)
                .map(i -> i + 1)          // 索引 → 第几个
                .findFirst()
                .orElse(-1);              // 没找到返回 -1
        if(pos==-1){
            return "999+";
        }else{
            return String.valueOf(pos);
        }
//        var weeklyIntegralRecord= getWeeklyIntegralRecord(groupId,userId);
//        var
//        if(weeklyIntegralRecord==null||weeklyIntegralRecord.getIntegral()==0){
//            return 0;
//        }
//        var count=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
//                .and("Year").is(weeklyIntegralRecord.getYear()).and("WeekOfYear").is(weeklyIntegralRecord.getWeekOfYear())
//                .and("Integral").gte(weeklyIntegralRecord.getIntegral()).and("IsDel").ne(true)),WeeklyIntegralRecord.class);
//
//        var createTimeCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
//                .and("Year").is(weeklyIntegralRecord.getYear()).and("WeekOfYear").is(weeklyIntegralRecord.getWeekOfYear())
//                .and("Integral").is(weeklyIntegralRecord.getIntegral())
//                .and("FirstGetIntegral").gt(weeklyIntegralRecord.getFirstGetIntegral()).and("IsDel").ne(true)),WeeklyIntegralRecord.class);
//
//        return count-createTimeCount;
    }

    /**
     * 积分排名前1000人
     * @return
     */
    public List<WeeklyIntegralRecord> getIntegralDescLimit1000(WeeklyIntegralRecord weeklyIntegralRecord){
        var query=new Query(Criteria.where("GroupId").is(weeklyIntegralRecord.getGroupId())
                .and("Year").is(weeklyIntegralRecord.getYear()).and("WeekOfYear").is(weeklyIntegralRecord.getWeekOfYear()));
        query.limit(999);
        query.fields().include("UserId","Integral","GroupId");
        query.with(Sort.by(Sort.Direction.DESC, "Integral"));
        return  mongoTemplate.find(query,WeeklyIntegralRecord.class);
    }
    /**
     * 获取排序字段
     * @return
     */
    public Pager<UserRankingDto> getUserRankingList(Query query, int pageIndex, int pageSize){
        long totalCount = mongoTemplate.count(query, WeeklyIntegralRecord.class);
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        var list = mongoTemplate.find(query, WeeklyIntegralRecord.class);
        var dto = ModelConverterUtil.toVos(list, UserRankingDto.class);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    /**
     * 获取当前事件的年和周
     * @return
     */
    private Tuple2<Integer,Integer> getWeeklyAndYear(){
        Calendar calendar = Calendar.getInstance();
        calendar.setFirstDayOfWeek(Calendar.MONDAY);
        calendar.setTime(new Date());
        var year= calendar.get(Calendar.YEAR);
        var weekOfYear= calendar.get(Calendar.WEEK_OF_YEAR);
        return Tuples.of(year,weekOfYear);
    }

    /**
     * 真删除数据
     * @return
     */
    public long deleteWeeklyIntegralRecord(long id){
        var where=Criteria.where(DBConsts.ID).is(id);
        return mongoTemplate.remove(new Query(where), WeeklyIntegralRecord.class).getDeletedCount();
    }
}

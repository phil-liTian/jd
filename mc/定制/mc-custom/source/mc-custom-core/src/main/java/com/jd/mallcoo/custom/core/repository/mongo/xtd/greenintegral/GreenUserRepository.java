package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.UserRankingDto;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenUser;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.WeeklyIntegralRecord;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

/**
 * 参与绿色积分值的用户
 */
@Repository
public class GreenUserRepository {
    @Autowired
    private  WeeklyIntegralRecordRepository weeklyIntegralRecordRepository;
    @Autowired
    protected MongoTemplate mongoTemplate;

    @Autowired
    private RedisUtils redisTemplate;

    public GreenUser saveEntity(GreenUser user) {
        return mongoTemplate.insert(user);
    }
    /**
     * 修改积分
     * @return
     */
    public GreenUser modifyGreenIntegral(long id,long integral,boolean isRollBack,LocalDateTime tradeTime){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("UsableIntegral",integral);
        if(integral>0||(isRollBack&&integral<0)){
            update.inc("Integral",integral);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options, GreenUser.class);
        if(integral>0||(isRollBack&&integral<0)) {
            weeklyIntegralRecordRepository.updateIntegral(new WeeklyIntegralRecord(
                    user.getUserId(), user.getGroupId(), user.getNickName(), user.getAvatar(), integral,tradeTime,user.getCreateTime()));
        }
        return  user;
    }

//    /**
//     *
//     * @param userId
//     * @return
//     */
//    public GreenUser getGreenUserByUserId(long userId){
//        var where = Criteria.where("UserId").is(userId);
//       return mongoTemplate.findOne(new Query(where),GreenUser.class);
//    }

    /**
     *根据集团ID和用户id查询用户
     * @param userId
     * @return
     */
    public GreenUser getGreenUserByUserIdAndGroupId(long userId,long groupId){
        var where = Criteria.where("UserId").is(userId).and("GroupId").is(groupId).and(DBConsts.IS_DEL).ne(true);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where),GreenUser.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取用户异常");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 更新用户信息
     * @return
     */
    public GreenUser updateUserInfo(long id,String nickName,String avatar){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Avatar", avatar);
        update.set("NickName", nickName);
        update.set("UpdateUserInfoTime", LocalDateTime.now());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, GreenUser.class);
    }

    /**
     * 更新用户信息
     * @return
     */
    public GreenUser updateUserInfo(long id,String cardNo,String mobile,String mallName){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("CardNo", cardNo);
        update.set("Mobile", mobile);
        update.set("MallName", mallName);
        return mongoTemplate.findAndModify(new Query(where),update, GreenUser.class);
    }
    /**
     * 获取证书排名
     * @return
     */

    public long getCertificateRanking(long groupId,long certificateNum,LocalDateTime createTime,long userId){
        var where=Criteria.where("GroupId").is(groupId)
                .and("Certificate").gte(certificateNum).and("IsDel").ne(true);
        var query=new Query(where).with(Sort.by(Sort.Direction.DESC, "CreateTime"))
                .with(Sort.by(Sort.Direction.DESC, "UserId"));
        var count=mongoTemplate.count(query,GreenUser.class);
        var createTimeCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
                .and("Certificate").is(certificateNum)
                .and(DBConsts.CREATE_TIME).gt(createTime).and("IsDel").ne(true))
                .with(Sort.by(Sort.Direction.DESC, "UserId")),GreenUser.class);
        var userIdCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
                .and("Certificate").is(certificateNum)
                .and(DBConsts.CREATE_TIME).is(createTime).and("UserId")
                .gt(userId).and("IsDel").ne(true)),GreenUser.class);
        return count-createTimeCount-userIdCount;
    }

    /**
     * 获取总积分排名
     * @param groupId
     * @param integral
     * @param createTime
     * @param userId
     * @return
     */
    public String getIntegralRanking(long groupId,long integral,LocalDateTime createTime,long userId){
        var list=getIntegralDescLimit1000(groupId);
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
        //var where=Criteria.where("GroupId").is(groupId)
        //        .and("Integral").gte(integral).and("IsDel").ne(true);
        //var query=new Query(where).with(Sort.by(Sort.Direction.DESC, "CreateTime"))
        //        .with(Sort.by(Sort.Direction.DESC, "UserId"));
        //var count=mongoTemplate.count(query,GreenUser.class);
        //var createTimeCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
        //        .and("Integral").is(integral)
        //        .and(DBConsts.CREATE_TIME).gt(createTime).and("IsDel").ne(true))
        //        .with(Sort.by(Sort.Direction.DESC, "UserId")),GreenUser.class);
        //var userIdCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
        //        .and("Integral").is(integral)
        //        .and(DBConsts.CREATE_TIME).is(createTime).and("UserId")
        //        .gt(userId).and("IsDel").ne(true)),GreenUser.class);
        //return count-createTimeCount-userIdCount;
//        var count= getIntegralRankingAll(groupId,integral);
//        var userIdCount=0l;
//        if(integral>0){
//             userIdCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
//                    .and("Integral").is(integral)
//                    .and("UserId").gt(userId).and("IsDel").ne(true)),GreenUser.class);
//        }
//        return count-userIdCount;
    }

    /**
     * 积分排名前1000人
     * @return
     */
    public  List<GreenUser> getIntegralDescLimit1000(long groupId){
        var query=new Query();
        query.limit(1500);
        query.fields().include("UserId","Integral","GroupId");
        query.with(Sort.by(Sort.Direction.DESC, "Integral").and(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME)));
        var list= mongoTemplate.find(query,GreenUser.class);
        if(!CollectionUtils.isEmpty(list)){
            return list.stream().filter(x->x.getGroupId()!=null&&x.getGroupId().equals(groupId)).limit(999).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }
    //region 取获取总积分排名缓存数据
    private Long getIntegralRankingAll(long groupId,long integral){
        var cacheKey=String.format("XTDGreenIntegral:IntegralRanking_%s_%s",groupId,integral);
        Long  count=null;
        try {
            var cache = redisTemplate.get(cacheKey);
            if (cache != null) {
                count= Long.parseLong(cache.toString());
            }
        }catch (Exception ex){
        }
        if(count==null){
            var where=Criteria.where("GroupId").is(groupId)
                    .and("Integral").gt(integral).and("IsDel").ne(true);
            var query=new Query(where);
            count=mongoTemplate.count(query,GreenUser.class);
            redisTemplate.set(cacheKey, count,60 * 60L);
        }
        return count;
    }
    //endregion
    /**
     * 获取贡献积分排名
     * @param groupId
     * @param donateIntegral
     * @param createTime
     * @param userId
     * @return
     */
    public String getDonateIntegralRanking(long groupId,long donateIntegral,LocalDateTime createTime,long userId){
        var list=getDonateIntegralDescLimit1000(groupId);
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
        //var where=Criteria.where("GroupId").is(groupId)
        //        .and("DonateIntegral").gte(donateIntegral).and("IsDel").ne(true);
        //var query=new Query(where).with(Sort.by(Sort.Direction.DESC, "CreateTime"))
        //        .with(Sort.by(Sort.Direction.DESC, "UserId"));
        //var count=mongoTemplate.count(query,GreenUser.class);
        //var createTimeCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
        //        .and("DonateIntegral").is(donateIntegral)
        //        .and(DBConsts.CREATE_TIME).gt(createTime).and("IsDel").ne(true))
        //        .with(Sort.by(Sort.Direction.DESC, "UserId")),GreenUser.class);
        //var userIdCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
        //        .and("DonateIntegral").is(donateIntegral)
        //        .and(DBConsts.CREATE_TIME).is(createTime).and("UserId")
        //        .gt(userId).and("IsDel").ne(true)),GreenUser.class);
        //return count-createTimeCount-userIdCount;
//        var count= getDonateIntegralRankingAll(groupId,donateIntegral);
//        var userIdCount=0l;
//        if(donateIntegral>0){
//            userIdCount=mongoTemplate.count(new Query(Criteria.where("GroupId").is(groupId)
//                    .and("DonateIntegral").is(donateIntegral)
//                    .and("UserId").gt(userId).and("IsDel").ne(true)),GreenUser.class);
//        }
//        return count-userIdCount;
    }
    /**
     * 积分排名前1000人
     * @return
     */
    public  List<GreenUser> getDonateIntegralDescLimit1000(long groupId){
        var query=new Query();
        query.limit(1500);
        query.fields().include("UserId","DonateIntegral","GroupId");
        query.with(Sort.by(Sort.Direction.DESC, "DonateIntegral").and(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME)));
        var list= mongoTemplate.find(query,GreenUser.class);
        if(!CollectionUtils.isEmpty(list)){
            return list.stream().filter(x->x.getGroupId()!=null&&x.getGroupId().equals(groupId)).limit(999).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }
    //region 取获取贡献积分排名缓存数据
    private Long getDonateIntegralRankingAll(long groupId,long donateIntegral){
        var cacheKey=String.format("XTDGreenIntegral:DonateIntegralRanking_%s_%s",groupId,donateIntegral);
        Long  count=null;
        try {
            var cache = redisTemplate.get(cacheKey);
            if (cache != null) {
                count= Long.parseLong(cache.toString());
            }
        }catch (Exception ex){
        }
        if(count==null){
            var where=Criteria.where("GroupId").is(groupId)
                    .and("DonateIntegral").gt(donateIntegral).and("IsDel").ne(true);
            var query=new Query(where);
            count=mongoTemplate.count(query,GreenUser.class);
            redisTemplate.set(cacheKey, count,60 * 60L);
        }
        return count;
    }
    //endregion


    public Pager<UserRankingDto> getContributeRankingList(long groupId,String fieldName){
        var query=new Query(Criteria.where("DonateIntegral").gt(0));
        query.limit(1000);
        //query.fields().include("UserId","DonateIntegral","GroupId");
        query.with(Sort.by(Sort.Direction.DESC, fieldName).and(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME)));
        var list= mongoTemplate.find(query,GreenUser.class);
        if(!CollectionUtils.isEmpty(list)){
            list= list.stream().filter(x->x.getGroupId()!=null&&x.getGroupId().equals(groupId)).limit(50).collect(Collectors.toList());
        }else{
            list= new ArrayList<>();
        }
        var dto = ModelConverterUtil.toVos(list, UserRankingDto.class);
        return new Pager<>(1, 50, getJoinTotal(groupId), dto);
    }

    public Pager<UserRankingDto> getRankingListByField(long groupId,String fieldName){
        var query=new Query();
        query.limit(1500);
        //query.fields().include("UserId","DonateIntegral","GroupId");
        query.with(Sort.by(Sort.Direction.DESC, fieldName).and(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME)));
        var list= mongoTemplate.find(query,GreenUser.class);
        if(!CollectionUtils.isEmpty(list)){
            list= list.stream().filter(x->x.getGroupId()!=null&&x.getGroupId().equals(groupId)).limit(50).collect(Collectors.toList());
        }else{
            list= new ArrayList<>();
        }
        var dto = ModelConverterUtil.toVos(list, UserRankingDto.class);
        return new Pager<>(1, 50, getJoinTotal(groupId), dto);
    }
    /**
     * 获取排序字段
     * @return
     */
    public Pager<UserRankingDto> getGreenUserList(Query query, int pageIndex, int pageSize){
        long totalCount = mongoTemplate.count(query, GreenUser.class);
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        var list = mongoTemplate.find(query, GreenUser.class);
        var dto = ModelConverterUtil.toVos(list, UserRankingDto.class);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    /**
     * 分页获取哟防护信息
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<GreenUser> getGreenUserList(int pageIndex, int pageSize){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true);
        var query=new Query(where);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        return mongoTemplate.find(query, GreenUser.class);
    }

    /**
     * 获取该集团参与的总人数
     * @return
     */
    public long getUserTotalByGroupId(long groupId){
        var where=Criteria.where("GroupId").is(groupId).and("IsDel").ne(true);
        return mongoTemplate.count(new Query(where),GreenUser.class);
    }

    public  long getJoinTotal(long groupId){
        var cacheKey=String.format("XTDGreenIntegral:JoinTotal_%s",groupId);
        Long  joinTotal=null;
        try {
            var cache = redisTemplate.get(cacheKey);
            if (cache != null) {
                joinTotal= Long.parseLong(cache.toString());
            }
        }catch (Exception ex){
        }
        if(joinTotal==null){
            joinTotal= getUserTotalByGroupId(groupId);
            redisTemplate.set(cacheKey, joinTotal,24*60 * 60L);
        }
        return joinTotal;
    }

    /**
     * 变更贡献值
     * @param userId
     * @return
     */
    public boolean updateDonate(long userId,Long donateIntegral,Long certificate){
        var where = Criteria.where("UserId").is(userId);
        Update update = new Update();
        if(donateIntegral!=null&&donateIntegral>0){
            update.inc("DonateIntegral",donateIntegral);
        }
        if(certificate!=null&&certificate>0){
            update.inc("Certificate",certificate);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, GreenUser.class)!=null;
    }

    /**
     * 真删除数据
     * @return
     */
    public long deleteGreenUser(long id){
        var where=Criteria.where(DBConsts.ID).is(id);
        return mongoTemplate.remove(new Query(where),GreenUser.class).getDeletedCount();
    }
}

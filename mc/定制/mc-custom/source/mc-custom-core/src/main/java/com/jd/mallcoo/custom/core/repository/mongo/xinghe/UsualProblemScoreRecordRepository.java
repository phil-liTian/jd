package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.UsualProblemScoreRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-28
 */
@Repository
public class UsualProblemScoreRecordRepository extends BaseIDRepository<UsualProblemScoreRecord> {

    /**
     * 判断是否评论过
     * @param mallId
     * @param userId
     * @param problemId
     * @return
     */
    public boolean existsByCode(long mallId, long userId,long problemId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and("ProblemId").is(problemId);
        return mongoTemplate.exists(new Query(where), UsualProblemScoreRecord.class);
    }

    /**
     * 获取记录
     * @param mallId
     * @param userId
     * @param problemId
     * @return
     */
    public UsualProblemScoreRecord getRecord(long mallId, long userId,long problemId){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("UserId").is(userId).and("ProblemId").is(problemId);
            return mongoTemplate.findOne(new Query(where), UsualProblemScoreRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取用户异常");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 获取记录
     * @param mallId
     * @param userId
     * @param problemIds
     * @return
     */
    public List<UsualProblemScoreRecord> getRecords(long mallId, long userId, List<Long> problemIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and("ProblemId").in(problemIds);
        return mongoTemplate.find(new Query(where), UsualProblemScoreRecord.class);
    }

    /**
     * 更新数据
     * @param record
     * @return
     */
    public UsualProblemScoreRecord UpdateUsualProblemScoreRecord(UsualProblemScoreRecord record)
    {
        var where= Criteria.where(DBConsts.MAll_ID).is(record.getMallid())
                .and("UserId").is(record.getUserId()).and("ProblemId").is(record.getProblemId());
        Update update = new Update();
        update.set("CommentType",record.getCommentType());
        update.set("CardNo",record.getCardNo());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,UsualProblemScoreRecord.class);
    }
}

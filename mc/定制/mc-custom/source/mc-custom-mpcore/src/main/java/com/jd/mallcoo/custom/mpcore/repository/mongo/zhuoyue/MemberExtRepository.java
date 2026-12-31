package com.jd.mallcoo.custom.mpcore.repository.mongo.zhuoyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhuoyue.MemberExt;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2023-04-07
 */
@Repository
public class MemberExtRepository extends BaseRepository<MemberExt> {

    /**
     *根据集团ID和用户id查询用户
     * @param userId
     * @return
     */
    public MemberExt getMemberExtByUserId(long userId){
        var where = Criteria.where("UserId").is(userId);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where),MemberExt.class);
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
    public MemberExt updateExt(MemberExt ext){
        var where = Criteria.where(DBConsts.ID).is(ext.getId());
        Update update = new Update();
        update.set("Remarks", ext.getRemarks());
        update.set(DBConsts.UPDATE_TIME, ext.getUpdateTime());
        update.set(DBConsts.UPDATOR, ext.getUpdator());
        update.set(DBConsts.UPDATOR_ID,  ext.getUpdatorId());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, MemberExt.class);
    }
}

package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghe;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.UsualProblem;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
@Repository
public class UsualProblemRepository  extends BaseRepository<UsualProblem> {

    /**
     * 更新数据
     * @param usualProblem
     * @return
     */
    public UsualProblem update(UsualProblem usualProblem)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(usualProblem.getId());
        Update update = new Update();
        update.set("Question",usualProblem.getQuestion());
        update.set("Answer",usualProblem.getAnswer());
        update.set("Keywords",usualProblem.getKeywords());
        update.set(DBConsts.UPDATOR_ID,usualProblem.getUpdatorId());
        update.set(DBConsts.UPDATOR,usualProblem.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, UsualProblem.class);
    }

    /**
     * 更新状态
     * @param id
     * @param status
     * @return
     */
    public UsualProblem updateStatus(long id,int status){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("Status").ne(status);
        Update update = new Update();
        CMSUserDTO currUser=AuthContextUtil.getCurrentUser();
        update.set("Status",status);
        update.set(DBConsts.UPDATOR_ID,currUser.getId());
        update.set(DBConsts.UPDATOR,currUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, UsualProblem.class);
    }
}

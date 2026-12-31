package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationProject;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
@Repository
public class DonationProjectRepository  extends BaseRepository<DonationProject> {

    /**
     * 获取项目详情
     * @param id
     * @param mallId
     * @return
     */
    public DonationProject getProject(long id,long mallId)
    {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), DonationProject.class);
    }

    /**
     * 更新积分
     * @return
     */
    public DonationProject updateIntegral(long integral,long projectId){
        var where = Criteria.where(DBConsts.ID).is(projectId).and("IsDel").ne(true);
        Update update = new Update();
        update.inc("Integral",integral);
        update.inc("Number",1);
        return mongoTemplate.findAndModify(new  Query(where),update, DonationProject.class);
    }


}

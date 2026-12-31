package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.contract.request.xinghe.UsualProblemListRequest;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.UsualProblem;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
@Repository
public class UsualProblemRepository extends BaseRepository<UsualProblem>
{
    /**
     * 获取这个商场可用的问题id
     * @return
     */
    public List<UsualProblem> getUsualProblemId(UsualProblemListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1).and(DBConsts.IS_DEL).is(false);
        Query query=new Query(criteria);
        query.fields().include(DBConsts.ID,"Keywords","Question");
        var list=mongoTemplate.find(query,UsualProblem.class);
        if(CollectionUtils.isEmpty(list)){
            return  new ArrayList<>();
        }
        return   list;
    }
    /**
     * 获取问题列表
     * @return
     */
    public List<UsualProblem> getUsualProblemListByIds(List<Long> ids) {
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids);
        return mongoTemplate.find(new Query(criteria),UsualProblem.class);
    }

    /**
     * 更新数量
     * @return
     */
    public UsualProblem updateCommentCount(long id,Long resolvedCount,Long unresolvedCount){
        var where= Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(resolvedCount==null&&unresolvedCount==null){
            return null;
        }
        if(resolvedCount!=null){
            update.inc("ResolvedCount",resolvedCount);
        }
        if(unresolvedCount!=null){
            update.inc("UnresolvedCount",unresolvedCount);
        }
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update, UsualProblem.class);
    }
}

package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.mp.contract.request.community.SelectLabelRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityLabel;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
@Repository
public class CommunityLabelRepository  extends BaseRepository<CommunityLabel> {
    /**
     * 根据mallID获取商场标签
     * @param request
     * @return
     */
    public List<CommunityLabel> getLabelsByMallId(SelectLabelRequest request){
        var where= Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.IS_DEL).ne(true).and(DBConsts.STATUS).is(1);
        if(request.getType()!=null){
            where=where.and("Type").is(request.getType());
        }
        return  mongoTemplate.find(new Query(where), CommunityLabel.class);
    }

    /**
     * 根据id或者标签详情
     * @return
     */
    public  CommunityLabel getLabelById(long id){
        var where= Criteria.where(DBConsts.ID).is(id);
        return  mongoTemplate.findOne(new Query(where), CommunityLabel.class);
    }

    /**
     * 删除
     * @param mallId
     * @param id
     * @return
     */
    public CommunityLabel updateStatus(long mallId, long id,int status){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("Status", status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),status==0?"冻结":"解冻");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityLabel.class);
    }

    /**
     * 判断标签名称是否存在
     * @param mallId
     * @param name
     * @return
     */
    public boolean existsLabelName(long mallId,String name){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and("Name").is(name);
        return  mongoTemplate.exists(new Query(where) ,CommunityLabel.class);
    }
}

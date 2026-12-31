package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.mp.contract.request.community.SelectLabelRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityChannel;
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
 * @date 2022-12-01
 */
@Repository
public class CommunityChannelRepository extends BaseRepository<CommunityChannel> {
    /**
     * 更新标签
     *
     * @return
     */
    public CommunityChannel updateChannel(long id, String channelName,long rank) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Name", channelName);
        update.set("Rank", rank);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"编辑");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(criteria);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(query, update, options, CommunityChannel.class);
    }

    /**
     * 变更权重
     *
     * @param id
     * @param rank
     * @return
     */
    public CommunityChannel updateRank(long id, long rank) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Rank", rank);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"变更权重");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(criteria);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(query, update, options, CommunityChannel.class);
    }
    /**
     * 根据id获取频道信息
     * @return
     */
    public CommunityChannel getCommunityChannelById(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query,CommunityChannel.class);
    }


    /**
     * 变更装填
     * @return
     */
    public CommunityChannel updateStatus(long mallId, long id, int status){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("Status", status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),status==0?"停用":"恢复");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityChannel.class);
    }

    /**
     * 根据mallID获取商场标签
     * @param mallId
     * @return
     */
    public List<CommunityChannel> getChannelsByMallId(long  mallId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.STATUS).is(1);
        return  mongoTemplate.find(new Query(where), CommunityChannel.class);
    }
}

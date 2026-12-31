package com.jd.mallcoo.custom.mpcore.repository.mongo.zhuoyue;

import cn.hutool.core.collection.CollectionUtil;
import com.jd.mallcoo.custom.mp.contract.request.zhuoyue.UpdateSearchFoundStatusRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityTag;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhuoyue.SearchFound;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-02-13
 */
@Repository
public class SearchFoundRepository extends BaseRepository<SearchFound> {

    /**
     * 更新标签
     * @return
     */
    public SearchFound updateSearchFound(SearchFound searchFound){
        Criteria criteria = Criteria.where(DBConsts.ID).is(searchFound.getId()).and(DBConsts.MAll_ID).is(searchFound.getMallid());
        Update update = new Update();
        update.set("Content", searchFound.getContent());
        update.set("Remarks", searchFound.getRemarks());
        update.set("Rank", searchFound.getRank());
        update.set("SystemId", searchFound.getSystemId());
        update.set("SystemDesc", searchFound.getSystemDesc());
        update.set("Url", searchFound.getUrl());
        update.set(DBConsts.UPDATE_TIME,searchFound.getUpdateTime());
        update.set(DBConsts.UPDATOR,searchFound.getUpdator());
        update.set(DBConsts.UPDATOR_ID,searchFound.getUpdatorId());
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, SearchFound.class);
    }

    public void updateSearchFoundStatus(UpdateSearchFoundStatusRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if(!CollectionUtil.isEmpty(request.getIds())){
            criteria=criteria.and(DBConsts.ID).in(request.getIds());
        }else{
            criteria=criteria.and(DBConsts.ID).is(request.getId());
        }
        Update update = new Update();
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set("Status",request.getStatus());
        if(request.getStatus()==-1){
            update.set(DBConsts.IS_DEL,true);
        }
        mongoTemplate.updateMulti(new Query(criteria), update, SearchFound.class);
    }
}


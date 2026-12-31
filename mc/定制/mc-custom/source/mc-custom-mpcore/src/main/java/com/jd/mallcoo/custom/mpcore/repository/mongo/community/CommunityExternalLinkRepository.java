package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityExternalLink;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class CommunityExternalLinkRepository extends BaseRepository<CommunityExternalLink> {
    /**
     * 获取链接
     * @return
     */
      public CommunityExternalLink getExternalLink(long mallId,long id){
          try {
              mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
              var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                      .and(DBConsts.ID).is(id)
                      .and(DBConsts.IS_DEL).ne(true);
              return mongoTemplate.findOne(new Query(where), CommunityExternalLink.class);
          }catch (Exception ex)
          {
              throw new BizException(0,"操作失败");
          }finally {
              mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
          }
      }

    /**
     * 更新跳转链接
     * @return
     */
      public CommunityExternalLink updateExternalLink(CommunityExternalLink externalLink){
          CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
          Criteria criteria = Criteria.where(DBConsts.ID).is(externalLink.getId());
          Update update = new Update();
          update.set("ShopInfo", externalLink.getShopInfo());
          update.set("SystemId", externalLink.getSystemId());
          update.set("Thumbnail", externalLink.getThumbnail());
          update.set("Title", externalLink.getTitle());
          update.set("Type", externalLink.getType());
          update.set("Url", externalLink.getUrl());
          update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
          update.set(DBConsts.UPDATOR,currentUser.getName());
          update.set(DBConsts.UPDATOR_ID,currentUser.getId());
          Query query = new Query(criteria);
          FindAndModifyOptions options=new FindAndModifyOptions();
          options.returnNew(true);
          return  mongoTemplate.findAndModify(query, update, options, CommunityExternalLink.class);
      }

    /**
     *删除
     * @return
     */
      public CommunityExternalLink deleteExternalLinkStatus(long id){
          CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
          Criteria criteria = Criteria.where(DBConsts.ID).is(id);
          Update update = new Update();
          update.set("IsDel", true);
          update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
          update.set(DBConsts.UPDATOR,currentUser.getName());
          update.set(DBConsts.UPDATOR_ID,currentUser.getId());
          Query query = new Query(criteria);
          FindAndModifyOptions options=new FindAndModifyOptions();
          options.returnNew(true);
          return  mongoTemplate.findAndModify(query, update, options, CommunityExternalLink.class);
      }

    /**
     * 根据ids查询链接信息
     * @return
     */
    public List<CommunityExternalLink> getExternalLinkByIds(long mallId, List<Long> linkIds){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                //.and(DBConsts.IS_DEL).ne(true).and("Status").is(1)
                .and(DBConsts.ID).in(linkIds);
        var query=new Query(where);
        return mongoTemplate.find(query, CommunityExternalLink.class);
    }
}

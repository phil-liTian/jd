package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.request.community.AuditDraftCircleRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityDraftCircle;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class CommunityDraftCircleRepository extends BaseIDRepository<CommunityDraftCircle> {

    /**
     * 获取需要审核的塘
     * @param mallId
     * @param id
     * @return
     */
    public  CommunityDraftCircle getDraftCircle(long mallId,long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query, CommunityDraftCircle.class);
    }

    /**
     * 审核塘
     * @return
     */
    public CommunityDraftCircle updateDraftCircleStatus(AuditDraftCircleRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("AuditStatus", request.getStatus());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.push("Logs",
                new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"审核"));
        if(request.getStatus()==1){//通过
            if(request.getShopInfo()==null){
              throw new BizException(0,"请选择商户") ;
            }
            update.set("ShopInfo", ModelConverterUtil.toVo(request.getShopInfo(), ShopInfo.class));
            update.set("AuditInfo",  new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"审核通过"));
        }else if(request.getStatus()==-1){
            update.set("AuditInfo",  new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"审核不通过：".concat(request.getRemarks())));
            update.set("Remarks", request.getRemarks());
        }else if(request.getStatus()==-3)
        {
            update.set("AuditInfo",  new OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"驳回：".concat(request.getRemarks())));
            update.set("Remarks", request.getRemarks());
        }
        else{
            throw new BizException(0,"参数异常") ;
        }
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityDraftCircle.class);
    }
}

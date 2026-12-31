package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.BaseInviteNewActivityDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.InviteNewActivityListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewActivity;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
@Repository
public class InviteNewActivityRepository extends BaseRepository<InviteNewActivity> {
    /**
     * 获取配置
     * @return
     */
    public InviteNewActivity getActivity(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(criteria), InviteNewActivity.class);
    }

    /**
     * 分页获取记录
     * @param request
     * @return
     */
    public Pager<BaseInviteNewActivityDto> getActivityList(InviteNewActivityListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.IS_DEL).ne(true);
        Criteria cri=null;
        if(StringUtils.isNotEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria=criteria.and("Name").regex(pattern);
        }
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }else{
            criteria.and("Status").in(0,1);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, InviteNewActivity.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<InviteNewActivity> list = mongoTemplate.find(query, InviteNewActivity.class);
        var dto = ModelConverterUtil.toVos(list, BaseInviteNewActivityDto.class);
        return new Pager(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 更新状态
     * @return
     */
    public boolean updateStatus(int status,long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if(status==-1){
            update.set("IsDel",true);
        }
        update.set("Status",status);
        var result = mongoTemplate.findAndModify(new Query(criteria), update, InviteNewActivity.class);
        return result !=null;
    }

    /**
     * 更新活动
     * @param id
     * @param activity
     * @return
     */
    public InviteNewActivity updateActivity(long id,InviteNewActivity activity){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,activity.getUpdatorId());
        update.set(DBConsts.UPDATOR,activity.getUpdator());
        update.set(DBConsts.UPDATE_TIME, activity.getUpdateTime());
        update.set("Name", activity.getName());
        update.set("Background", activity.getBackground());
        update.set("MainPicture", activity.getMainPicture());
        update.set("Pictures", activity.getPictures());
        update.set("Rule", activity.getRule());
        update.set("ReceiveReward",activity.getReceiveReward());
        update.set("WriteOffReward",activity.getWriteOffReward());
        update.set("Rank",activity.getRank());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, InviteNewActivity.class);
    }
}

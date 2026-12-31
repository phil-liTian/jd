package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.GreenMemberQuestDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.GreenMemberQuestRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenMemberQuest;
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
 * @date 2022-09-05
 */
@Repository
public class GreenMemberQuestRepository extends BaseRepository<GreenMemberQuest> {
    /**
     * 分页获取数据
     * @param request
     * @return
     */
    public Pager<GreenMemberQuestDto> getGreenMemberQuestList(GreenMemberQuestRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").ne(true);
        var now= LocalDateTime.now();
        if(request.getPlanId()!=null){
            criteria.and("PlanId").is(request.getPlanId());
        }
        if(StringUtils.isNotEmpty(request.getPlanName())){
            Pattern pattern = Pattern.compile("^.*" + request.getPlanName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria=criteria.and("PlanName").regex(pattern);
        }
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, GreenMemberQuest.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<GreenMemberQuest> list = mongoTemplate.find(query, GreenMemberQuest.class);
        var dto = ModelConverterUtil.toVos(list, GreenMemberQuestDto.class);
        return new Pager<GreenMemberQuestDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     *根据code获取配置
     * @return
     */
    public GreenMemberQuest getRuleById(long Id, long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(Id);
        return mongoTemplate.findOne(new Query(criteria), GreenMemberQuest.class);
    }

    /**
     * 更新配置
     * @return
     */
    public boolean updateRule(GreenMemberQuest rule){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(rule.getMallid()).and(DBConsts.ID).is(rule.getId());
        Update update = new Update();
        update.set("PlanId",rule.getPlanId());
        update.set("PlanName",rule.getPlanName());
        update.set("HasRewardBonus",rule.isHasRewardBonus());
        update.set("RewardBonus",rule.getRewardBonus());
        update.set("HasRewardGreenBonus",rule.isHasRewardGreenBonus());
        update.set("RewardGreenBonus",rule.getRewardGreenBonus());
        update.set("HasCertificate",rule.isHasCertificate());
        update.set("Certificate",rule.getCertificate());
        update.set("RewardNumber",rule.getRewardNumber());
        update.set(DBConsts.UPDATOR_ID,rule.getUpdatorId());
        update.set(DBConsts.UPDATOR,rule.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        rule= mongoTemplate.findAndModify(new Query(where),update,options, GreenMemberQuest.class);
        if(rule!=null){
            return true;
        }
        return false;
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
        var result = mongoTemplate.findAndModify(new Query(criteria), update, GreenMemberQuest.class);
        return result !=null;
    }
}

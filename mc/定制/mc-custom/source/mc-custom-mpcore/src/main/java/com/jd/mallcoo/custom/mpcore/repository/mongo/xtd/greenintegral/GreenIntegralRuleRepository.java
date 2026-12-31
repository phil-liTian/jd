package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.GreenIntegralRuleDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.GreenIntegralRuleListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenIntegralRule;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Function;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Repository
public class GreenIntegralRuleRepository extends BaseRepository<GreenIntegralRule> {
    /**
     *根据code获取配置
     * @return
     */
    public GreenIntegralRule getRuleById(long Id,long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(Id);
        return mongoTemplate.findOne(new Query(criteria), GreenIntegralRule.class);
    }

    /**
     * 保存数据
     * @param rule
     * @return
     */
    public GreenIntegralRule saveRule(GreenIntegralRule rule){
        return  mongoTemplate.save(rule);
    }
    /**
     * 更新配置
     * @return
     */
    public boolean updateRule(GreenIntegralRule rule){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(rule.getMallid()).and(DBConsts.ID).is(rule.getId());
        Update update = new Update();
        update.set("RuleLevel",rule.getRuleLevel());
        update.set("RuleName",rule.getRuleName());
        update.set("EffectiveTime",rule.getEffectiveTime());
        update.set("Integral",rule.getIntegral());
        update.set("Shops",rule.getShops());
        update.set("CommercialTypes",rule.getCommercialTypes());
        update.set(DBConsts.UPDATOR_ID,rule.getUpdatorId());
        update.set(DBConsts.UPDATOR,rule.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        rule= mongoTemplate.findAndModify(new Query(where),update,options, GreenIntegralRule.class);
        if(rule!=null){
            return true;
        }
        return false;
    }

    public Pager<GreenIntegralRuleDto> getGreenIntegralRuleList(GreenIntegralRuleListRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").ne(true);
        var now=LocalDateTime.now();
        if(request.getRuleLevel()!=null){
            criteria.and("RuleLevel").is(request.getRuleLevel());
        }
        if(StringUtils.isNotEmpty(request.getRuleName())){
            Pattern pattern = Pattern.compile("^.*" + request.getRuleName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria=criteria.and("RuleName").regex(pattern);
        }
        if(request.getOneLevelCategory()!=null&&request.getTwoLevelCategory()!=null){
            criteria=criteria.and("CommercialTypes").elemMatch(
                    Criteria.where("ParentID").is(request.getOneLevelCategory()).and("ID").in(request.getTwoLevelCategory())
            );
        }
        else if(request.getTwoLevelCategory()!=null){
            criteria=criteria.and("CommercialTypes").elemMatch(Criteria.where("Id").is(request.getOneLevelCategory()));
        }
        if(request.getShopId()!=null){
            criteria=criteria.and("Shops").elemMatch(Criteria.where("Id").is(request.getShopId()));
        }
        if(request.getStatus()!=null){
            criteria=criteria.and("Status").is(request.getStatus());
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, GreenIntegralRule.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<GreenIntegralRule> list = mongoTemplate.find(query, GreenIntegralRule.class);
        var dto = ModelConverterUtil.toVos(list, GreenIntegralRuleDto.class);
        return new Pager<GreenIntegralRuleDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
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
        var result = mongoTemplate.findAndModify(new Query(criteria), update, GreenIntegralRule.class);
        return result !=null;
    }

    /**
     * 获取已经配置的业态
     * @param mallId
     * @return
     */
    public List<GreenIntegralRuleDto.CommercialItemInfo> getCommercialTypes(long mallId,Long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true).and("RuleLevel").is(2).and(DBConsts.ID).ne(id);
        List<GreenIntegralRule> list = mongoTemplate.find(new Query(criteria), GreenIntegralRule.class);
        var result=new ArrayList<GreenIntegralRuleDto.CommercialItemInfo>();
        if(!CollectionUtils.isEmpty(list)){
            for (var item:list) {
                List<GreenIntegralRuleDto.CommercialItemInfo> list_new = item.getCommercialTypes().stream().map(new Function<GreenIntegralRule.CommercialItemInfo, GreenIntegralRuleDto.CommercialItemInfo>() {
                    @Override
                    public GreenIntegralRuleDto.CommercialItemInfo apply(GreenIntegralRule.CommercialItemInfo entity) {
                        GreenIntegralRuleDto.CommercialItemInfo map = new GreenIntegralRuleDto.CommercialItemInfo();
                        map.setId(entity.getId());
                        map.setName(entity.getName());
                        map.setParentId(entity.getParentId());
                        map.setParentName(entity.getParentName());
                        return map;
                    }
                }).collect(Collectors.toList());
                result.addAll(list_new);
            }
        }
        return result;
    }

    /**
     * 获取已经配置的业态
     * @param mallId
     * @return
     */
    public List<GreenIntegralRuleDto.ShopItemInfo> getShops(long mallId,Long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true).and("RuleLevel").is(3).and(DBConsts.ID).ne(id);;
        List<GreenIntegralRule> list = mongoTemplate.find(new Query(criteria), GreenIntegralRule.class);
        var result=new ArrayList<GreenIntegralRuleDto.ShopItemInfo>();
        if(!CollectionUtils.isEmpty(list)){
            for (var item:list) {
                List<GreenIntegralRuleDto.ShopItemInfo> list_new = item.getShops().stream().map(new Function<GreenIntegralRule.ShopItemInfo, GreenIntegralRuleDto.ShopItemInfo>() {
                    @Override
                    public GreenIntegralRuleDto.ShopItemInfo apply(GreenIntegralRule.ShopItemInfo entity) {
                        GreenIntegralRuleDto.ShopItemInfo map = new GreenIntegralRuleDto.ShopItemInfo();
                        map.setId(entity.getId());
                        map.setName(entity.getName());
                        return map;
                    }
                }).collect(Collectors.toList());
                result.addAll(list_new);
            }
        }
        return result;
    }
}

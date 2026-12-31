package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.GreenUserDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.GreenUserPageRequest;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenUser;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-08-23
 */
@Repository
public class GreenUserRepository {
    @Autowired
    protected MongoTemplate mongoTemplate;
    /**
     *根据集团ID和用户id查询用户
     * @param userId
     * @return
     */
    public GreenUser getGreenUserByUserIdAndGroupId(long userId, long groupId){
        var where = Criteria.where("UserId").is(userId).and("GroupId").is(groupId).and(DBConsts.IS_DEL).ne(true);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where),GreenUser.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取用户异常");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }


    public Pager<GreenUserDto> getPage(GreenUserPageRequest request,long groupId){
        Criteria criteria = Criteria.where("GroupId").is(groupId);
        List<Criteria> criteriaList=new ArrayList<>();
        if (!StringUtils.isEmpty(request.getCardNo())) {
            criteriaList.add(Criteria.where("CardNo").is(request.getCardNo()));
        }
        if (!StringUtils.isEmpty(request.getMobile())) {
            criteriaList.add(Criteria.where("Mobile").is(request.getMobile()));
        }
        if (request.getBindMallId() != null) {
            criteriaList.add(Criteria.where("MallId").is(request.getBindMallId()));
        }
        Criteria cri =null;
        if (request.getTimeStart() != null) {
            cri=Criteria.where("CreateTime").gte(request.getTimeStart());
        }
        if (request.getTimeEnd() != null) {
            if(cri==null){
                cri=Criteria.where("CreateTime").lt(request.getTimeEnd());
            }else{
                cri.lt(request.getTimeEnd());
            }
        }
        if(cri!=null){
            criteriaList.add(cri);
        }
        if(!CollectionUtils.isEmpty(criteriaList))
        {
            criteria=criteria.andOperator(criteriaList);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query,GreenUser.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var list = mongoTemplate.find(query, GreenUser.class);
        List<GreenUserDto> dto=new ArrayList<>();
        dto = ModelConverterUtil.toVos(list, GreenUserDto.class);
        return new Pager<>(request.getPageIndex(),  request.getPageSize(), totalCount, dto);
    }


}

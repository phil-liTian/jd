package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.MallGroup;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 15:23
 */
@Component
public class MallGroupDao {

    private static final String ID = "_id";
    private static final String NAME = "Name";
    private static final String LOGO = "Logo";
    private static final String MALL = "Mall";
    private static final String GROUP_ID = "GroupID";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    @Autowired
    private MallDao mallDao;

    /**
     * 查询一个集团
     *
     * @param mallGroupId 商场集团id
     */
    public MallGroup getMallGroup(long mallGroupId) {
        Query query = new Query(Criteria.where(ID).is(mallGroupId));
        return mongoTemplate.findOne(query, MallGroup.class);
    }

    //region 集团模糊查询 【searchMallGroup】

    /**
     * 集团模糊查询
     *
     * @param key                 查询字符
     * @param currentMallGroupIDs 集团权限集合，为空代表不限制权限
     * @param pageIndex           页索引，从0开始
     * @param pageSize            页大小
     * @author xyy
     * @date 2020-08-28
     */
    public Pager<MallGroup> searchMallGroup(String key, List<Long> currentMallGroupIDs, int pageIndex, int pageSize) {
        List<MallGroup> mallList = new ArrayList<>();
        long totalCount = 0;
        Criteria criteria = new Criteria();
        // 忽略大小写全匹配集团ID，模糊匹配集团名称
        if (key != null && !key.isBlank()) {
            Pattern pattern = Pattern.compile("^.*" + key + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where(NAME).regex(pattern),
                    Criteria.where(ID).is(key)
            );
        }
        //所属集团，用于用户集团权限过滤
        if (currentMallGroupIDs != null && !currentMallGroupIDs.isEmpty()) {
            criteria.andOperator(Criteria.where(ID).in(currentMallGroupIDs));
        }
        Query query = new Query(criteria);
        totalCount = mongoTemplate.count(query, MallGroup.class);
        if (totalCount > 0) {
            query.fields().include(ID);
            query.fields().include(NAME);
            query.fields().include(LOGO);
            query.limit(pageSize).skip((pageIndex - 1) * pageSize);
            mallList = mongoTemplate.find(query, MallGroup.class);
        }
        return new Pager<>(pageIndex, pageSize, totalCount, mallList);
    }
    //endregion

    /**
     * 根据集团ID查询集团
     *
     */
    public List<MallGroup> getMallGroupListByIds(List<Long> ids) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.DELETED.getCode());
        if (ids != null && ids.size() > 0) {
            criteria = criteria.and(ID).in(ids);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, MallGroup.class);
    }

    /**
     * 查询所有集团
     *
     */
    public List<MallGroup> getAllMallGroup() {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.DELETED.getCode());
        Query query = new Query(criteria);
        return mongoTemplate.find(query, MallGroup.class);
    }

    //TODO
    /**
     * 查询非删除的非单商场集团集合
     *
     * @param ids
     * @return
     */
//    public List<MallGroup> getMultiMallGroupListByIds(List<Long> ids) {
//        Criteria criteria = Criteria.where("Status").ne(StatusEnum.DELETED.getCode());
//        if (ids != null && ids.size() > 0) {
//            criteria = criteria.and(ID).in(ids);
//        }
//        LookupOperation mallLookupOperation = LookupOperation.newLookup().
//                from(MALL).
//                localField(GROUP_ID).
//                foreignField(ID).
//                as("b");
//        List<AggregationOperation> operations = new ArrayList<>();
//       // operations.add(Aggregation.group(MALL + "." + GROUP_ID).count().as("GroupCount"));
////                .first(MALL + "." + GROUP_ID).as(MALL + "." + GROUP_ID)
////                .first(ID).as(ID)
////                .first(NAME).as(NAME));
//        criteria = criteria.and("b.GroupID").is(5);
//        operations.add(mallLookupOperation);
//        operations.add(Aggregation.match(criteria));
//        operations.add(Aggregation.project(ID, NAME));
//        Aggregation aggregation = Aggregation.newAggregation(operations);
//        List<MallGroup> groups = mongoTemplate.aggregate(aggregation, "MallGroup", MallGroup.class).getMappedResults();
//        return groups;
//    }

    /**
     * 查询非删除的非单商场集团集合
     *
     * @param ids
     * @return
     */
    public List<MallGroup> getMultiMallGroupListByIds(List<Long> ids) {
        List<Long> groupIds = mallDao.queryMallGroupIds(false);
        if (groupIds != null && groupIds.size() > 0) {
            if (ids != null && ids.size() > 0) {
                groupIds.retainAll(ids);
                if (groupIds == null || groupIds.size() == 0) {
                    return null;
                }
            }
            return getMallGroupListByIds(groupIds);
        }
        return null;
    }
}

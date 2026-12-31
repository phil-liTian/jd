package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mall.pojo.Todo;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * @author damon
 * @date 2020-08-17
 */
@Component
public class MallDao {

    private static final String _id = "_id";
    private static final String ID = "_id";
    private static final String GROUP_ID = "GroupID";
    private static final String SUB_GROUP_ID = "SubGroupID";
    private static final String NAME = "Name";
    private static final String LOGO = "Logo";
    private static final String CITY = "City";
    private static final String STATUS = "Status";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    /**
     * 查询所有商场
     */
    public List<Mall> getAllMallList() {

        Query query = new Query(Criteria.where("Status").ne(StatusEnum.DELETED.getCode()));
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(LOGO);
        query.fields().include(GROUP_ID);
        query.fields().include(CITY);
        query.with(Sort.by(Sort.Direction.ASC, _id));
        return mongoTemplate.find(query, Mall.class);
    }


    /**
     * 根据id列表查询商场集合
     *
     * @param ids
     * @return
     */
    public List<Mall> getMallListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(_id).in(ids).and("Status").ne(StatusEnum.DELETED.getCode()));
        return mongoTemplate.find(query, Mall.class);
    }

    /**
     * 根据id列表查询商场集合
     *
     * @param ids
     * @return
     */
    public List<Mall> getMallSimpleListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(_id).in(ids).and("Status").ne(StatusEnum.DELETED.getCode()));
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(LOGO);
        query.fields().include(GROUP_ID);
        query.fields().include(CITY);
        query.with(Sort.by(Sort.Direction.ASC, _id));
        return mongoTemplate.find(query, Mall.class);
    }

    /**
     * 根据id列表查询商场集合[含删除的]
     *
     * @param ids
     * @return
     */
    public List<Mall> getMallListByIdsAllStatus(List<Long> ids) {
        Query query = new Query(Criteria.where(_id).in(ids));
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(GROUP_ID);
        return mongoTemplate.find(query, Mall.class);
    }

    /**
     * 根据id列表查询商场集合[含删除的]
     */
    public List<Mall> getNormalMallListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(_id).in(ids).and(STATUS).is(StatusEnum.NORMAL.getCode()));
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(GROUP_ID);
        return mongoTemplate.find(query, Mall.class);
    }

    /**
     * 查询商场集合
     *
     * @param mallIds     商场id集合
     * @param groupIds    集团id集合
     * @param subGroupIds 子集团id集合
     * @return
     */
    public List<Mall> listMalls(List<Long> mallIds, List<Long> groupIds, List<Long> subGroupIds) {
        Query query = new Query();

        if (!CollectionUtils.isEmpty(mallIds)) {
            query.addCriteria(Criteria.where(ID).in(mallIds));
        }
        if (!CollectionUtils.isEmpty(groupIds)) {
            query.addCriteria(Criteria.where(GROUP_ID).in(groupIds)
                    .andOperator(Criteria.where(GROUP_ID).ne(null)));
        }
        if (!CollectionUtils.isEmpty(subGroupIds)) {
            query.addCriteria(Criteria.where(SUB_GROUP_ID).in(subGroupIds)
                    .andOperator(Criteria.where(SUB_GROUP_ID).ne(null)));
        }

        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(LOGO);
        query.fields().include(GROUP_ID);
        query.fields().include(SUB_GROUP_ID);
        query.fields().include(STATUS);

        List<Mall> malls = mongoTemplate.find(query, Mall.class);

        return malls;
    }

    /**
     * 查询单商场集合
     *
     * @param mallIds 商场id集合
     */
    public List<Mall> querySingleMall(List<Long> singleGroupIds, List<Long> mallIds) {

        Criteria cert = Criteria.where(STATUS).in(StatusEnum.NORMAL.getCode(), StatusEnum.FREEZED.getCode());
        cert.and(GROUP_ID).in(singleGroupIds);
        if (!CollectionUtils.isEmpty(mallIds)) {
            cert.and(ID).in(mallIds);
        }
        var query = new Query(cert);
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(CITY);
        query.fields().include(GROUP_ID);
        return mongoTemplate.find(query, Mall.class);
    }

    /**
     * 查询商场信息
     *
     * @param mallId 商场id
     * @return
     */
    public Mall getMall(long mallId) {
        Query query = new Query(Criteria.where(ID).is(mallId));
        return mongoTemplate.findOne(query, Mall.class);
    }

    //region 商场模糊查询【searchMall】

    /**
     * 商场模糊查询
     *
     * @param key            查询字符
     * @param mallGroupIDs   所属集团查询
     * @param currentMallIDs 当前用户商场权限集合，为空则不限制权限
     * @param pageIndex      页索引，从0开始
     * @param pageSize       页大小
     * @author xyy
     * @date 2020-08-28
     */
    public Pager<Mall> searchMall(String key, List<Long> mallGroupIDs, List<Long> currentMallIDs, int pageIndex, int pageSize) {
        List<Mall> mallList = new ArrayList<Mall>();
        long totalCount = 0;
        Criteria criteria = new Criteria();
        // 忽略大小写全匹配商场ID，模糊匹配商场名称
        if (key != null && !key.isBlank()) {
            Pattern pattern = Pattern.compile("^.*" + key + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where(NAME).regex(pattern),
                    Criteria.where(ID).is(key)
            );
        }
        //限制集团的查询
        if (mallGroupIDs != null && !mallGroupIDs.isEmpty()) {
            criteria.and(GROUP_ID).in(mallGroupIDs);
        }
        //所属商场，用于用户商场权限过滤
        if (currentMallIDs != null && !currentMallIDs.isEmpty()) {
            criteria.and(ID).in(currentMallIDs);
        }
        Query query = new Query(criteria);
        totalCount = mongoTemplate.count(query, Mall.class);
        if (totalCount > 0) {
            query.fields().include(ID);
            query.fields().include(NAME);
            query.fields().include(LOGO);
            query.limit(pageSize).skip((pageIndex - 1) * pageSize);
            mallList = mongoTemplate.find(query, Mall.class);
        }
        return new Pager<>(pageIndex, pageSize, totalCount, mallList);
    }

    //endregion

    public List<Todo> getMallTodoList() {
        Criteria criteria = Criteria.where("Status").is(1);
        return mongoTemplate.find(new Query(criteria), Todo.class);
    }

    public List<Mall> getListByUpdateTime(LocalDateTime startTime) {

        Query query;
        if (startTime == null) {
            query = new Query();
        } else {
            query = new Query(Criteria.where("UpdateTime").gte(startTime));
        }
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(GROUP_ID);
        query.fields().include(STATUS);
        query.with(Sort.by(Sort.Direction.ASC, _id));
        return mongoTemplate.find(query, Mall.class);
    }


    public List<Mall> getAllByGroupID(Long groupId) {

        Query query = new Query(Criteria.where(GROUP_ID).is(groupId));
        ;
        query.fields().include(ID);
        query.fields().include(NAME);
        query.fields().include(GROUP_ID);
        query.fields().include(STATUS);
        query.with(Sort.by(Sort.Direction.ASC, _id));
        return mongoTemplate.find(query, Mall.class);
    }
}

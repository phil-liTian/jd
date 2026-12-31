package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.common.enums.GoodsLimitType;
import com.jd.mallcoo.tuan.mp.contract.request.GetTuanListRequest;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanActivity;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.mongodb.client.result.UpdateResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.ObjectUtils;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class TuanActivityRepository extends TuanBaseRepository<TuanActivity, Long> {


    public Pager<TuanActivity> getPage(long mallID, String name, Integer type, Integer limitType, int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where(MallId).is(mallID);
        criteria.and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (!StringUtils.isEmpty(name)) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }
        if (type != null && type > 0) {
            criteria.and("Type").is(type);
        }
        if (limitType != null && limitType > 0) {
            criteria.and("GoodsLimitType").is(limitType);
        }
        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0) {
            return new Pager<>(pageIndex, pageSize, count, Collections.emptyList());
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        List<TuanActivity> list = getList(query);
        return new Pager<>(pageIndex, pageSize, count, list);
    }

    public boolean changeStatus(long id, Integer status, long uid, String uName) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update(Status, status)
                .set(UpdatorID, uid)
                .set(Updator, uName)
                .set(UpdateTime, LocalDateTime.now());
        UpdateResult updateResult = updateOne(Query.query(criteria), update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateActivityVersion(long id) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = new Update().inc("Version", 1);
        Query query = new Query(criteria);
        UpdateResult updateResult = updateOne(query, update);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 检查是否存在相同的活动标签名称
     *
     * @param mallID     商城ID
     * @param tagName    标签名称
     * @param activityId 活动ID，默认为0
     * @return 是否存在相同标签名称
     */
    public boolean isExistSameActivityTagName(long mallID, String tagName, long activityId) {
        Criteria criteria = Criteria.where("MallId").is(mallID)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("TagName").is(tagName);

        if (activityId > 0) {
            criteria = criteria.and(ID).ne(activityId);
        }

        Query query = new Query(criteria);
        return get(query) != null;
    }

}

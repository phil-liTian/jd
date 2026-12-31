package com.jd.mallcoo.tuan.task.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.CommonEnum;
import com.jd.mallcoo.tuan.common.enums.GroupStatus;
import com.jd.mallcoo.tuan.pojo.mongo.GroupFound;
import com.jd.mallcoo.tuan.service.contract.dto.GroupOrderQueryModel;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.domain.Sort.Direction;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class GroupFoundRepository extends TuanBaseRepository<GroupFound, Long> {

    public GroupFound getGroupFound(long mallId, long tuanId, long groupId) {
        if (mallId < 0 || tuanId <= 0) {
            return null;
        }
        Criteria criteria = Criteria.where(ID).is(groupId)
                .and("MallId").is(mallId)
                .and("TuanId").is(tuanId);
        Query query = new Query(criteria);
        return get(query);
    }

    /**
     * 同步更改拼团结果
     */
    public void updateGroupResult(GroupFound group) {
        Criteria criteria = Criteria.where(ID).is(group.getId())
                .and("MallId").is(group.getMallId())
                .and("TuanId").is(group.getTuanId());

        Query query = new Query(criteria);

        Update update;
        if (group.getGroupStatus() == GroupStatus.SpellSuccess.getCode()) {
            update = new Update()
                    .set("GroupStatus", group.getGroupStatus())
                    .set("FormSuccessTime", group.getFormSuccessTime())
                    .set("FoundGroupWay", group.getFoundGroupWay());
        } else {
            update = new Update()
                    .set("GroupStatus", group.getGroupStatus())
                    .set("FormFailedTime", group.getFormFailedTime());
        }
        updateOne(query, update);
    }

    /**
     * 更改拼团开团信息
     *
     * @param group 团购信息
     */
    public void updateOpenGroupInfo(GroupFound group) {
        Criteria criteria = Criteria.where(ID).is(group.getId())
                .and("MallId").is(group.getMallId())
                .and("TuanId").is(group.getTuanId());

        Query query = new Query(criteria);

        Update update = new Update()
                .set("GroupStatus", group.getGroupStatus())
                .set("OpenGroupTime", group.getOpenGroupTime())
                .set("ExpireTime", group.getExpireTime());

        updateOne(query, update);
    }

    /**
     * 回滚参团人数
     *
     * @param groupId 团ID
     */
    public void deductOfferedNumber(Long groupId) {
        if (groupId < 0)
            return;

        Criteria criteria = Criteria.where(ID).is(groupId);
        Query query = new Query(criteria);

        Update update = new Update().inc("OfferedNumber", -1);

        updateOne(query, update);
    }

    public List<GroupFound> getGroupOrderList(GroupOrderQueryModel request, int page, int limit) {
        Criteria criteria = Criteria.where("MallId").is(request.getMallId());

        if (StringUtils.isNotEmpty(request.getBeginTime())) {
            LocalDateTime beginDateTime = LocalDateTime.parse(request.getBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("FormSuccessTime").gte(beginDateTime);
        }

        if (StringUtils.isNotEmpty(request.getEndTime())) {
            LocalDateTime endDateTime = LocalDateTime.parse(request.getEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("FormSuccessTime").lte(endDateTime);
        }

        if (StringUtils.isNotEmpty(request.getOpenBeginTime())) {
            LocalDateTime openBeginDateTime = LocalDateTime.parse(request.getOpenBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OpenGroupTime").gte(openBeginDateTime);
        }

        if (StringUtils.isNotEmpty(request.getOpenEndTime())) {
            LocalDateTime openEndDateTime = LocalDateTime.parse(request.getOpenEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OpenGroupTime").lte(openEndDateTime);
        }

        if (StringUtils.isNotEmpty(request.getKeyword())) {
            Pattern pattern = Pattern.compile(Pattern.quote(request.getKeyword()), Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("TuanName").regex(pattern);
        }

        if (StringUtils.isNotEmpty(request.getId())) {
            criteria = criteria.and(ID).is(Long.parseLong(request.getId()));
        }

        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria = criteria.and("Mobile").is(request.getMobile());
        }

        if (request.getFoundGroupWay() != null && request.getFoundGroupWay() > 0) {
            criteria = criteria.and("FoundGroupWay").is(request.getFoundGroupWay());
        }

        if (request.getMasterPriceType() != null && request.getMasterPriceType() > 0) {
            criteria = criteria.and("HasMasterPriceType").is(request.getMasterPriceType());
        }

        if (request.getGroupStatus() != null && request.getGroupStatus() > 0) {
            GroupStatus gs = CommonEnum.getEnum(request.getGroupStatus(), GroupStatus.class);
            switch (gs) {
                case SpellSuccess:
                    criteria = criteria.and("GroupStatus").is(GroupStatus.SpellSuccess.getCode());
                    break;
                case SpellFailed:
                    criteria = criteria.and("GroupStatus").is(GroupStatus.SpellFailed.getCode());
                    break;
                case Spelling:
                    criteria = criteria.and("GroupStatus").in(GroupStatus.Spelling.getCode(), GroupStatus.WaitOpen.getCode());
                    break;
                default:
                    break;
            }
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Direction.ASC, ID));
        query.skip((long) (page - 1) * limit).limit(limit);
        return getList(query);
    }
}

package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.CommonEnum;
import com.jd.mallcoo.tuan.common.enums.GroupStatus;
import com.jd.mallcoo.tuan.mp.contract.request.GetGroupOrderListRequest;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.GroupFound;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Collections;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class GroupFoundRepository extends TuanBaseRepository<GroupFound, Long> {

    public List<GroupFound> getSpellingGroups(long mallID, long tuanId) {
        Criteria criteria = Criteria.where(MallId).is(mallID).and("TuanId").is(tuanId)
                .orOperator(
                        Criteria.where("GroupStatus").is(GroupStatus.Spelling.getCode()),
                        Criteria.where("GroupStatus").is(GroupStatus.WaitOpen.getCode()).and("CreateTime").gt(LocalDateTime.now().minusMinutes(15))
                );
        Query query = new Query(criteria);
        return getList(query);
    }

    public Pager<GroupFound> getGroupOrderList(GetGroupOrderListRequest request) {
        Criteria criteria = Criteria.where("MallId").is(request.getMallID());

        if (StringUtils.isNotEmpty(request.getBeginTime())) {
            LocalDateTime beginDateTime = LocalDateTime.parse(request.getBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            LocalDateTime endDateTime = LocalDateTime.parse(request.getEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("FormSuccessTime").gte(beginDateTime).lte(endDateTime);
        }

        if (StringUtils.isNotEmpty(request.getOpenBeginTime())) {
            LocalDateTime openBeginDateTime = LocalDateTime.parse(request.getOpenBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            LocalDateTime openEndDateTime = LocalDateTime.parse(request.getOpenEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OpenGroupTime").gte(openBeginDateTime).lte(openEndDateTime);
        }

       /* if (StringUtils.isNotEmpty(request.getOpenEndTime())) {
            LocalDateTime openEndDateTime = LocalDateTime.parse(request.getOpenEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OpenGroupTime").lte(openEndDateTime);
        }*/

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
        long count = count(query);
        if (count <= 0) {
            return new Pager<>(request.getPageIndex(), request.getPageSize(), count, Collections.emptyList());
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (request.getPageIndex() - 1) * request.getPageSize()).limit(request.getPageSize());
        List<GroupFound> list = getList(query);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), count, list);
    }
}

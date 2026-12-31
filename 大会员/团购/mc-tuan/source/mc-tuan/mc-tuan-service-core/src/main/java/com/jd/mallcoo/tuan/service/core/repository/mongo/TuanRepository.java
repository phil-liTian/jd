package com.jd.mallcoo.tuan.service.core.repository.mongo;


import com.jd.mallcoo.tuan.service.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class TuanRepository extends TuanBaseRepository<TuanOffer, Long> {

    /**
     * 根据条件查询团购数据
     *
     * @param mallID     商场ID
     * @param shopIdList 商户ID列表
     * @param sortType   排序类型
     * @param pageIndex  页码
     * @param pageSize   页大小
     * @return 团购数据和总数
     */
    public Pager<TuanOffer> getMarketList(long mallID, List<Long> shopIdList, int sortType, int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where("MallId").is(mallID)
                .and("IsNotShow").is(false)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and("IsUseScope").is(true)
                .and("IsOpenScope").is(true)
                .and("EndTime").gt(LocalDateTime.now())
                .and("ShowEndTime").gt(LocalDateTime.now())
                .and("ShowBeginTime").lt(LocalDateTime.now());

        if (shopIdList != null && !shopIdList.isEmpty()) {
            criteria = criteria.and("ScopeType").is(2)
                    .and("ShopIDList").in(shopIdList);
        }

        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0) {
            return new Pager<>(pageIndex, pageSize, count, Collections.emptyList());
        }

        Sort sort = Sort.by(Sort.Direction.DESC, "Weight")
                .and(Sort.by(Sort.Direction.DESC, UpdateTime))
                .and(Sort.by(Sort.Direction.DESC, ID));

        query.with(sort);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        List<TuanOffer> list = getList(query);
        return new Pager<>(pageIndex, pageSize, count, list);
    }

    /**
     * 根据条件查询团购数据
     *
     * @param mallID    商场ID
     * @param name      名称
     * @param type      类型
     * @param pageIndex 页码
     * @param pageSize  页大小
     * @return 团购数据和总数
     */
    public Pager<TuanOffer> getRecommendList(long mallID, String name, int type, int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where("MallId").is(mallID)
                .and("IsNotShow").is(false)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and("IsUseScope").is(true)
                .and("IsOpenScope").is(true)
                .and("EndTime").gt(LocalDateTime.now())
                .and("ShowEndTime").gt(LocalDateTime.now())
                .and("ShowBeginTime").lt(LocalDateTime.now());

        if (!StringUtils.isEmpty(name)) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        criteria = criteria.and("Type").is(type);

        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0) {
            return new Pager<>(pageIndex, pageSize, count, Collections.emptyList());
        }

        Sort sort = Sort.by(Sort.Direction.DESC, "Weight")
                .and(Sort.by(Sort.Direction.DESC, "UpdateTime"))
                .and(Sort.by(Sort.Direction.DESC, ID));

        query.with(sort);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        List<TuanOffer> list = getList(query);
        return new Pager<>(pageIndex, pageSize, count, list);
    }

    public Pager<TuanOffer> getTuan(List<Long> mallIDList, Long categoryID, String tuanName, boolean paging, Integer pageIndex, Integer pageSize, String tuanType, Boolean ShowLimit, Integer tuanSort, Boolean showHide) {
        Criteria criteria = new Criteria();

        if (mallIDList != null && !mallIDList.isEmpty()) {
            criteria = criteria.and(MallId).in(mallIDList);
        }

        criteria = criteria.and(Status).is(BizStatusEnum.NORMAL.getCode()).and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode());

        if (categoryID != null && categoryID != 0) {
            criteria = criteria.and("CategoryId").is(categoryID);
        }

        if (tuanName != null && !tuanName.trim().isEmpty()) {
            criteria = criteria.and("Name").regex(tuanName);
        }

        if (tuanType != null) {
            List<Integer> tuanTypesList = new ArrayList<>();
            try {
                char[] tuanTypes = tuanType.toCharArray();
                for (char c : tuanTypes) {
                    tuanTypesList.add(Integer.parseInt(String.valueOf(c)));
                }
            } catch (Exception ignored) {
            }
            criteria = criteria.and("Type").in(tuanTypesList);
        }

        if (ShowLimit != null && ShowLimit) {
            LocalDateTime now = LocalDateTime.now();
            criteria = criteria.and("ShowBeginTime").lte(now).and("ShowEndTime").gte(now);
        }

        // 过滤隐藏团购
        if (showHide == null || !showHide) {
            criteria = criteria.and("IsNotShow").is(false);
        }

        Query query = new Query(criteria);

        long count = count(query);
        if (count <= 0) {
            return new Pager<>(pageIndex, pageSize, count, Collections.emptyList());
        }

        // 整理不同的查询条件
        Sort sort = null;
        if (tuanSort != null && tuanSort > 0) {
            sort = switch (CommonEnum.getEnum(tuanSort, TuanSort.class)) {
                case Newest -> Sort.by(Sort.Direction.DESC, "CreateTime").and(Sort.by(Sort.Direction.DESC, ID));
                case oldest -> Sort.by(Sort.Direction.ASC, "CreateTime").and(Sort.by(Sort.Direction.DESC, ID));
                case PriceDown -> Sort.by(Sort.Direction.DESC, "Price").and(Sort.by(Sort.Direction.DESC, ID));
                case PriceUp -> Sort.by(Sort.Direction.ASC, "Price").and(Sort.by(Sort.Direction.DESC, ID));
                default -> Sort.by(Sort.Direction.DESC, "Weight").and(Sort.by(Sort.Direction.DESC, ID));
            };
        } else {
            sort = Sort.by(Sort.Direction.DESC, "Weight").and(Sort.by(Sort.Direction.DESC, ID));
        }

        query.with(sort);

        List<TuanOffer> result;

        if (paging) {
            query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        }
        result = getList(query);

        return new Pager<>(pageIndex, pageSize, count, result);
    }


    /**
     * 判断是否存在促销活动
     *
     * @param mallID     商场ID
     * @param shopIdList 商户集合
     * @return 是否存在促销活动
     */
    public boolean getIsHasMarket(long mallID, List<Long> shopIdList) {
        Criteria criteria = Criteria.where("MallId").is(mallID)
                .and("IsNotShow").is(false)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and("IsUseScope").is(true)
                .and("IsOpenScope").is(true)
                .and("EndTime").gt(LocalDateTime.now())
                .and("ShowEndTime").gt(LocalDateTime.now())
                .and("ShowBeginTime").lt(LocalDateTime.now());

        if (shopIdList != null && !shopIdList.isEmpty()) {
            criteria = criteria.and("ScopeType").is(2)
                    .and("ShopIDList").in(shopIdList);
        }

        Query query = new Query(criteria);
        return exist(query);
    }


    /**
     * 根据条件查询团购数据
     *
     * @param mallID         商场ID
     * @param shopIdList     商户ID列表
     * @param sortType       排序类型
     * @param pageIndex      页码
     * @param pageSize       页大小
     * @param isSearchWeight 查询权重【0、所有；1、权重大于0；2、权重等于0；】
     * @return 团购数据列表
     */
    public List<TuanOffer> getConsumeCardList(long mallID, List<Long> shopIdList, int sortType, int pageIndex, int pageSize, int isSearchWeight) {
        Criteria criteria = Criteria.where("MallId").is(mallID)
                .and("IsNotShow").is(false)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and("IsUseScope").is(true)
                .and("IsOpenScope").is(true)
                .and("EndTime").gt(LocalDateTime.now())
                .and("ShowEndTime").gt(LocalDateTime.now())
                .and("ShowBeginTime").lt(LocalDateTime.now());

        if (shopIdList != null && !shopIdList.isEmpty()) {
            criteria = criteria.and("ScopeType").is(2)
                    .and("ShopIDList").in(shopIdList);
        }

        if (isSearchWeight > 0) {
            criteria = switch (isSearchWeight) {
                case 1 -> criteria.and("Weight").gt(0);
                case 2 -> criteria.and("Weight").is(0);
                default -> criteria;
            };
        }

        Query query = new Query(criteria);
        Sort sort = Sort.by(Sort.Direction.DESC, "Weight")
                .and(Sort.by(Sort.Direction.DESC, "UpdateTime"))
                .and(Sort.by(Sort.Direction.DESC, ID));

        query.with(sort);
        int skip = (pageIndex - 1) * pageSize;
        query.skip(skip).limit(pageSize);

        return getList(query);
    }

    public List<TuanOffer> getListIdList(long mallID, int type, List<Long> idList, int status) {
        Criteria criteria = Criteria.where("MallId").is(mallID)
                .and("IsUseScope").is(true)
                .and("IsOpenScope").is(true)
                .and(ID).in(idList);

        if (status == 1) {
            criteria = criteria.and("IsNotShow").is(false)
                    .and("Status").is(BizStatusEnum.NORMAL.getCode())
                    .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                    .and("EndTime").gt(LocalDateTime.now())
                    .and("ShowEndTime").gt(LocalDateTime.now())
                    .and("ShowBeginTime").lt(LocalDateTime.now());
        }

        // 排序 默认按权重排序，其次按上线时间倒序；
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Weight", "UpdateTime", ID));

        return getList(query);
    }

    public void increSaled(Long id, Integer saled) {
        if (id < 0 || saled <= 0) {
            return;
        }
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = new Update().inc("Saled", saled);
        updateOne(Query.query(criteria), update);
    }

    /**
     * 通过分类ID查询团ID List
     *
     * @param mallId     商城ID
     * @param catrgoryId 分类ID列表
     * @return 团购列表
     */
    public List<TuanOffer> getTuanList(long mallId, List<Long> catrgoryId) {
        Criteria criteria = Criteria.where(MallId).is(mallId)
                .and("CategoryId").in(catrgoryId);
        Query query = new Query(criteria);
        query.fields().include(ID);
        return getList(query);
    }

    /**
     * 通过团购ID查询团购信息
     */
    public List<TuanOffer> getTuanListByTuanIDs(long mallID, List<Long> grouponIDs) {
        // 排除拼团类型
        List<TuanType> tuanTypeList = new ArrayList<>();
        tuanTypeList.add(TuanType.Common);
        tuanTypeList.add(TuanType.Flash);

        Criteria criteria = new Criteria();
        criteria = criteria.and(MallId).is(mallID)
                .and(Status).is(BizStatusEnum.NORMAL.getCode())
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and(ID).in(grouponIDs)
                .and("IsNotShow").is(false)
                .and("ShowEndTime").gte(LocalDateTime.now())
                .and("Type").in(tuanTypeList);

        Query query = new Query(criteria);
        Sort sort = Sort.by(Sort.Direction.DESC, "Weight").and(Sort.by(Sort.Direction.DESC, "CreateTime"));
        query.with(sort);

        return getList(query);
    }

    /**
     * 根据TuanIDs获取团购列表
     * @param tuanIds
     * @param showLimit
     * @param status
     * @param statusType
     * @param isNotShow
     * @return
     */
    public List<TuanOffer> doGetTuanListByTuanIDs(List<Long> tuanIds, Boolean showLimit, Integer status, Integer statusType, Boolean isNotShow) {
        Criteria criteria = new Criteria();
        criteria = criteria.and(ID).in(tuanIds);

        if (showLimit != null && showLimit) {
            LocalDateTime now = LocalDateTime.now();
            criteria = criteria.and("ShowBeginTime").lte(now).and("ShowEndTime").gte(now);
        }

        if (status != null) {
            criteria = criteria.and("Status").is(status);
        }

        if (statusType != null) {
            criteria = criteria.and("ShelfStatus").is(statusType);
        }

        if (isNotShow != null) {
            criteria = criteria.and("IsNotShow").is(isNotShow);
        }

        Query query = new Query(criteria);
        Sort sort = Sort.by(Sort.Direction.DESC, ID);
        query.with(sort);

        return getList(query);
    }
}

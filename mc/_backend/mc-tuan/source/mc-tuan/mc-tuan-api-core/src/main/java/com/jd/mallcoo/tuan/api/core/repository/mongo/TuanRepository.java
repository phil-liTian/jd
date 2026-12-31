package com.jd.mallcoo.tuan.api.core.repository.mongo;


import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import org.apache.commons.lang3.StringUtils;
import org.bson.Document;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Date;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class TuanRepository extends TuanBaseRepository<TuanOffer, Long> {

    /**
     * 定制 -- 根据条件查询
     *
     * @param mallID     商场ID
     * @param categoryID 分类ID
     * @param searchType 查询类型【0、全部；1、即将开始；2、进行中；3、已结束】
     * @param name       团购名称
     * @param tuanType   团购类型
     * @param showType   0、所有；1、展示时间；
     * @param tuanSort   排序默认最热
     * @param pageIndex  第几页
     * @param pageSize   每页数据
     * @return 团购列表
     */
    public List<TuanOffer> getTuanOfferList(long mallID, int categoryID, int searchType, String name, Integer tuanType,
                                            int showType, Integer tuanSort, int pageIndex, int pageSize) {
        Criteria filter = getTuanFilter(mallID, categoryID, searchType, name, tuanType, showType);
        // 整理不同的查询条件
        Sort sort = getTuanOffSort(tuanSort);
        int skip = (pageIndex - 1) * pageSize;

        Query query = new Query(filter).with(sort).skip(skip).limit(pageSize);
        return getList(query);
    }

    private Criteria getTuanFilter(long mallID, int categoryID, int searchType, String name, Integer tuanType, int showType) {
        Criteria filter = Criteria.where("MallId").is(mallID)
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and("Status").is(BizStatusEnum.NORMAL.getCode());

        if (categoryID > 0) {
            filter = filter.and("CategoryId").is(categoryID);
        }

        if (searchType > 0) {
            LocalDateTime now = LocalDateTime.now();
            filter = switch (searchType) {
                case 1 -> // 未开始 开始时间大于当前时间
                        filter.and("BeginTime").gt(now);
                case 2 -> // 进行中
                        filter.and("BeginTime").lte(now).and("EndTime").gt(now);
                case 3 -> // 已结束，结束时间小于当前时间
                        filter.and("EndTime").lte(now);
                default -> filter;
            };
        }

        if (StringUtils.isNotBlank(name)) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            filter = filter.and("Name").regex(pattern);
        }

        if (tuanType != null) {
            filter = filter.and("Type").is(tuanType);
        }

        if (showType == 1) {
            LocalDateTime now = LocalDateTime.now();
            if (searchType != 3) {
                filter = filter.and("IsNotShow").is(false)
                        .and("ShowBeginTime").lte(now)
                        .and("ShowEndTime").gt(now);
            } else {
                filter = filter.and("IsNotShow").is(false);
            }
        }

        return filter;
    }

    private Sort getTuanOffSort(Integer tuanSort) {
        Sort.by(Sort.Direction.DESC, "Weight").and(Sort.by(Sort.Direction.DESC, ID));
        if (tuanSort != null && tuanSort > 0) {
            return switch (CommonEnum.getEnum(tuanSort, TuanSort.class)) {
                case Newest -> Sort.by(Sort.Direction.DESC, "CreateTime").and(Sort.by(Sort.Direction.DESC, ID));
                case oldest -> Sort.by(Sort.Direction.ASC, "CreateTime").and(Sort.by(Sort.Direction.DESC, ID));
                case PriceDown -> Sort.by(Sort.Direction.DESC, "Price").and(Sort.by(Sort.Direction.DESC, ID));
                case PriceUp -> Sort.by(Sort.Direction.ASC, "Price").and(Sort.by(Sort.Direction.DESC, ID));
                default -> Sort.by(Sort.Direction.DESC, "Weight").and(Sort.by(Sort.Direction.DESC, ID));
            };
        } else {
            return Sort.by(Sort.Direction.DESC, "Weight").and(Sort.by(Sort.Direction.DESC, ID));
        }
    }

    /**
     * 获取今日团购列表，缓存时间为1小时
     * 按照目前的情况下看团购基本上是一天2000多个，目前缓存下来的压力不是很大
     *
     * @return 团购列表
     */
    public List<TuanOffer> getTodayTuanList() {
        LocalDateTime datetime = LocalDateTime.now();
        Criteria criteria = Criteria.where("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ShowBeginTime").lte(datetime.plusDays(1))
                .and("ShowEndTime").gte(datetime)
                .and("BeginTime").lte(datetime.plusDays(1))
                .and("EndTime").gte(datetime)
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode());

        Query query = new Query(criteria);
        query.fields().include(ID).include("Stock");

        return getList(query);
    }

    public List<TuanOffer> getTuanByCategoryID(long mallID, long categoryID, int pageIndex, int pageSize, Integer tuanType, int sortType) {
        LocalDateTime now = LocalDateTime.now();
        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallID)
                .and("ShowBeginTime").lte(now)
                .and("ShowEndTime").gte(now)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and("IsNotShow").is(false));

        if (categoryID > 0) {
            query.addCriteria(Criteria.where("CategoryId").is(categoryID));
        }
        if (tuanType != null) {
            query.addCriteria(Criteria.where("Type").is(tuanType));
        }

        Sort sort = switch (sortType) {
            case 1 -> Sort.by(Sort.Order.desc("Weight"), Sort.Order.desc("ID"));
            case 2 -> Sort.by(Sort.Order.asc("Weight"), Sort.Order.desc("ID"));
            default -> Sort.by(Sort.Order.desc("Weight"), Sort.Order.desc("CreateTime"));
        };

        query.with(sort);
        query.limit(pageSize);
        query.skip((long) pageSize * pageIndex);

        return getListCompatStringDate(query);
    }

    /**
     * 兼容历史数据：部分 TuanOffer 文档的时间字段被存成字符串（如 "yyyy-MM-dd HH:mm:ss"），
     * 直接映射成 LocalDateTime 会抛 DateTimeParseException。这里先按原生 Document 查询，
     * 把字符串时间字段就地转成 Date，再交给默认 converter 映射。仅本查询路径使用。
     */
    private List<TuanOffer> getListCompatStringDate(Query query) {
        var mongoTemplate = getMongoTemplate();
        List<Document> docs = mongoTemplate.find(query, Document.class, "TuanOffer");
        List<TuanOffer> result = new ArrayList<>(docs.size());
        for (Document doc : docs) {
            for (String field : DATE_FIELDS) {
                if (doc.get(field) instanceof String str && !str.isBlank()) {
                    LocalDateTime ldt = LocalDateTime.parse(str.trim(), STR_DATE_FORMATTER);
                    doc.put(field, Date.from(ldt.atZone(ZoneId.systemDefault()).toInstant()));
                }
            }
            result.add(mongoTemplate.getConverter().read(TuanOffer.class, doc));
        }
        return result;
    }

    private static final DateTimeFormatter STR_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final String[] DATE_FIELDS = {"BeginTime", "EndTime", "ShowBeginTime", "ShowEndTime", "CreateTime", "UpdateTime"};

    /**
     * 查询商场商户下的有效团购
     *
     * @param mallId     商场ID
     * @param shopIdList 商家ID列表
     * @return 团购列表
     */
    public List<TuanOffer> getTuanListByShop(Long mallId, List<Long> shopIdList) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallId").is(mallId)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode())
                .and("IsNotShow").is(false)
                .and("BeginTime").lte(LocalDateTime.now())
                .and("EndTime").gt(LocalDateTime.now())
                .and("ShowBeginTime").lte(LocalDateTime.now())
                .and("ShowEndTime").gt(LocalDateTime.now())
                .and("IsOpenScope").is(true)
                .and("IsUseScope").is(true)
                .and("ScopeType").is(2)
                .and("ShopIDList").in(shopIdList));

        return getList(query);
    }

    public Integer decreStock(Long id, Integer stock) {
        if (id < 0 || stock <= 0) {
            return 0;
        }
        Query query = new Query(Criteria.where(ID).is(id).and("Stock").gte(stock));
        Update update = new Update();
        update.inc("Stock", -stock);
        return (int) updateOne(query, update).getModifiedCount();
    }
}

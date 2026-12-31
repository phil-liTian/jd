package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.TelPhone;
import org.bson.Document;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.PageImpl;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Pageable;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 项目版商户 Repository
 * 对应数据库: Mallcoo
 */
@Repository
public class ShopRepository extends SPMallBaseRepository<Shop, Long> {

    // ==================== MongoDB 字段常量 ====================
    private static final String ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String STATUS = "Status";
    private static final String NAME = "Name";
    private static final String SECONDARY_NAME = "SecondaryName";
    private static final String PIN_YIN = "PinYin";
    private static final String SHOP_CODE = "ShopCode";
    private static final String MAIN_ID = "MainID";
    private static final String SEARCH_NUM = "SearchNum";
    private static final String ADDRESS = "Address";
    private static final String DESC = "Desc";
    private static final String COMMERCIAL_TYPE_ID = "CommercialTypeID";
    private static final String COMMERCIAL_TYPE_NAME = "CommercialTypeName";
    private static final String SUB_COMMERCIAL_TYPE_ID = "SubCommercialTypeID";
    private static final String SUB_COMMERCIAL_TYPE_NAME = "SubCommercialTypeName";
    private static final String SHOP_TYPE = "ShopType";
    private static final String SHOP_MODE = "ShopMode";
    private static final String SHOP_LEASE_TYPE = "ShopLeaseType";
    private static final String OP_STATUS = "OpStatus";
    private static final String LOGO = "Logo";
    private static final String PHOTO = "Photo";
    private static final String TELPHONE_LIST = "TelphoneList";
    private static final String TELPHONE = "Telphone";
    private static final String PRAISE_SUM = "PraiseSum";
    private static final String PROMOTION_END_TIME = "PromotionEndTime";
    private static final String PROMOTION_INFO = "PromotionInfo";
    private static final String PER_COST = "PerCost";
    private static final String RANK = "Rank";
    private static final String TAG_LIST = "TagList";
    private static final String CORNER = "Corner";
    private static final String CONER_COLOR = "ConerColor";
    private static final String BLOCK_ID = "BlockID";
    private static final String BLOCK_NAME = "BlockName";
    private static final String AREA = "Area";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String BUSINESS_HOURS = "BusinessHours";
    private static final String SHELF_OFF = "ShelfOff";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String SHOP_FLOOR_LIST = "ShopFloorList";
    private static final String FLOOR_ID = "FloorID";
    private static final String DOOR_NO = "DoorNo";
    private static final String COMMENT_COUNT = "CommentCount";
    private static final String SHELF_OFF_STATUS = "ShelfOffStatus";

    public List<Shop> findByMallIdAndStatus(Long mallId, Integer status) {
        Query query = Query.query(Criteria.where(MALL_ID).is(mallId).and(STATUS).is(status));
        return getList(query);
    }

    public List<Shop> findByMallIdAndStatusNot(Long mallId, Status status) {
        Query query = Query.query(Criteria.where(MALL_ID).is(mallId).and(STATUS).ne(status.getCode()));
        return getList(query);
    }

    public List<Shop> findByMallIdAndNameLike(Long mallId, String name) {
        Query query = Query.query(Criteria.where(MALL_ID).is(mallId)
                .and(NAME).regex(name, "i")
                .and(STATUS).ne(-1));
        return getList(query);
    }

    public List<Shop> findByMallId(Long mallId) {
        Query query = Query.query(Criteria.where(MALL_ID).is(mallId));
        return getList(query);
    }

    public Shop findByMallIdAndId(Long mallId, Long shopId) {
        Query query = new Query();
        query.addCriteria(Criteria.where(MALL_ID).is(mallId));
        query.addCriteria(Criteria.where(ID).is(shopId));
        return get(query);
    }

    public Shop findByMallIdAndSearchNumAndStatusNot(Long mallId, @Nullable String searchNum, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where(MALL_ID).is(mallId));
        if(!StringUtils.isEmpty(searchNum))
            query.addCriteria(Criteria.where(SEARCH_NUM).is(searchNum));
        query.addCriteria(Criteria.where(STATUS).ne(status.getCode()));
        return get(query);
    }

    public List<Shop> findByTelphoneListEmptyAndTelphoneNotEmpty() {
        Query query = new Query();
        query.addCriteria(new Criteria().orOperator(
                Criteria.where(TELPHONE_LIST).exists(false),
                Criteria.where(TELPHONE_LIST).size(0)));
        query.addCriteria(Criteria.where(TELPHONE).ne(null).ne(""));
        return getList(query);
    }

    public void updateTelphoneList(Long shopId, List<TelPhone> telphoneList, Long updatorId, String updator) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update()
                .set(TELPHONE_LIST, telphoneList)
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public void updateWithAudit(Long shopId, Shop shop) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update()
                .set(NAME, shop.getName())
                .set(SECONDARY_NAME, shop.getSecondaryName())
                .set(PIN_YIN, shop.getPinYin())
                .set(SHOP_CODE, shop.getShopCode())
                .set(MAIN_ID, shop.getMainID())
                .set(SEARCH_NUM, shop.getSearchNum())
                .set(ADDRESS, shop.getAddress())
                .set(DESC, shop.getDesc())
                .set(COMMERCIAL_TYPE_ID, shop.getCommercialTypeID())
                .set(COMMERCIAL_TYPE_NAME, shop.getCommercialTypeName())
                .set(SUB_COMMERCIAL_TYPE_ID, shop.getSubCommercialTypeID())
                .set(SUB_COMMERCIAL_TYPE_NAME, shop.getSubCommercialTypeName())
                .set(SHOP_TYPE, shop.getShopType())
                .set(SHOP_MODE, shop.getShopMode())
                .set(SHOP_LEASE_TYPE, shop.getShopLeaseType())
                .set(OP_STATUS, shop.getOpStatus())
                .set(LOGO, shop.getLogo())
                .set(PHOTO, shop.getPhoto())
                .set(TELPHONE_LIST, shop.getTelphoneList())
                .set(PRAISE_SUM, shop.getPraiseSum())
                .set(PROMOTION_END_TIME, shop.getPromotionEndTime())
                .set(PROMOTION_INFO, shop.getPromotionInfo())
                .set(PER_COST, shop.getPerCost())
                .set(RANK, shop.getRank())
                .set(TAG_LIST, shop.getTagList())
                .set(CORNER, shop.getCorner())
                .set(CONER_COLOR, shop.getConerColor())
                .set(BLOCK_ID, shop.getBlockID())
                .set(BLOCK_NAME, shop.getBlockName())
                .set(AREA, shop.getArea())
                .set(UPDATOR_ID, shop.getUpdatorID())
                .set(UPDATOR, shop.getUpdator())
                .set(BUSINESS_HOURS, shop.getBusinessHours())
                .set(STATUS, shop.getStatus())
                .set(SHELF_OFF, shop.getShelfOff())
                .set(UPDATE_TIME, LocalDateTime.now());
        if (shop.getShopFloorList() != null) {
            update.set(SHOP_FLOOR_LIST, shop.getShopFloorList());
        }
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public void updateShop(Long shopId, Shop shop, Long updatorId, String updator, String desc, boolean isMallMap) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update()
                .set(NAME, shop.getName())
                .set(SECONDARY_NAME, shop.getSecondaryName())
                .set(PIN_YIN, shop.getPinYin())
                .set(SHOP_CODE, shop.getShopCode())
                .set(MAIN_ID, shop.getMainID())
                .set(SEARCH_NUM, shop.getSearchNum())
                .set(ADDRESS, shop.getAddress())
                .set(DESC, desc)
                .set(COMMERCIAL_TYPE_ID, shop.getCommercialTypeID())
                .set(COMMERCIAL_TYPE_NAME, shop.getCommercialTypeName())
                .set(SUB_COMMERCIAL_TYPE_ID, shop.getSubCommercialTypeID())
                .set(SUB_COMMERCIAL_TYPE_NAME, shop.getSubCommercialTypeName())
                .set(SHOP_TYPE, shop.getShopType())
                .set(SHOP_MODE, shop.getShopMode())
                .set(SHOP_LEASE_TYPE, shop.getShopLeaseType())
                .set(OP_STATUS, shop.getOpStatus())
                .set(LOGO, shop.getLogo())
                .set(PHOTO, shop.getPhoto())
                .set(TELPHONE_LIST, shop.getTelphoneList())
                .set(PRAISE_SUM, shop.getPraiseSum())
                .set(PROMOTION_END_TIME, shop.getPromotionEndTime())
                .set(PROMOTION_INFO, shop.getPromotionInfo())
                .set(PER_COST, shop.getPerCost())
                .set(RANK, shop.getRank())
                .set(TAG_LIST, shop.getTagList())
                .set(CORNER, shop.getCorner())
                .set(CONER_COLOR, shop.getConerColor())
                .set(BLOCK_ID, shop.getBlockID())
                .set(BLOCK_NAME, shop.getBlockName())
                .set(AREA, shop.getArea())
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator)
                .set(BUSINESS_HOURS, shop.getBusinessHours())
                .set(UPDATE_TIME, LocalDateTime.now());
        if (!isMallMap && shop.getShopFloorList() != null) {
            update.set(SHOP_FLOOR_LIST, shop.getShopFloorList());
        }
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    /**
     * 根据条件分页查询商户列表（使用项目统一Pager）
     */
    public Pager<Shop> pageByConditions(Long mallId, Integer shopType, Integer commercialTypeID, Integer status,
                                         Integer floorID, String doorNo, Integer infoID, Integer blockID,
                                         String shopCode, String keyword, String sortField, String sortDirection,
                                         Integer shelfOffStatus, Integer opStatus, int pageIndex, int pageSize) {
        ShopQueryCondition condition = new ShopQueryCondition();
        condition.setMallId(mallId);
        condition.setShopType(shopType);
        condition.setCommercialTypeId(commercialTypeID);
        condition.setStatus(status);
        condition.setFloorId(floorID);
        condition.setDoorNo(doorNo);
        condition.setBlockId(blockID);
        condition.setShopCode(shopCode);
        condition.setKeyword(keyword);
        condition.setShelfOffStatus(shelfOffStatus);
        condition.setOpStatus(opStatus);
        condition.setSortField(sortField);
        condition.setSortDirection(sortDirection);
        condition.setPageIndex(pageIndex);
        condition.setPageSize(pageSize);
        return pageByCondition(condition);
    }

    /**
     * 根据查询条件分页查询商户列表（使用项目统一Pager）
     */
    public Pager<Shop> pageByCondition(ShopQueryCondition condition) {
        Query query = buildQuery(condition);
        Sort sort = buildSort(condition.getSortField(), condition.getSortDirection());
        
        // 先统计总数（不包含分页参数）
        long total = getMongoTemplate().count(query, getEntityClass());
        
        // 再添加分页参数查询数据
        query.with(sort);
        query.skip((long) (condition.getPageIndex() - 1) * condition.getPageSize()).limit(condition.getPageSize());
        List<Shop> list = getMongoTemplate().find(query, getEntityClass());
        
        return new Pager<>(condition.getPageIndex(), condition.getPageSize(), total, list);
    }

    /**
     * 根据查询条件查询商户列表
     */
    public List<Shop> findListByCondition(ShopQueryCondition condition) {
        Query query = buildQuery(condition);
        
        Sort sort = buildSort(condition.getSortField(), condition.getSortDirection());
        query.with(sort);
        
        int pageSize = condition.getPageSize();
        if (pageSize > 0) {
            query.skip((long) (condition.getPageIndex() - 1) * pageSize).limit(pageSize);
        }
        
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据查询条件对象构建Query
     */
    private Query buildQuery(ShopQueryCondition condition) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();
        
        if (condition.getMallId() != null) {
            criteriaList.add(Criteria.where(MALL_ID).is(condition.getMallId()));
        }
        if (condition.getShopType() != null) {
            criteriaList.add(Criteria.where(SHOP_TYPE).is(condition.getShopType()));
        }
        if (condition.getCommercialTypeId() != null) {
            criteriaList.add(Criteria.where(COMMERCIAL_TYPE_ID).is(condition.getCommercialTypeId()));
        }
        if (condition.getStatus() != null) {
            criteriaList.add(Criteria.where(STATUS).is(condition.getStatus()));
        } else {
            criteriaList.add(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        }
        // 地图楼层功能暂停：不按楼层、铺位号筛选商户
        // if (condition.getFloorId() != null) {
        //     criteriaList.add(Criteria.where(SHOP_FLOOR_LIST).elemMatch(Criteria.where(FLOOR_ID).is(condition.getFloorId())));
        // }
        // if (condition.getDoorNo() != null && !condition.getDoorNo().isEmpty()) {
        //     criteriaList.add(Criteria.where(SHOP_FLOOR_LIST).elemMatch(Criteria.where(DOOR_NO).is(condition.getDoorNo())));
        // }
        if (condition.getBlockId() != null) {
            criteriaList.add(Criteria.where(BLOCK_ID).is(condition.getBlockId()));
        }
        if (condition.getShopCode() != null && !condition.getShopCode().isEmpty()) {
            criteriaList.add(Criteria.where(SHOP_CODE).is(condition.getShopCode()));
        }
        // 信息完整度筛选（对应 C# ShopRepo.GetFilter 的 infoID 分支）
        // 0=完整 2=缺logo 3=缺头图 4=缺电话 5=缺简介 6=缺必填项（1=缺落位已暂停）
        if (condition.getInfoId() != null) {
            int infoId = condition.getInfoId();
            switch (infoId) {
                case 0: // 完整：logo/头图/电话/简介均不为空
                    criteriaList.add(new Criteria().andOperator(
                            // 暂停将落位纳入完整性校验
                            // nonEmptyArray(SHOP_FLOOR_LIST),
                            nonEmptyString(LOGO),
                            nonEmptyString(PHOTO),
                            nonEmptyArray(TELPHONE_LIST),
                            nonEmptyString(DESC)));
                    break;
                // 暂停缺落位筛选
                // case 1: // 缺落位
                //     criteriaList.add(arrayIsNullOrEmpty(SHOP_FLOOR_LIST));
                //     break;
                case 2: // 缺logo
                    criteriaList.add(stringIsNullOrEmpty(LOGO));
                    break;
                case 3: // 缺头图
                    criteriaList.add(stringIsNullOrEmpty(PHOTO));
                    break;
                case 4: // 缺电话
                    criteriaList.add(arrayIsNullOrEmpty(TELPHONE_LIST));
                    break;
                case 5: // 缺简介
                    criteriaList.add(stringIsNullOrEmpty(DESC));
                    break;
                case 6: // 缺必填项
                    criteriaList.add(new Criteria().orOperator(
                            stringIsNullOrEmpty(NAME),
                            stringIsNullOrEmpty(PIN_YIN),
                            Criteria.where(COMMERCIAL_TYPE_ID).is(0),
                            Criteria.where(SUB_COMMERCIAL_TYPE_ID).is(0)));
                    break;
                default:
                    break;
            }
        }
        if (condition.getKeyword() != null && !condition.getKeyword().isEmpty()) {
            String keyword = condition.getKeyword();
            // 对应 C#：keyword 可解析为 long 时，额外匹配 ID == id
            // 使用 Pattern.quote 做字面子串匹配（等价 C# 的 ToLower().Contains()，大小写不敏感）
            Pattern pattern = Pattern.compile(Pattern.quote(keyword), Pattern.CASE_INSENSITIVE);
            long id;
            try {
                id = Long.parseLong(keyword);
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where(ID).is(id),
                        Criteria.where(NAME).regex(pattern),
                        Criteria.where(PIN_YIN).regex(pattern),
                        Criteria.where(SECONDARY_NAME).regex(pattern)));
            } catch (NumberFormatException e) {
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where(NAME).regex(pattern),
                        Criteria.where(PIN_YIN).regex(pattern),
                        Criteria.where(SECONDARY_NAME).regex(pattern)));
            }
        }
        if (condition.getShelfOffStatus() != null && condition.getShelfOffStatus() > 0) {
            if (condition.getShelfOffStatus() == 1) {
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where(SHELF_OFF).is(false),
                        Criteria.where(SHELF_OFF).exists(false)));
            } else if (condition.getShelfOffStatus() == 2) {
                criteriaList.add(Criteria.where(SHELF_OFF).is(true));
            }
        }
        if (condition.getOpStatus() != null && condition.getOpStatus() > 0) {
            criteriaList.add(Criteria.where(OP_STATUS).is(condition.getOpStatus()));
        }
        
        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }
        return query;
    }


    private Sort buildSort(String sortField, String sortDirection) {
        // 对应 C# ShopRepo.GetList 的排序逻辑：sf 命中时按 sd 方向排序，未命中时固定 ID desc，
        // 最后统一追加 ID desc 作为 tiebreaker
        Sort.Direction direction = "asc".equalsIgnoreCase(sortDirection) ? Sort.Direction.ASC : Sort.Direction.DESC;
        Sort sort;
        String sf = sortField == null ? "" : sortField;
        switch (sf) {
            case "Rank":
                sort = Sort.by(direction, RANK);
                break;
            case "PraiseSum":
                sort = Sort.by(direction, PRAISE_SUM);
                break;
            case "CommentCount":
                sort = Sort.by(direction, COMMENT_COUNT);
                break;
            case "UpdateTime":
                sort = Sort.by(direction, UPDATE_TIME);
                break;
            default:
                // 未识别的排序字段：固定按 ID desc（与 C# 一致，不受 sd 影响）
                sort = Sort.by(Sort.Direction.DESC, ID);
                break;
        }
        return sort.and(Sort.by(Sort.Direction.DESC, ID));
    }

    /**
     * 字符串字段为空或不存在（对应 C# string.IsNullOrEmpty）
     */
    private Criteria stringIsNullOrEmpty(String field) {
        return new Criteria().orOperator(
                Criteria.where(field).exists(false),
                Criteria.where(field).is(null),
                Criteria.where(field).is(""));
    }

    /**
     * 非空字符串（对应 C# !string.IsNullOrEmpty）：存在且至少 1 个字符
     */
    private Criteria nonEmptyString(String field) {
        return Criteria.where(field).regex(".+");
    }

    /**
     * 数组字段为空或不存在（对应 C# list == null || list.Count == 0）
     * {field: null} 同时命中 missing 与 null，再并上 size=0 的空数组
     */
    private Criteria arrayIsNullOrEmpty(String field) {
        return new Criteria().orOperator(
                Criteria.where(field).is(null),
                Criteria.where(field).size(0));
    }

    /**
     * 非空数组（对应 C# list != null && list.Count > 0）
     * 对「missing / null / size=0」整体取反，确保 null 不被误判为非空
     */
    private Criteria nonEmptyArray(String field) {
        return new Criteria().norOperator(
                Criteria.where(field).is(null),
                Criteria.where(field).size(0));
    }

    public void modifyCommercialTypeName(Long id, String name) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
                .set(COMMERCIAL_TYPE_NAME, name)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public Shop findByMallIdAndSearchNumAndIdNotAndStatusNot(Long mallID, @Nullable String searchNum, Long id, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where(MALL_ID).is(mallID));
        if(!StringUtils.isEmpty(searchNum))
            query.addCriteria(Criteria.where(SEARCH_NUM).is(searchNum));
        query.addCriteria(Criteria.where(STATUS).ne(status.getCode()));
        query.addCriteria(Criteria.where(ID).ne(id));
        return get(query);
    }

    /**
     * 更新商户状态
     */
    public void updateStatus(Long shopId, Integer status, Long updatorId, String updator) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update()
                .set(STATUS, status)
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    /**
     * 更新商户展示状态（上架/下架）
     */
    public void updateShelfOff(Long shopId, Boolean shelfOff, Long updatorId, String updator) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update()
                .set(SHELF_OFF, shelfOff)
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    /**
     * 更新商户权重
     */
    public void updateRank(Long shopId, Integer rank, Long updatorId, String updator) {
        Query query = new Query(Criteria.where(ID).is(shopId));
        Update update = new Update()
                .set(RANK, rank)
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public void update(Shop shop) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where(ID).is(shop.getId())), shop);
    }
}

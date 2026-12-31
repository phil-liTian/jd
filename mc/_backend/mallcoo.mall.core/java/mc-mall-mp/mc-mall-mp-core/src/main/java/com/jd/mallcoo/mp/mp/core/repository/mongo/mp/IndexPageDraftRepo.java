package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageApplyPlatform;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 首页页面草稿 Repository
 * 对应 .NET: IndexPageDraftRepo
 */
@Repository
public class IndexPageDraftRepo extends BaseETRepo<IndexPageDraft, Long> {

    private static final String FIELD_ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String PLAT_FORM = "PlatForm";
    private static final String PAGE_TYPE = "PageType";
    private static final String PAGE_SETTING_NAME = "PageSettingName";
    private static final String STATUS = "Status";
    private static final String IS_ACTIVE = "IsActive";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String PUBLISH_STATE = "PublishState";
    private static final String APP_ID = "AppId";
    private static final String PAGE_DESC = "PageDesc";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String PAGE_APPLY_PLATFORM_LIST = "PageApplyPlatformList";
    private static final String PAGE_APPLY_PLAT_FORM = PAGE_APPLY_PLATFORM_LIST + ".PlatForm";
    private static final String PAGE_APPLY_APP_ID = PAGE_APPLY_PLATFORM_LIST + ".AppId";
    private static final String PAGE_APPLY_PLATFORM_APP_ID = "AppID";
    private static final String PAGE_APPLY_PAGE_TYPE = "PageType";

    /**
     * 按商场、平台、页面类型查询草稿列表（按激活状态和更新时间倒序）
     *
     * @param mallId    商场 ID
     * @param platForm  平台，为 null 时不作为查询条件
     * @param pageType  页面类型，为 null 时不作为查询条件
     * @return 草稿列表，无匹配返回空集合
     */
    public List<IndexPageDraft> findListByMallIdAndPlatFormAndPageType(
            Long mallId, Integer platForm, Integer pageType) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId);
        if (platForm != null) {
            criteria.and(PLAT_FORM).is(platForm);
        }
        if (pageType != null) {
            criteria.and(PAGE_TYPE).is(pageType);
        }
        Query query = Query.query(criteria);
        query.with(Sort.by(
                new Sort.Order(Sort.Direction.DESC, IS_ACTIVE),
                new Sort.Order(Sort.Direction.DESC, UPDATE_TIME)
        ));
        return getList(query);
    }

    /**
     * 检查名称是否存在（多平台）
     *
     * @param mallId    商场 ID
     * @param id        当前页面 ID，用于排除自身（为 null 或 ≤0 时不排除）
     * @param name      页面名称
     * @param platForms 平台列表
     * @param pageType  页面类型
     * @return true 表示名称已存在
     */
    public boolean existsByName(Long mallId, Long id, String name, List<Integer> platForms, Integer pageType) {
        if (platForms == null || platForms.isEmpty()) {
            return false;
        }
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(PAGE_SETTING_NAME).is(name)
                .and(PLAT_FORM).in(platForms)
                .and(PAGE_TYPE).is(pageType)
                .and(STATUS).ne(Status.Deleted.getCode());
        if (id != null && id > 0) {
            criteria.and(FIELD_ID).ne(id);
        }
        return exist(Query.query(criteria));
    }

    /**
     * 检查名称是否存在（单平台）
     *
     * @param mallId   商场 ID
     * @param id        当前页面 ID，用于排除自身（为 null 或 ≤0 时不排除）
     * @param name     页面名称
     * @param platForm 平台，为 null 时不作为查询条件
     * @param pageType 页面类型，为 null 时不作为查询条件
     * @return true 表示名称已存在
     */
    public boolean existsByName(Long mallId, Long id, String name, Integer platForm, Integer pageType) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(PAGE_SETTING_NAME).is(name)
                .and(STATUS).ne(Status.Deleted.getCode());
        if (platForm != null) {
            criteria.and(PLAT_FORM).is(platForm);
        }
        if (pageType != null) {
            criteria.and(PAGE_TYPE).is(pageType);
        }
        if (id != null && id > 0) {
            criteria.and(FIELD_ID).ne(id);
        }
        return exist(Query.query(criteria));
    }

    /**
     * 按 ID 查询草稿（不过滤状态）
     *
     * @param id 页面 ID
     * @return 草稿实体，不存在返回 null
     */
    public IndexPageDraft getById(Long id) {
        return findById(id);
    }

    /**
     * 按 ID 查询草稿（排除指定状态）
     *
     * @param id     页面 ID
     * @param status 要排除的状态码
     * @return 草稿实体，不存在返回 null
     */
    public IndexPageDraft getByIdAndStatusNot(Long id, int status) {
        Criteria criteria = Criteria.where(FIELD_ID).is(id)
                .and(STATUS).ne(status);
        return get(Query.query(criteria));
    }

    /**
     * 更新页面设置（名称、描述、类型、绑定应用、发布状态）
     * <p>必须走条件更新，不可用 save()——save 会触发 @AutoIncKey 重新分配主键，
     * 把"更新"误变成"插入新页面"。
     *
     * @param pageId        页面 ID
     * @param mallId        商场 ID
     * @param pageName      页面名称
     * @param pageDesc      页面描述
     * @param pageType      页面类型，为 null 时不更新
     * @param pageApplyList 绑定的应用列表
     * @param userName      操作人
     * @param userId        操作人 ID
     * @return true 表示更新到记录
     */
    public boolean updatePageSetting(Long pageId, Long mallId, String pageName, String pageDesc,
                                     Integer pageType, List<PageApplyPlatform> pageApplyList,
                                     String userName, Long userId) {
        Criteria criteria = Criteria.where(FIELD_ID).is(pageId).and(MALL_ID).is(mallId);
        Update update = new Update()
                .set(PAGE_SETTING_NAME, pageName)
                .set(PAGE_DESC, pageDesc)
                .set(PUBLISH_STATE, 0)
                .set(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR, userName)
                .set(UPDATOR_ID, userId)
                .set(PAGE_APPLY_PLATFORM_LIST, pageApplyList);
        if (pageType != null) {
            update.set(PAGE_TYPE, pageType);
        }
        return updateOne(Query.query(criteria), update).getModifiedCount() > 0;
    }

    /**
     * 将同商场、同平台、同页面类型的其他草稿设为未激活
     *
     * @param mallId   商场 ID
     * @param draftId  当前草稿 ID（排除自身）
     * @param platForm 平台
     * @param pageType 页面类型
     * @param appId    小程序 AppId，为空时匹配 AppId 为 null 的记录
     */
    public void updateActive(Long mallId, Long draftId, Integer platForm, Integer pageType, String appId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(FIELD_ID).ne(draftId)
                .and(PLAT_FORM).is(platForm)
                .and(PAGE_TYPE).is(pageType);
        if (appId == null || appId.isEmpty()) {
            criteria.and(APP_ID).is(null);
        } else {
            criteria.and(APP_ID).is(appId);
        }
        Update update = new Update()
                .set(PUBLISH_STATE, 0)
                .set(IS_ACTIVE, false);
        updateMany(Query.query(criteria), update);
    }

    /**
     * 按条件统计草稿数量
     *
     * @param condition 查询条件
     * @return 匹配的记录数
     */
    public long countByCondition(IndexPageDraftQueryCondition condition) {
        return count(Query.query(buildListCriteria(condition)));
    }

    /**
     * 按条件分页查询草稿列表
     *
     * @param condition 查询条件（含分页、排序参数）
     * @return 草稿列表，无匹配返回空集合
     */
    public List<IndexPageDraft> findListByCondition(IndexPageDraftQueryCondition condition) {
        Query query = Query.query(buildListCriteria(condition));

        if (condition.getSortField() != null && !condition.getSortField().isEmpty()) {
            Sort.Direction direction = "asc".equalsIgnoreCase(condition.getSortDirection())
                    ? Sort.Direction.ASC : Sort.Direction.DESC;
            query.with(Sort.by(direction, condition.getSortField()));
        } else {
            query.with(Sort.by(
                    new Sort.Order(Sort.Direction.DESC, PUBLISH_STATE),
                    new Sort.Order(Sort.Direction.DESC, IS_ACTIVE),
                    new Sort.Order(Sort.Direction.DESC, UPDATE_TIME)
            ));
        }

        int page = condition.getPageIndex() != null && condition.getPageIndex() > 0
                ? condition.getPageIndex() - 1 : 0;
        int size = condition.getPageSize() != null && condition.getPageSize() > 0
                ? condition.getPageSize() : 10;
        query.with(PageRequest.of(page, size));

        return getList(query);
    }

    /**
     * 按 ID 更新页面类型
     *
     * @param pageId   页面 ID
     * @param pageType 页面类型
     * @return true 表示更新到记录
     */
    public boolean updatePageTypeById(Long pageId, Integer pageType) {
        Query query = Query.query(Criteria.where(FIELD_ID).is(pageId));
        Update update = new Update().set(PAGE_TYPE, pageType);
        return updateOne(query, update).getModifiedCount() > 0;
    }

    /**
     * 更新页面的 PageApplyPlatformList 和发布状态
     *
     * @param mallId              商场 ID
     * @param pageId              页面 ID
     * @param pageApplicationList 绑定的应用列表
     * @param isModifyPublishStatus 发布状态：0=不改、1=已发布、2=未发布
     */
    public void updateApplicationConfig(Long mallId, Long pageId,
                                        List<PageApplyPlatform> pageApplicationList,
                                        int isModifyPublishStatus) {
        Query query = Query.query(Criteria.where(FIELD_ID).is(pageId).and(MALL_ID).is(mallId));
        Update update = new Update().set(PAGE_APPLY_PLATFORM_LIST, pageApplicationList);
        if (isModifyPublishStatus == 1) {
            update.set(PUBLISH_STATE, 1).set(IS_ACTIVE, true);
        } else if (isModifyPublishStatus == 2) {
            update.set(PUBLISH_STATE, 0).set(IS_ACTIVE, false);
        }
        updateOne(query, update);
    }

    /**
     * 查询和当前发布冲突的已发布记录（相同 mallId、platForm、pageType、appId，不同 pageId，已发布状态）
     *
     * @param mallId   商场 ID
     * @param pageId   当前页面 ID（排除自身）
     * @param platForm 平台
     * @param pageType 页面类型
     * @param appId    小程序 AppId
     * @return 冲突的草稿列表，无冲突返回空集合
     */
    public List<IndexPageDraft> findListPublishedIndexPage(Long mallId, Long pageId,
                                                           Integer platForm, Integer pageType, String appId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(FIELD_ID).ne(pageId)
                .and(PUBLISH_STATE).is(1)
                .and(STATUS).is(Status.Normal.getCode())
                .and(PAGE_APPLY_PLATFORM_LIST).elemMatch(
                        Criteria.where(PLAT_FORM).is(platForm)
                                .and(PAGE_APPLY_PAGE_TYPE).is(pageType)
                                .and(PAGE_APPLY_PLATFORM_APP_ID).is(appId)
                );
        return getList(Query.query(criteria));
    }

    /**
     * 查询同商场下已发布的付费会员页面（排除当前页面）
     *
     * @param mallId 商场 ID
     * @param pageId  当前页面 ID（排除自身）
     * @return 已发布的付费会员页面列表，无匹配返回空集合
     */
    public List<IndexPageDraft> findListPublishedVipCardPage(Long mallId, Long pageId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(FIELD_ID).ne(pageId)
                .and(PUBLISH_STATE).is(1)
                .and(STATUS).is(Status.Normal.getCode())
                .and(PAGE_TYPE).is(PageType.VipMember.getCode());
        return getList(Query.query(criteria));
    }

    /**
     * 把付费会员页面的发布状态改为未发布
     *
     * @param mallId 商场 ID
     * @param pageId 页面 ID
     */
    public void updateVipCardConfig(Long mallId, Long pageId) {
        Query query = Query.query(Criteria.where(FIELD_ID).is(pageId).and(MALL_ID).is(mallId));
        Update update = new Update().set(IS_ACTIVE, false).set(PUBLISH_STATE, 0);
        updateOne(query, update);
    }

    /**
     * 查询同商场下已发布的电商首页（排除当前页面）
     *
     * @param mallId 商场 ID
     * @param pageId  当前页面 ID（排除自身）
     * @return 已发布的电商首页列表，无匹配返回空集合
     */
    public List<IndexPageDraft> findListPublishedShoppingPage(Long mallId, Long pageId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
                .and(FIELD_ID).ne(pageId)
                .and(PUBLISH_STATE).is(1)
                .and(STATUS).is(Status.Normal.getCode())
                .and(PAGE_TYPE).is(PageType.ShoppingIndex.getCode());
        return getList(Query.query(criteria));
    }

    /**
     * 把电商首页的发布状态改为指定值
     *
     * @param mallId      商场 ID
     * @param pageId      页面 ID
     * @param publishState 发布状态：1=已发布、2=未发布
     */
    public void updateShoppingMallConfig(Long mallId, Long pageId, int publishState) {
        Query query = Query.query(Criteria.where(FIELD_ID).is(pageId).and(MALL_ID).is(mallId));
        Update update = new Update().set(PUBLISH_STATE, publishState);
        if (publishState == 1) {
            update.set(IS_ACTIVE, true);
        } else if (publishState == 2) {
            update.set(IS_ACTIVE, false).set(PUBLISH_STATE, 0);
        }
        updateOne(query, update);
    }

    /**
     * 按 ID 软删除页面（不校验商场）
     *
     * @param pageId   页面 ID
     * @param userName 操作人名称
     * @param userId   操作人 ID
     * @return true 表示删除成功，未命中返回 false
     */
    public boolean deleteById(Long pageId, String userName, Long userId) {
        if (pageId == null || pageId <= 0) {
            return false;
        }
        Criteria criteria = Criteria.where(FIELD_ID).is(pageId)
                .and(STATUS).is(Status.Normal.getCode());
        Update update = new Update()
                .set(STATUS, Status.Deleted.getCode())
                .set(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR, userName)
                .set(UPDATOR_ID, userId);
        IndexPageDraft result = findOneAndUpdate(Query.query(criteria), update);
        return result != null;
    }

    /**
     * 按 ID + 商场软删除页面
     *
     * @param pageId   页面 ID
     * @param mallId   商场 ID
     * @param userName 操作人名称
     * @param userId   操作人 ID
     * @return true 表示删除成功，未命中返回 false
     */
    public boolean deleteByIdAndMallId(Long pageId, Long mallId, String userName, Long userId) {
        if (pageId == null || pageId <= 0) {
            return false;
        }
        Criteria criteria = Criteria.where(FIELD_ID).is(pageId)
                .and(MALL_ID).is(mallId)
                .and(STATUS).is(Status.Normal.getCode());
        Update update = new Update()
                .set(STATUS, Status.Deleted.getCode())
                .set(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR, userName)
                .set(UPDATOR_ID, userId);
        IndexPageDraft result = findOneAndUpdate(Query.query(criteria), update);
        return result != null;
    }

    /**
     * 构建草稿列表查询条件（商场 + 状态=Normal + PageType≠WxMiniLogin + 可选平台/关键词）
     */
    private Criteria buildListCriteria(IndexPageDraftQueryCondition condition) {
        Criteria criteria = Criteria.where(MALL_ID).is(condition.getMallID())
                .and(STATUS).is(Status.Normal.getCode());

        if (condition.getPageType() != null && condition.getPageType() > 0) {
            criteria.and(PAGE_TYPE).is(condition.getPageType());
        } else {
            criteria.and(PAGE_TYPE).ne(PageType.WxMiniLogin.getCode());
        }

        if (condition.getPlatForm() != null && condition.getPlatForm() > 0) {
            criteria.and(PAGE_APPLY_PLAT_FORM).is(condition.getPlatForm());
        }
        if (condition.getKey() != null && !condition.getKey().isEmpty()) {
            String key = condition.getKey();
            List<Criteria> orList = new ArrayList<>();
            orList.add(Criteria.where(PAGE_SETTING_NAME).regex(key, "i"));
            orList.add(Criteria.where(PAGE_APPLY_APP_ID).is(key));
            try {
                long pageId = Long.parseLong(key);
                orList.add(Criteria.where(FIELD_ID).is(pageId));
            } catch (NumberFormatException ignored) {
            }
            criteria.andOperator(new Criteria().orOperator(orList.toArray(new Criteria[0])));
        }
        return criteria;
    }
}

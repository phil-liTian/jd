package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 首页发布表 Repository
 * 对应 .NET: IndexPageRepo
 */
@Repository
public class IndexPageRepo extends BaseETRepo<IndexPage, Long> {

    private static final String FIELD_ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String PLAT_FORM = "PlatForm";
    private static final String PAGE_TYPE = "PageType";
    private static final String STATUS = "Status";
    private static final String APP_ID = "AppId";

    /**
     * 按商场、平台、页面类型查询已发布首页
     *
     * @param mallId    商场 ID
     * @param platForm  平台
     * @param pageType  页面类型
     * @return 已发布首页，不存在返回 null
     */
    public IndexPage getByMallIdAndPlatFormAndPageType(Long mallId, Integer platForm, Integer pageType) {
        Query query = Query.query(buildBaseCriteria(mallId, platForm, pageType));
        return get(query);
    }

    /**
     * 按商场、平台、页面类型、AppId 查询已发布首页
     *
     * @param mallId    商场 ID
     * @param platForm  平台
     * @param pageType  页面类型
     * @param appId     小程序 AppId，为空时查询 AppId 为 null 的记录
     * @return 已发布首页，不存在返回 null
     */
    public IndexPage getByMallIdAndPlatFormAndPageTypeAndAppId(
            Long mallId, Integer platForm, Integer pageType, String appId) {
        Criteria criteria = buildBaseCriteria(mallId, platForm, pageType);
        if (appId == null || appId.isEmpty()) {
            criteria = criteria.and(APP_ID).is(null);
        } else {
            criteria = criteria.and(APP_ID).is(appId);
        }
        Query query = Query.query(criteria);
        return get(query);
    }

    /**
     * 按 ID 查询未删除的已发布首页
     *
     * @param id 页面 ID
     * @return 已发布首页，不存在返回 null
     */
    public IndexPage getById(Long id) {
        return getOne(id);
    }

    /**
     * 构建商场+平台+页面类型+状态=Normal 的基础查询条件
     */
    private Criteria buildBaseCriteria(Long mallId, Integer platForm, Integer pageType) {
        return Criteria.where(MALL_ID).is(mallId)
                .and(PLAT_FORM).is(platForm)
                .and(PAGE_TYPE).is(pageType)
                .and(STATUS).is(Status.Normal.getCode());
    }
}

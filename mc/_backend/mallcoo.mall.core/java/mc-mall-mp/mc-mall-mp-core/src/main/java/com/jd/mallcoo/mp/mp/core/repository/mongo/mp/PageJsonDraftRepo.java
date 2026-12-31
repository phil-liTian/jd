package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageJsonDraft;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 页面JSON草稿 Repository
 * 对应 .NET: PageJsonDraftRepo
 */
@Repository
public class PageJsonDraftRepo extends SPMallBaseRepository<PageJsonDraft, Long> {

    /**
     * 修改页面JSON草稿状态
     * 对应 .NET: PageJsonDraftRepo.ModifyPageJsonStatus
     *
     * @param mallID   商场ID
     * @param pageId   页面ID
     * @param userName 操作人名称
     * @param userID   操作人ID
     * @return 是否成功
     */
    public boolean modifyPageJsonStatus(Long mallID, Long pageId, String userName, Long userID) {
        try {
            Query query = new Query();
            Criteria criteria = Criteria.where("MallID").is(mallID)
                    .and("PageID").is(pageId)
                    .and("Status").ne(99); // 排除已删除的

            query.addCriteria(criteria);

            Update update = new Update();
            update.set("Status", 99); // 标记为已删除
            update.set("UpdateTime", LocalDateTime.now());
            update.set("Updator", userName);
            update.set("UpdatorID", userID);

            getMongoTemplate().updateMulti(query, update, PageJsonDraft.class);
            return true;
        } catch (Exception e) {
            return false;
        }
    }

    /**
     * 根据页面ID列表查询草稿列表
     * 对应 .NET: PageJsonDraftRepo.GetPageJsonDraftList
     *
     * @param mallId     商场ID
     * @param pageIdList 页面ID列表
     * @return 草稿列表
     */
    public java.util.List<PageJsonDraft> findByMallIDAndPageIDIn(Long mallId, java.util.List<Long> pageIdList) {
        Query query = new Query();
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("PageID").in(pageIdList)
                .and("Status").ne(99); // 排除已删除的

        query.addCriteria(criteria);
        return getMongoTemplate().find(query, PageJsonDraft.class);
    }

    /**
     * 查询单条页面JSON草稿（V2，按 MallID + PageID + AppId 精确匹配）
     * 对应 .NET: PageJsonDraftRepo.GetV2(mallID, pageId, pageType, platForm, appId)
     *
     * @param mallId 商场ID
     * @param pageId 页面ID（草稿主表ID）
     * @param appId  小程序 AppId（可为 null）
     * @return 匹配的草稿JSON，不存在时返回 null
     */
    public PageJsonDraft getV2(Long mallId, Long pageId, String appId) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("PageID").is(pageId)
                .and("Status").ne(-1);

        if (appId != null && !appId.isEmpty()) {
            criteria = criteria.and("AppId").is(appId);
        }

        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, PageJsonDraft.class);
    }

    /**
     * 插入新的页面JSON草稿记录
     *
     * @param draft 草稿实体
     */
    public void insert(PageJsonDraft draft) {
       super.insert(draft);
    }
}

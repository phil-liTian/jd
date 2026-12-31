package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IndexMenuDraft;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 首页菜单草稿 Repository
 * 对应 .NET: IndexMenuDraftRepo
 */
@Repository
public class IndexMenuDraftRepo extends BaseETRepo<IndexMenuDraft, Long> {

    /**
     * 根据ID列表查询
     * 对应 .NET: IndexMenuDraftRepo.FindAllById
     *
     * @param ids ID列表
     * @return 菜单草稿列表
     */
    public List<IndexMenuDraft> findAllById(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return new ArrayList<>();
        }
        Query query = new Query(Criteria.where("_id").in(ids));
        return getMongoTemplate().find(query, IndexMenuDraft.class);
    }

    /**
     * 按商场ID和菜单ID列表查询
     * 对应 .NET: IndexMenuDraftRepo.GetMenuList(mallId, menuIdList)
     */
    public List<IndexMenuDraft> getMenuList(Long mallId, List<Long> menuIdList) {
        if (menuIdList == null || menuIdList.isEmpty()) {
            return new ArrayList<>();
        }
        Query query = new Query(Criteria.where("MallID").is(mallId).and("_id").in(menuIdList));
        return getMongoTemplate().find(query, IndexMenuDraft.class);
    }
}

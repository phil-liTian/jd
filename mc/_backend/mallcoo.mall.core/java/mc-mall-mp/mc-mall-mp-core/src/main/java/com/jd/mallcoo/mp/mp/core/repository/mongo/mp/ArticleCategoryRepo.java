package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPContentBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.content.ArticleCategory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 文章分类 Repository
 *
 * @author mallcoo
 */
@Repository
public class ArticleCategoryRepo extends SPContentBaseRepository<ArticleCategory, Long> {

    /** MongoDB 字段常量 */
    private static final String IS_HIDE = "IsHide";
    private static final String MALL_ID = "MallID";
    private static final String PARENT_ID = "ParentID";
    private static final String STATUS = "Status";
    private static final String SORT_NUM = "SortNum";

    /**
     * 查询分类列表（按排序号升序）
     *
     * @param mallID   商场ID
     * @param status   状态
     * @param parentId 父级ID
     * @param isHide   是否隐藏
     * @return 分类列表
     */
    public List<ArticleCategory> findListByMallIdAndStatusAndParentIdAndIsHide(
            Long mallID, Integer status, Long parentId, Boolean isHide) {
        Criteria criteria = Criteria.where(IS_HIDE).is(isHide)
                .and(MALL_ID).is(mallID)
                .and(PARENT_ID).is(parentId)
                .and(STATUS).is(status);

        Query query = Query.query(criteria).with(Sort.by(Sort.Order.asc(SORT_NUM)));
        return getMongoTemplate().find(query, getEntityClass());
    }
}

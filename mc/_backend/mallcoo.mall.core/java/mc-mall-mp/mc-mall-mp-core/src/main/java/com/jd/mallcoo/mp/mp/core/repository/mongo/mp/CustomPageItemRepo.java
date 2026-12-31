package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.CustomPageItem;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 自定义页面项 Repository
 * 对应 .NET: CustomPageItemRepo
 */
@Repository
public class CustomPageItemRepo extends BaseETRepo<CustomPageItem, Long> {

    /**
     * 根据商场ID、使用类型和状态查询
     */
    public List<CustomPageItem> findByMallIDAndUsedForTypeAndStatus(Long mallID, Integer usedForType, Integer status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("UsedForType").is(usedForType)
                .and("Status").is(status));
        return getMongoTemplate().find(query, CustomPageItem.class);
    }

    /**
     * 查询商场自定义组件源（通用 + 指定页面类型）
     * 对应 C#: customPageItemRepo.GetListAsync(t => t.MallID == mallID && (t.UsedForType == 0 || t.UsedForType == (int)pageType) && t.Status == Status.Normal)
     *
     * @param mallID    商场ID
     * @param pageType  当前页面类型 code（与 UsedForType==0 做 OR）
     * @param status    状态
     */
    public List<CustomPageItem> findSrcCustomListByPageType(Long mallID, Integer pageType, Integer status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .orOperator(
                        Criteria.where("UsedForType").is(0),
                        Criteria.where("UsedForType").is(pageType))
                .and("Status").is(status));
        return getMongoTemplate().find(query, CustomPageItem.class);
    }

    /**
     * 查询商场自定义组件源（排除微信小程序登录页类型）
     * 对应 C#: customPageItemRepo.GetListAsync(t => t.MallID == mallID && t.PageType != PageType.WxMiniLogin && t.Status == Status.Normal)
     */
    public List<CustomPageItem> findSrcCustomList(Long mallID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("PageType").ne(3)          // PageType != WxMiniLogin(3)
                .and("Status").is(Status.Normal.getCode()));
        return getMongoTemplate().find(query, CustomPageItem.class);
    }

    /**
     * 分页查询列表
     */
    public List<CustomPageItem> getList(Long id, Long mallID, String name, Integer status, String sf, String sd, int pageIndex, int pageSize) {
        Query query = buildQuery(id, mallID, name, status);
        
        String sortField = (sf != null && !sf.isEmpty()) ? sf : "ID";
        Sort.Direction direction = ("asc".equalsIgnoreCase(sd)) ? Sort.Direction.ASC : Sort.Direction.DESC;
        query.with(Sort.by(direction, sortField));
        
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查询总数
     */
    public long getCount(Long id, Long mallID, String name, Integer status) {
        Query query = buildQuery(id, mallID, name, status);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long id, Long mallID, String name, Integer status) {
        List<Criteria> criteriaList = new ArrayList<>();
        
        if (id != null && id > 0) {
            criteriaList.add(Criteria.where("ID").is(id));
        }
        if (mallID != null && mallID > 0) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        }
        if (name != null && !name.isEmpty()) {
            criteriaList.add(Criteria.where("Name").regex(name, "i"));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status));
        } else {
            criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        }
        
        Query query = new Query();
        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }
        return query;
    }

    /**
     * 根据ID查询（排除已删除）
     */
    public CustomPageItem getById(Long id) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("Status").ne(Status.Deleted.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据ID和状态查询
     */
    public CustomPageItem getByIdAndStatus(Long id, Integer status) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("Status").is(status);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 更新状态
     */
    public void updateStatus(Long id, Integer status, Long userId, String userName) {
        Criteria criteria = Criteria.where("ID").is(id)
                .and("Status").ne(Status.Deleted.getCode());
        Query query = Query.query(criteria);
        
        Update update = new Update()
                .set("Status", status)
                .set("UpdatorID", userId)
                .set("Updator", userName)
                .set("UpdateTime", java.time.LocalDateTime.now());
        
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 查询列表带排序
     */
    public List<CustomPageItem> getListByStatus(Integer status, String sortField, Sort.Direction direction) {
        Criteria criteria = Criteria.where("Status").is(status);
        Query query = Query.query(criteria);
        query.with(Sort.by(direction, sortField));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 批量插入
     */
    public void insertBatch(List<CustomPageItem> list) {
        super.insertBatch(list);
    }
}

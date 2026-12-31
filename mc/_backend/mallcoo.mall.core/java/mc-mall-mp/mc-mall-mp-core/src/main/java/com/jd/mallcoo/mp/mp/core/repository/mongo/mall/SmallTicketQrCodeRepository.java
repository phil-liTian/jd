package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.TemplateContent;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 小票二维码 Repository
 * 原 C#: SmallTicketQrCodeRepository
 * 异步仓储
 */
@Repository
public class SmallTicketQrCodeRepository extends SPMallBaseRepository<SmallTicketQrCode, Long> {

    public void insert(SmallTicketQrCode entity) {
        entity.setCreateTime(LocalDateTime.now());
        super.insert(entity);
    }

    public SmallTicketQrCode get(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public SmallTicketQrCode getByID(Long id) {
        return get(id);
    }

    public List<SmallTicketQrCode> getList(SmallTicketQrCode searchModel, List<Long> pointIDList, int skip, int pageSize) {
        Query query = buildSearchQuery(searchModel, pointIDList);
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.skip(skip).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(SmallTicketQrCode searchModel, List<Long> pointIDList) {
        Query query = buildSearchQuery(searchModel, pointIDList);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 分页查询小票二维码列表
     * 使用基类 {@link SPMallBaseRepository#getPageList} 统一处理分页逻辑
     *
     * @param searchModel 查询条件
     * @param pointIDList 关联投放点ID列表
     * @param pageIndex   页码（从1开始）
     * @param pageSize    每页记录数
     * @return 分页结果
     */
    public Pager<SmallTicketQrCode> getPageList(SmallTicketQrCode searchModel, List<Long> pointIDList,
                                                 int pageIndex, int pageSize) {
        Query query = buildSearchQuery(searchModel, pointIDList);
        return getPageList(query, pageIndex, pageSize, Sort.by(Sort.Direction.DESC, "_id"));
    }

    private Query buildSearchQuery(SmallTicketQrCode searchModel, List<Long> pointIDList) {
        List<Criteria> criteriaList = new ArrayList<>();
        
        if (searchModel.getMallID() != null) {
            criteriaList.add(Criteria.where("MallID").is(searchModel.getMallID()));
        }
        
        if (StringUtils.hasText(searchModel.getName())) {
            Pattern pattern = Pattern.compile(Pattern.quote(searchModel.getName()), Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("Name").regex(pattern));
        }
        
        if (pointIDList != null && !pointIDList.isEmpty()) {
            criteriaList.add(Criteria.where("_id").in(pointIDList));
        }
        
        Query query = new Query();
        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }
        return query;
    }

    public boolean modify(SmallTicketQrCode entity, Long userId, String userName) {
        Query query = new Query(Criteria.where("_id").is(entity.getId()));

        // 对齐 C# Modify_SmallTickQrCode：修改页只允许编辑回复内容，
        // 按 MessageType 分支只更新对应的回复字段，其他字段（跳转类型、投放、失效时间等）不动
        Update update = new Update().set("UpdateTime", LocalDateTime.now());

        if (entity.getMessageType() != null && entity.getMessageType() == 2) {
            // 小程序卡片：ReplyTitle + ReplyImg
            update.set("ReplyTitle", entity.getReplyTitle())
                  .set("ReplyImg", entity.getReplyImg());
        } else if (entity.getMessageType() != null && entity.getMessageType() == 3) {
            // 小程序文本消息：ReplyDesc
            update.set("ReplyDesc", entity.getReplyDesc());
        } else {
            // 图文消息（MessageType==1）：ReplyTitle + ReplyDesc + ReplyImg
            update.set("ReplyTitle", entity.getReplyTitle())
                  .set("ReplyDesc", entity.getReplyDesc())
                  .set("ReplyImg", entity.getReplyImg());
        }

        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    public boolean modifyTempContent(Long id, TemplateContent templateContent) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update().set("TemplateContent", templateContent);
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    /**
     * 回写投放ID（PICMID）
     * 对应 C#: smallTicketQrCodeRepo.ModifyPutID
     */
    public boolean modifyPutID(Long id, Long putInCouponManageID) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update().set("PICMID", putInCouponManageID);
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }
}

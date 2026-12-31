package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.TemplateContent;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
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
public class SmallTicketQrCodeRepository extends MallSPBaseRepository<SmallTicketQrCode, Long> {

    public void insert(SmallTicketQrCode entity) {
        entity.setCreateTime(LocalDateTime.now());
        getMongoTemplate().insert(entity);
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
        
        Update update = new Update()
                .set("Name", entity.getName())
                .set("DPType", entity.getDpType())
                .set("EndTime", entity.getEndTime())
                .set("MessageType", entity.getMessageType())
                .set("JumpApplet", entity.getJumpApplet())
                .set("ThirdAppID", entity.getThirdAppID())
                .set("ReplyTitle", entity.getReplyTitle())
                .set("ReplyDesc", entity.getReplyDesc())
                .set("ReplyImg", entity.getReplyImg())
                .set("JumpType", entity.getJumpType())
                .set("ThirdPartyID", entity.getThirdPartyID())
                .set("ThirdPartyName", entity.getThirdPartyName())
                .set("ThirdPartyTypeID", entity.getThirdPartyTypeID())
                .set("ThirdPartyUrl", entity.getThirdPartyUrl())
                .set("CardType", entity.getCardType())
                .set("JumpLink", entity.getJumpLink())
                .set("Points", entity.getPoints())
                .set("JumpContent", entity.getJumpContent())
                .set("STTID", entity.getSmallTicketTemplateID())
                .set("PTID", entity.getPaperTemplateID())
                .set("PICMID", entity.getPutInCouponManageID())
                .set("StoreCount", entity.getStoreCount())
                .set("EPCount", entity.getEpCount())
                .set("State", entity.getState())
                .set("UpdateTime", LocalDateTime.now());
        
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }

    public boolean modifyTempContent(Long id, TemplateContent templateContent) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update().set("TemplateContent", templateContent);
        return getMongoTemplate().findAndModify(query, update, getEntityClass()) != null;
    }
}

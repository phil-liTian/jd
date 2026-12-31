package com.jd.mallcoo.custom.mpcore.repository.mongo.jinguanghua;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.community.AuditArticleRequest;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardRefundOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.StoredCardOrderResponse;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.StoredCardRefundOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticle;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredRefundOrder;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class JGHStoredRefundOrderRepository extends BaseIDRepository<JGHStoredRefundOrder> {
    @Autowired
    private MongoTemplate mongoTemplate;


    public JGHStoredRefundOrder getStoredCardRefundOrderByID(long id) {
        /**
         * 根据id查询配置信息
         */
        JGHStoredRefundOrder entity = JGHStoredRefundOrder.CreateEntity(JGHStoredRefundOrder.class);
        entity.setId(id);
        return queryById(entity);

    }


    public Pager<StoredCardRefundOrderResponse> qryStoredCardRefundOrderListPage(GetStoredCardRefundOrderListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getOrderNo())) {
            criteria.and("OrderNo").is(req.getOrderNo());
        }

        Criteria endTime = new Criteria();
        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("RefundTime").gte(req.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("RefundTime").lte(req.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, StoredCardRefundOrderResponse.class);
    }

    public JGHStoredRefundOrder refundAuditPass(JGHStoredRefundOrder refundOrder){
        Update update = new Update();
        update.set("RefundOrderID", refundOrder.getRefundOrderID());
        update.set("Logs", refundOrder.getLogs());
        update.set("RefundStatus", refundOrder.getRefundStatus());
        update.set("RefundAmount", refundOrder.getRefundAmount());
        update.set("RefundAuditor", refundOrder.getRefundAuditor());
        update.set("RefundAuditStatus", refundOrder.getRefundAuditStatus());

        Query query = new Query(Criteria.where(DBConsts.ID).is(refundOrder.getId())
                .and(DBConsts.IS_DEL).ne(true));
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, JGHStoredRefundOrder.class);
    }

}

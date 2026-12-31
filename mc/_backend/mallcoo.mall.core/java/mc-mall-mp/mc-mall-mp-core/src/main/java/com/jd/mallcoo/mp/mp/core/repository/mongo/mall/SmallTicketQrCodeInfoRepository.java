package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class SmallTicketQrCodeInfoRepository extends SPMallBaseRepository<SmallTicketQrCodeInfo, String> {

    /**
     * 根据投放点ID获取二维码数量
     */
    public long getCountByPointId(Long pointID) {
        Query query = new Query(Criteria.where("DPID").is(pointID));
        return count(query);
    }

    /**
     * 插入单条记录
     */
    public void insert(SmallTicketQrCodeInfo entity) {
        entity.setCreateTime(LocalDateTime.now());
        super.insert(entity);
    }

    public boolean getCreateTimeByPointId(Long pointID, LocalDateTime time) {
        Query query = new Query(Criteria.where("DPID").is(pointID));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        SmallTicketQrCodeInfo info = get(query);
        if (info != null && info.getId() != null) {
            return info.getCreateTime().isBefore(time);
        }
        return false;
    }

    public boolean[] getByTicketIDIsDown(Long ticketID) {
        Query query = new Query(Criteria.where("STQCID").is(ticketID));
        long total = count(query);
        Query dlQuery = new Query(Criteria.where("STQCID").is(ticketID)
                .and("IsGeneratePDF").is(true));
        long dlCount = count(dlQuery);
        return new boolean[]{total > 0, dlCount > 0};
    }

    public List<SmallTicketQrCodeInfo> getByTicketID_IsDL(Long ticketID) {
        Query query = new Query(Criteria.where("STQCID").is(ticketID)
                .and("IsGeneratePDF").is(false));
        return getList(query);
    }

    /**
     * 统计可下载的二维码数量。
     *
     * @param ticketID        小票二维码ID
     * @param deliveryPointID 投放点ID，为0或null时统计全部投放点
     * @param onlyUndownloaded 是否只统计未生成过PDF的二维码
     * @return 可下载二维码数量
     */
    public long countAvailable(Long ticketID, Long deliveryPointID, boolean onlyUndownloaded) {
        Criteria criteria = Criteria.where("STQCID").is(ticketID);
        if (deliveryPointID != null && deliveryPointID > 0) {
            criteria.and("DPID").is(deliveryPointID);
        }
        if (onlyUndownloaded) {
            criteria.and("IsGeneratePDF").is(false);
        }
        return count(new Query(criteria));
    }

    public long[] getByDPIDAIsGeneTrue(Long deliveryPointID) {
        Query allQuery = new Query(Criteria.where("DPID").is(deliveryPointID));
        long allCount = count(allQuery);

        Query generatedQuery = new Query(Criteria.where("DPID").is(deliveryPointID)
                .and("IsGeneratePDF").is(true));
        long generatedCount = count(generatedQuery);

        return new long[]{allCount, generatedCount};
    }



    /**
     * 根据小票ID查询（同步）
     */
    public List<SmallTicketQrCodeInfo> getByTicketId(Long ticketID) {
        Query query = new Query(Criteria.where("STQCID").is(ticketID));
        return getList(query);
    }

    /**
     * 把下载的数据变为已下载（同步）
     */
    public boolean modifyIsGeneratePdf(List<String> idList) {
        Query query = new Query(Criteria.where("_id").in(idList));
        Update update = new Update().set("IsGeneratePDF", true);
        return updateMany(query, update) != null;
    }
}

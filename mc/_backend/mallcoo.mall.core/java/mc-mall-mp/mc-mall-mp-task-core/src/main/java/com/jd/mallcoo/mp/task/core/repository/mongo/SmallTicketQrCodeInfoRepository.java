package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class SmallTicketQrCodeInfoRepository extends MallSPBaseRepository<SmallTicketQrCodeInfo, String> {

    public Long getByPointId(Long pointID) {
        Query query = new Query(Criteria.where("deliveryPointID").is(pointID));
        return count(query);
    }

    public boolean getCreateTimeByPointId(Long pointID, LocalDateTime time) {
        Query query = new Query(Criteria.where("deliveryPointID").is(pointID));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        SmallTicketQrCodeInfo info = get(query);
        if (info != null && info.getId() != null) {
            return info.getCreateTime().isBefore(time);
        }
        return false;
    }

    public boolean[] getByTicketIDIsDown(Long ticketID) {
        Query query = new Query(Criteria.where("smallTicketQrCodeID").is(ticketID));
        long total = count(query);
        Query dlQuery = new Query(Criteria.where("smallTicketQrCodeID").is(ticketID)
                .and("isGeneratePDF").is(true));
        long dlCount = count(dlQuery);
        return new boolean[]{total > 0, dlCount > 0};
    }

    public List<SmallTicketQrCodeInfo> getByTicketID_IsDL(Long ticketID) {
        Query query = new Query(Criteria.where("smallTicketQrCodeID").is(ticketID)
                .and("isGeneratePDF").is(false));
        return getList(query);
    }

    public long[] getByDPIDAIsGeneTrue(Long deliveryPointID) {
        Query allQuery = new Query(Criteria.where("deliveryPointID").is(deliveryPointID));
        long allCount = count(allQuery);

        Query generatedQuery = new Query(Criteria.where("deliveryPointID").is(deliveryPointID)
                .and("isGeneratePDF").is(true));
        long generatedCount = count(generatedQuery);

        return new long[]{allCount, generatedCount};
    }



    /**
     * 根据小票ID查询（同步）
     */
    public List<SmallTicketQrCodeInfo> getByTicketId(Long ticketID) {
        Query query = new Query(Criteria.where("smallTicketQrCodeID").is(ticketID));
        return getList(query);
    }

    /**
     * 把下载的数据变为已下载（同步）
     */
    public boolean modifyIsGeneratePdf(List<String> idList) {
        Query query = new Query(Criteria.where("_id").in(idList));
        Update update = new Update().set("isGeneratePDF", true);
        return updateMany(query, update) != null;
    }
}

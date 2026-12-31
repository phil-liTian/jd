package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.contract.dto.ifs.ManZengDeduction;
import com.jd.mallcoo.custom.core.client.consume.ConsumeClient;
import com.jd.mallcoo.custom.core.client.consume.dto.GetConsumeByTradeIDRequest;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusGetRequest;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.repository.mongo.ifs.IFSManZengRuleRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ifs.ManzengFullGift_ReduRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.ManzengFullGift_Redu;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@Service
public class IFSManZengDeductionService extends ServiceBase {

    @Autowired
    private ConsumeClient consumeClient;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ManzengFullGift_ReduRepository manzengFullGift_reduRepository;
    @Autowired
    private IFSManZengRuleRepository ifsManZengRuleRepository;


    public boolean manzeng(ManZengDeduction request) {
        try {

            var count = ifsManZengRuleRepository.count(Criteria.where("MallID").is(request.MallID).and("IbrId").is(request.IBRID));
            if (count > 0) {
                return  true;
            }
            var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(request.MallID, "ManzengFullGift_Redu"));
            if (extConfig.getCode() == 1 && extConfig.getData() != null && "1".equals(extConfig.getData().getConfigValue())) {
                double Redu = 0;
                for (var x : request.SmallTicketList) {
                    var consumeResult = consumeClient.GetConsumeByTradeID(new GetConsumeByTradeIDRequest(x.MallID, x.InnerSerialID));
                    if (consumeResult.getCode() == 1) {
                        Redu += consumeResult.getData().Bonus;
                    }
                }
                var userBonus = clientUser.GetBonus(new BonusGetRequest(request.MallID, request.UserID));
                if (userBonus.getCode() == 1) {
                    if (userBonus.getData().TotleBonus < Redu) {
                        Redu = userBonus.getData().TotleBonus;
                    }
                }
                ManzengFullGift_Redu entity = ManzengFullGift_Redu.CreateEntity(ManzengFullGift_Redu.class);
                BeanUtils.copyProperties(request, entity);
                entity.setRedu(Redu);
                entity.setIsSuccess(false);
                if (Redu > 0) {
                    var reduResult = clientUser.ModifyVipBonus(new BonusPostRequest(request.MallID, request.UserID, -Redu, String.format("MZ%d_%d_%d_%d_%s", request.MallID, request.IARID, request.UserID, request.IBRID, LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"))), 1024, "用户参与满赠扣减积分", LocalDateTime.now(), request.UserID));
                    if (reduResult.getCode() == 1) {
                        entity.setIsSuccess(true);
                    }
                }
                manzengFullGift_reduRepository.saveEntity(entity);
            }
            return true;
        } catch (Exception exception) {
            return false;
        }
    }
}
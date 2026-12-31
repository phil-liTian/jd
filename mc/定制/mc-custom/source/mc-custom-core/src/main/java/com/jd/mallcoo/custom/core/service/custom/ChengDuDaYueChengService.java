package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.repository.mongo.xadyc.MQOpenOrBindingMallCardRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.MQOpenOrBindingMallCard;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;


@Service
public class ChengDuDaYueChengService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private MQOpenOrBindingMallCardRepository mqOpenOrBindingMallCardRepository;

    public Boolean openAndBindMallCard(MQOpenOrBindingMallCardModel request) {

        if(request.getSourceMallID() == 0 || request.getSourceMallID() == request.getMallID()){

            Criteria criteria = Criteria.where("MQID").is(request.getID()).and("UID").is(request.getUID()).and("MallID")
                    .is(request.getMallID());
            var config = mqOpenOrBindingMallCardRepository.queryOne(criteria);
            if(config == null)
            {
                MQOpenOrBindingMallCard model = ModelConverterUtil.toVo(request, MQOpenOrBindingMallCard.class);
                model.setId(0);
                model.setMallid(request.getMallID());
                model.setMqID(request.getID());
                model.setMqCreateTime(request.getCreateTime());
                model.setMqUpdateTime(request.getUpdateTime());
                mqOpenOrBindingMallCardRepository.saveEntity(model);
                return true;
            }
        }
        return false;
    }

}

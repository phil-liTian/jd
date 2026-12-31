package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.OpenUserQrCode;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

/**
 * 开启信息二维码仓储
 *
 * @author damon
 * @date 2020-08-14
 */
@Component
public class OpenUserQrCodeDao {

    private static final String ID = "id";
    private static final String MALL_ID = "MallId";
    private static final String QR_ID = "QrID";
    private static final String QR_CONTENT = "QrString";

    private static final Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 新增开启信息二维码信息
     *
     * @param openUserQrCode 要插入的开启信息二维码实体
     */
    public void insertOpenUserQrCode(@NonNull OpenUserQrCode openUserQrCode) {
        mongoTemplate.insert(openUserQrCode);
    }

    /**
     * 查询最新一条开启信息二维码数据
     *
     * @return
     */
    public OpenUserQrCode getLastOpenUserQrCode() {
        Query query = new Query().with(DEFAULT_SORT);
        OpenUserQrCode openUserQrCode = mongoTemplate.findOne(query, OpenUserQrCode.class);

        return openUserQrCode;
    }

    /**
     * 更新开启信息二维码信息
     *
     * @param id        主键id
     * @param mallId    商场id
     * @param qrId      二维码id
     * @param qrContent 二维码数据
     */
    public void updateOpenUserQrCode(long id, long mallId, String qrId, String qrContent) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update();
        update.set(MALL_ID, mallId);
        update.set(QR_ID, qrId);
        update.set(QR_CONTENT, qrContent);

        mongoTemplate.findAndModify(query, update, OpenUserQrCode.class);
    }
}

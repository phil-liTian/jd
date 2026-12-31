package com.jd.mallcoo.custom.mpcore.repository.mongo.xjzx;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.Collection;
import java.util.List;

/**
 * 新嘉中心 - 扫码升级二维码记录数据访问
 */
@Repository
public class XJZXQRUpgradeRecordRepository extends BaseRepository<XJZXQRUpgradeRecord> {

    /**
     * 批量插入记录
     */
    public void batchInsert(Collection<XJZXQRUpgradeRecord> records) {
        mongoTemplate.insertAll(records);
    }

    /**
     * 根据VCode查询记录
     */
    public XJZXQRUpgradeRecord getByVCode(String vCode) {
        Criteria criteria = Criteria.where("VCode").is(vCode);
        return mongoTemplate.findOne(new Query(criteria), XJZXQRUpgradeRecord.class);
    }

    /**
     * 根据配置ID获取所有记录
     */
    public List<XJZXQRUpgradeRecord> getByConfigId(long mallID, long configId, Boolean isUse) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("ConfigID").is(configId);
        if (isUse != null) {
            criteria = criteria.and("IsUse").is(isUse);
        }
        return mongoTemplate.find(new Query(criteria), XJZXQRUpgradeRecord.class);
    }
}
package com.jd.mallcoo.crm.common.sequence;

import com.jd.mallcoo.crm.common.sequence.repository.AutoIncrementRepository;
import com.jd.mallcoo.crm.pojo.AutoIncrement;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.HashMap;
import java.util.Map;
import java.util.Optional;

/**
 * @author zzc
 * 业务序列器
 */
@Service
public class AutoIncrementBiz {
    @Autowired
    private AutoIncrementRepository autoIncrementRepository;

    @Autowired
    private AutoIncrementBiz self;


    public Long getCardNo(Long memberPoolId) {
        return self.getMaxIdFromDB("member", "card_no", memberPoolId, IdTypeEnum.MEMBER_POOL);
    }

    public Long getUpdateVersion(Long bonusPollId) {
        return self.getMaxIdFromDB("bonus_clear_rule", "up_version", bonusPollId, IdTypeEnum.BONUS_POOL);
    }

    public Long getTradeID(Long projectId) {
        return self.getMaxIdFromDB("consume", "trade_id", projectId, IdTypeEnum.PROJECT);
    }

    public Long getRefId(Long projectId) {
        return self.getMaxIdFromDB("BonusHistoryUser_Manual", "ref_id", projectId, IdTypeEnum.PROJECT);
    }

    public Long getReturnBonusHistoryId(Long projectId) {
        return self.getMaxIdFromDB("return_bonus_history", "current_return_id", projectId, IdTypeEnum.PROJECT);
    }
    public Long getBonusHistoryAuditIndex(Long bonusPoolId) {
        return self.getMaxIdFromDB("bonus_history_user", "audit_index", bonusPoolId, IdTypeEnum.BONUS_POOL);
    }

    /**
     * @param tableName
     * @param fieldName
     * @param id
     * @param idType
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public Long getMaxIdFromDB(String tableName, String fieldName, Long id, IdTypeEnum idType) {
        Map<String, Object> map = new HashMap<>();
        map.put("tableName", tableName);
        map.put("fieldName", fieldName);
        map.put("businessId", id);
        map.put("businessType", idType.getCode());
        int rows = autoIncrementRepository.updateMaxId(map);
        if (rows == 0) {
            //并发时，新增自增表存在重复数据的bug
            //fix: 因为私有化没有redis，所以无法做RedissonClient分布式锁，采用创建唯一锁： collection_name ，field_name，business_type，business_id
            //alter table `auto_increment` add unique index unique_key(collection_name, field_name,business_id,business_type);
            AutoIncrement entity = new AutoIncrement();
            entity.setCollectionName(tableName);
            entity.setFieldName(fieldName);
            entity.setBusinessId(id);
            entity.setBusinessType(idType.getCode());
            entity.setMaxId(1L);
            autoIncrementRepository.insert(entity);
        }
        AutoIncrement entity = autoIncrementRepository.getMaxId(tableName, fieldName, id, idType.getCode());
        return Optional.ofNullable(entity).filter(p -> p != null).map(p -> p.getMaxId()).orElse(null);
    }
}
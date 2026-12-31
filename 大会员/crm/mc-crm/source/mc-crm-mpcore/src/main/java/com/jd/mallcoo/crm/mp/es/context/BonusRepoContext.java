package com.jd.mallcoo.crm.mp.es.context;

import com.jd.mallcoo.crm.mp.es.config.ElasticsearchConfig;
import com.jd.mallcoo.crm.mp.es.repository.ESBonusRepository;
import com.jd.mallcoo.crm.mp.repository.BonusRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * BonusRepository上下文，用于切换用户可用积分列表是查询mysql库，还是查询ES
 *
 * @author yuanchengman
 * @date 2023-01-05
 */
@Component
public class BonusRepoContext {
    @Autowired
    private ElasticsearchConfig esConfig;

    @Autowired
    private ESBonusRepository esBonusRepository;
    @Autowired
    private BonusRepository bonusRepository;

    public BonusRepository getInstance() {
        if (esConfig.isEnabled()) {
            return esBonusRepository;
        }

        return bonusRepository;
    }
}

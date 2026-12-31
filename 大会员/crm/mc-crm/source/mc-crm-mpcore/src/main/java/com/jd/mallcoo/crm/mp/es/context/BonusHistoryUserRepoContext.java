package com.jd.mallcoo.crm.mp.es.context;

import com.jd.mallcoo.crm.mp.es.config.ElasticsearchConfig;
import com.jd.mallcoo.crm.mp.es.repository.ESBonusHistoryUserRepository;
import com.jd.mallcoo.crm.mp.repository.BonusHistoryUserRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * BonusHistoryUserRepository上下文，用于切换是查询mysql库，还是查询ES
 *
 * @author yuanchengman
 * @date 2023-01-06
 */
@Component
public class BonusHistoryUserRepoContext {
    @Autowired
    private ElasticsearchConfig esConfig;

    @Autowired
    private ESBonusHistoryUserRepository esBonusHistoryUserRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;

    public BonusHistoryUserRepository getInstance() {
        //集团层、项目层均可走ES查询
        if (esConfig.isEnabled()) {
            return esBonusHistoryUserRepository;
        }

        return bonusHistoryUserRepository;
    }
}

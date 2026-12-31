package com.jd.mallcoo.crm.mp.es.context;

import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.es.config.ElasticsearchConfig;
import com.jd.mallcoo.crm.mp.es.repository.ESConsBonusHistoryRepository;
import com.jd.mallcoo.crm.mp.repository.ConsBonusHistoryRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * ConsBonusHistoryRepository上下文，用于切换是查询mysql库，还是查询ES
 *
 * @author yuanchengman
 * @date 2023-01-06
 */
@Component
public class ConsBonusHistoryRepoContext {
    @Autowired
    private ElasticsearchConfig esConfig;

    @Autowired
    private ESConsBonusHistoryRepository esConsBonusHistoryRepository;
    @Autowired
    private ConsBonusHistoryRepository consBonusHistoryRepository;

    public ConsBonusHistoryRepository getInstance(ConsBonusHistoryPageQueryParam param) {
        if (esConfig.isEnabled() && isEs(param)) {
            return esConsBonusHistoryRepository;
        }

        return consBonusHistoryRepository;
    }

    /**
     * 根据查询条件判断是否查ES
     *
     * @param param
     * @return
     */
    private boolean isEs(ConsBonusHistoryPageQueryParam param) {
        //集团层、项目层均可走ES查询
        return true;
    }
}

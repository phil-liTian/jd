package com.jd.mallcoo.crm.mp.es.context;

import com.jd.mallcoo.crm.mp.domain.GradeRecordSimplePageQueryParam;
import com.jd.mallcoo.crm.mp.es.config.ElasticsearchConfig;
import com.jd.mallcoo.crm.mp.es.repository.ESGradeRecordRepository;
import com.jd.mallcoo.crm.mp.repository.GradeRecordRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * GradeRecordRepository上下文，用于切换是查询mysql库，还是查询ES
 *
 * @author yuanchengman
 * @date 2023-01-05
 */
@Component
public class GradeRecordRepoContext {
    @Autowired
    private ElasticsearchConfig esConfig;

    @Autowired
    private ESGradeRecordRepository esGradeRecordRepository;
    @Autowired
    private GradeRecordRepository gradeRecordRepository;

    public GradeRecordRepository getInstance(GradeRecordSimplePageQueryParam param) {
        if (esConfig.isEnabled() && isEs(param)) {
            return esGradeRecordRepository;
        }

        return gradeRecordRepository;
    }

    /**
     * 根据查询条件判断是否查ES
     *
     * @param param
     * @return
     */
    private boolean isEs(GradeRecordSimplePageQueryParam param) {
        //一期：集团层从ES查，项目层从mysql查
        if (param.getProjectId() != null) {
            return false;
        }

        return true;
    }
}

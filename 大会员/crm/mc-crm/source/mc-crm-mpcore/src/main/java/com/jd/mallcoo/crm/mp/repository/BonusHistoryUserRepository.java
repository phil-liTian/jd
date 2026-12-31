package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserAuditPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserWrapper;
import com.jd.mallcoo.crm.mp.export.BonusHistoryUserExport;
import com.jd.mallcoo.crm.mp.repository.dao.BonusHistoryUserMapper;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class BonusHistoryUserRepository extends ServiceImpl<BonusHistoryUserMapper, BonusHistoryUser> {

    @Resource
    private BonusHistoryUserMapper mapper;

    public long selectCountWrapper(BonusHistoryUserPageQueryParam param) {
        return mapper.selectCountWrapper(param);
    }

    public List<BonusHistoryUserWrapper> selectPageWrapper(BonusHistoryUserPageQueryParam param) {
        List<BonusHistoryUserWrapper> list = mapper.selectPageWrapper(param);
        return list.stream().sorted(Comparator.comparing(BonusHistoryUserWrapper::getId).reversed()).collect(Collectors.toList());
    }

    public List<BonusHistoryUserExport> selectDownloadList(BonusHistoryUserPageQueryParam param) {
        return mapper.selectDownloadList(param);
    }

    public long selectDownloadCount(BonusHistoryUserPageQueryParam param) {
        return mapper.selectDownloadCount(param);
    }

    public long selectAuditCount(BonusHistoryUserAuditPageQueryParam param) {
        return mapper.selectAuditCount(param);
    }

    public List<BonusHistoryUser> selectAuditList(BonusHistoryUserAuditPageQueryParam param) {
        return mapper.selectAuditList(param);
    }

    public BonusHistoryUser selectById(Long id) {
        return mapper.selectById(id);
    }

    public BonusHistoryUser selectOneByRefId(Long projectId, String refId) {
        return mapper.selectOneByRefId(projectId, refId);
    }
}

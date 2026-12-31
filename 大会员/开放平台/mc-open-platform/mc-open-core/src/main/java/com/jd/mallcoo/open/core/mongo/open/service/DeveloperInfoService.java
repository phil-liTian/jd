package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.service.GetDeveloperInfoListPageRequest;
import com.jd.mallcoo.open.contract.service.GetDeveloperInfoListRequest;
import com.jd.mallcoo.open.contract.service.dto.DeveloperInfoDTO;
import com.jd.mallcoo.open.contract.service.dto.DeveloperInfoSimDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mongo.open.mapper.DeveloperInfoMapper;
import com.jd.mallcoo.open.repository.open.DeveloperInfoRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperInfo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 开发者管理
 *
 * @author zhangzhiheng19
 */
@Service
public class DeveloperInfoService {

    @Autowired
    private DeveloperInfoRepository developerInfoRepository;

    /**
     * 查询分页列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<DeveloperInfoSimDTO>> getPageList(GetDeveloperInfoListPageRequest request) {

        var pager = developerInfoRepository.pageList(request);
        var data = DeveloperInfoMapper.INSTANCE.toDeveloperInfoPager(pager);
        return BizResultBuilder.Success(data);
    }

    /**
     * 查询开发者下拉列表
     *
     * @param request
     * @return
     */
    public BizResult<List<DeveloperInfoSimDTO>> getList(GetDeveloperInfoListRequest request) {

        var list = developerInfoRepository.findList(request);
        var data = DeveloperInfoMapper.INSTANCE.toDeveloperInfoList(list);
        return BizResultBuilder.Success(data);
    }

    /**
     * 查询开发者列表
     *
     * @param devId
     * @return
     */
    public List<DeveloperInfo> getDevList(Long devId) {

        return developerInfoRepository.findListById(devId);
    }

    /**
     * 查询详情
     *
     * @param id
     * @return
     */
    public BizResult<DeveloperInfoDTO> getDetail(long id) {

        var developerInfo = developerInfoRepository.getById(id);

        if (developerInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var result = DeveloperInfoMapper.INSTANCE.toDeveloperInfoDTO(developerInfo);
        return BizResultBuilder.Success(result);
    }

}

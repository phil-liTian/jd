package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.GetApiLogListPageRequest;
import com.jd.mallcoo.open.contract.mpapi.GetApiReactionLogListPageRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiLogListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiReactionLogListDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiLogMapper;
import com.jd.mallcoo.open.repository.open.ext.ApiLogRepository;
import com.jd.mallcoo.open.repository.open.ApiReactionLogRepository;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReactionLog;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author zhangzhiheng19
 */
@Service
public class ApiLogService {

    @Autowired
    private ApiLogRepository apiLogRepository;

    @Autowired
    private ApiReactionLogRepository apiReactionLogRepository;

    @Autowired
    private ApiReactionRepository apiReactionRepository;

    /**
     * 查询分页列表-开放平台api日志
     *
     * @param request
     * @return
     */
    public BizResult<Pager<ApiLogListDTO>> getPageList(GetApiLogListPageRequest request) {

        var pager = apiLogRepository.pageList(request);
        var data = ApiLogMapper.INSTANCE.toApiLogListDTO(pager);
        return BizResultBuilder.Success(data);
    }

    /**
     * 查询分页列表-开放平台回调/通知日志
     *
     * @param request
     * @return
     */
    public BizResult<Pager<ApiReactionLogListDTO>> getReactionPageList(GetApiReactionLogListPageRequest request) {

        var pager = apiReactionLogRepository.pageList(request);

        if (!CollectionUtils.isEmpty(pager.getData())) {
            List<ApiReactionLogListDTO> resultList = new ArrayList<>(pager.getData().size());
            var idList = pager.getData().stream().map(ApiReactionLog::getRefId).collect(Collectors.toList());
            var apiReactionList = apiReactionRepository.findListByIds(idList);
            pager.getData().forEach(apiReactionLog -> {
                var dto = ApiLogMapper.INSTANCE.toApiReactionLogListDTO(apiReactionLog);
                var apiReaction = apiReactionList.stream().filter(t -> t.getId() == apiReactionLog.getRefId()).findFirst().orElse(new ApiReaction());
                dto.setUrl(StringUtils.hasLength(apiReaction.getBizCallbackUrl()) ? apiReaction.getBizCallbackUrl() : apiReaction.getCallbackUrl());
                // 回调
                if (request.getType() == 0) {
                    dto.setOpenUrl(apiReaction.getOpenApiUrl());
                }
                resultList.add(dto);
            });

            var data = new Pager<>(pager.getPageIndex(), pager.getPageSize(), pager.getTotalCount(), resultList);
            return BizResultBuilder.Success(data);
        }

        return BizResultBuilder.Success(ApiLogMapper.INSTANCE.toApiReactionLogListDTO(pager));
    }
}

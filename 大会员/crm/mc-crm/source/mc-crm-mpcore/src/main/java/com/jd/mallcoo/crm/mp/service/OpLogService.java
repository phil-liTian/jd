package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.mp.contract.request.OpLogCustomDiffRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpLogDefaultDiffRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpLogPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpLogDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-09-14
 */
public interface OpLogService {

    /**
     * 是否是云部署
     *
     * @return
     */
    public boolean isCloudDeploy();

    /**
     * 查询操作日志详情
     *
     * @param id 操作日志id
     * @return
     */
    public OpLogDTO getDetail(@NotBlank @NotNull String id);

    /**
     * 分页查询操作日志列表
     *
     * @param request
     * @return
     */
    public Page<OpLogDTO> getPageList(@NotNull OpLogPageRequest request);

    /**
     * 查询指定的日志详情及前一条日志详情
     *
     * @param request
     * @return
     */
    public List<OpLogDTO> getDefaultDiff(@NotNull OpLogDefaultDiffRequest request);

    /**
     * 查询指定的两条日志详情
     *
     * @param request
     * @return
     */
    public List<OpLogDTO> getCustomDiff(OpLogCustomDiffRequest request);
}
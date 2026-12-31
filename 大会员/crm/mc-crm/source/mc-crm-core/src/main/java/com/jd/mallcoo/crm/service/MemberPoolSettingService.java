package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.contract.request.GetFiscalYearTimeRequest;
import com.jd.mallcoo.crm.contract.response.dto.GetFiscalYearTimeDTO;
import com.jd.mallcoo.crm.contract.response.dto.MemberPoolConfigDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.objmapping.MemberPoolConfigMapping;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.repository.MemberPoolConfigRepository;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;

@Service
public class MemberPoolSettingService {
    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private ProjectRepository projectRepository;

    /**
     * 返回本财年计算时间接口
     */
    public BizResult<GetFiscalYearTimeDTO> getFiscalYearTime(GetFiscalYearTimeRequest request) {
        BizResult<GetFiscalYearTimeDTO> result = new BizResult<>();
        BusinessPool memberPoolItem = businessPoolRepository.SelectOne(request.getMemberPoolId());
        if (memberPoolItem == null) {
            result.setBizCode(BizCodeEnum.BUSINESS_POOL_NOT_EXIST.getCode());
            result.setMsg(BizCodeEnum.BUSINESS_POOL_NOT_EXIST.getDesc());
            return result;
        }


        MemberPoolConfig mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(request.getMemberPoolId());
        if (mallcardsetting == null) {
            result.setBizCode(BizCodeEnum.DATA_IS_NULL.getCode());
            result.setMsg("未设置财年时间");
            return result;
        }


        var myStartTime = request.getCurrentTime().toLocalDate().atTime(0, 0, 0);
        //月初（1号）
        LocalDateTime currentTime = myStartTime.plusDays(1 - myStartTime.getDayOfMonth());
        LocalDateTime startTime = currentTime.plusMonths((mallcardsetting.getFiscalStartMonth() - currentTime.getMonth().getValue()));
        if (startTime.isAfter(request.getCurrentTime())) {
            startTime = startTime.plusYears(-1);
        }
        LocalDateTime endTime = startTime.plusYears(1);

        GetFiscalYearTimeDTO dto = new GetFiscalYearTimeDTO();
        dto.setFiscalYearStartTime(startTime);
        dto.setFiscalYearEndTime(endTime);

        result.setData(dto);

        return result;
    }

    /**
     * 获取会员池设置
     *
     * @param projectId 项目Id
     * @return
     */
    public BizResult<MemberPoolConfigDTO> getByProjectId(Long projectId) {
        Project project = projectRepository.getMallById(projectId);
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolIdFromCache(project.getMemberPoolId());

        MemberPoolConfigDTO dto = MemberPoolConfigMapping.INSTANCE.toDTO(memberPoolConfig);
        return new BizResult<>(dto);
    }
}

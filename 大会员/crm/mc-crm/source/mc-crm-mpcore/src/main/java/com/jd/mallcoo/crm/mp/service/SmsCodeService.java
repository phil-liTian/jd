package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.contract.request.ChangeUserMobileCheckRequest;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.SmsCodeBizService;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.contract.request.SmsCodePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.SmsCodeWrapper;
import com.jd.mallcoo.crm.mp.objmapping.SmsCodeMapping;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.SmsCodeRepository;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.SmsCode;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.*;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
@Service
public class SmsCodeService {

    private static final Logger logger = LoggerFactory.getLogger(UserService.class);

    @Resource
    private SmsCodeBizService smsCodeBizService;

    @Resource
    private SmsCodeRepository smsCodeRepository;

    @Resource
    private CrmServiceApi crmServiceApi;

    @Autowired
    private ProjectRepository projectRepository;

    public BizResult<Boolean> sendSmsCode(Long groupId, Long projectId, String mobile, Integer smsType) {

        // 调用openapi 校验手机号是否可用
        ChangeUserMobileCheckRequest checkRequest = new ChangeUserMobileCheckRequest();
        checkRequest.groupId = groupId;
        checkRequest.projectId = Optional.ofNullable(projectId).orElse(0L);
        checkRequest.mobile = mobile;
        try {
            ResultVO<BizResult<Boolean>> mobileCheckResult = crmServiceApi.changeUserMobileCheck(checkRequest);
            if (mobileCheckResult.code != 1) {
                throw new BizException(mobileCheckResult.code, mobileCheckResult.msg);
            }
            if (mobileCheckResult.data.bizCode != 1 || !mobileCheckResult.data.data) {
                throw new BizException(mobileCheckResult.data.bizCode, mobileCheckResult.data.msg);
            }
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.error("ChangeUserMobileCheckError", e.getMessage());
            throw new BizException(MpBizCodeEnum.CHANGE_MOBILE_ERROR_WITH_OPEN_API);
        }

        boolean success = smsCodeBizService.sendSmsCode(groupId, checkRequest.projectId, mobile, smsType);
        return new BizResult(success);
    }

    public BizResult verifySmsCode(Long groupId, String mobile, String code, Integer smsType) {
        return smsCodeBizService.verifySmsCode(groupId, mobile, code, smsType);
    }

    public Page<SmsCodeWrapper> getPageList(SmsCodePageQueryRequest request) {
        Page<SmsCode> pageData = smsCodeRepository.getPageList(request.getGroupId(), request.getProjectId(),
                request.getMobile(), request.getPageIndex(), request.getPageSize());

        Map<Long, String> projectNameMap = new HashMap<>();

        List<SmsCodeWrapper> wrappers = new ArrayList<>();
        List<SmsCode> list = pageData.getList();
        if (!CollectionUtils.isEmpty(list)) {
            for (SmsCode smsCode : list) {
                SmsCodeWrapper wrapper = SmsCodeMapping.INSTANCE.toWrapper(smsCode);
                if (smsCode.getProjectId() > 0L) {
                    String projectName;
                    if (projectNameMap.containsKey(smsCode.getProjectId())) {
                        projectName = projectNameMap.get(smsCode.getProjectId());
                    } else {
                        Project project = projectRepository.selectById(smsCode.getProjectId());
                        projectName = project == null ? null : project.getPjName();
                        projectNameMap.put(smsCode.getProjectId(), projectName);
                    }
                    wrapper.setProjectName(projectName);
                }
                wrappers.add(wrapper);
            }
        }

        return new Page<>(pageData.getPageIndex(), pageData.getPageSize(), pageData.getTotalCount(), wrappers);
    }
}

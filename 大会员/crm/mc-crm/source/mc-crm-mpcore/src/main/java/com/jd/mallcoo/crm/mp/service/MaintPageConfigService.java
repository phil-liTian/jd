package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.crm.enums.CodeEnum;
import com.jd.mallcoo.crm.mp.contract.request.MaintCheckRequest;
import com.jd.mallcoo.crm.mp.repository.MaintPageConfigRepository;
import com.jd.mallcoo.crm.pojo.MaintPageConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.pms.contract.client.PMSServiceClient;
import com.jd.mallcoo.pms.contract.mpapi.dto.MaintSimDTO;
import com.jd.mallcoo.pms.contract.service.GetMaintRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-03-22
 */
@Service
public class MaintPageConfigService {
    @Autowired
    private MaintPageConfigRepository repository;

    @Autowired
    private PMSServiceClient pmsServiceClient;

    @Value("${pms.enable:false}")
    private boolean pmsEnable;

    /**
     * 锁控检查
     *
     * @param request
     * @return
     */
    public ResultVO<?> checkMaint(MaintCheckRequest request) {
        //未启用销控时，返回true
        if (!pmsEnable) {
            return new ResultVO<>();
        }

        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user == null || user.getUserType() == 1) {
            //内部用户不销控
            return new ResultVO<>();
        }

        List<MaintPageConfig> configs = repository.getList(request.getPageRoute());
        if (CollUtil.isEmpty(configs)) {
            return new ResultVO<>();
        }

        if ((request.getGroupId() == null || request.getGroupId() == 0L) && (request.getProjectId() == null || request.getProjectId() == 0L)) {
            return new ResultVO<>();
        }

        for (MaintPageConfig config : configs) {
            //按优先级去调用销控接口，查询维保记录
            GetMaintRequest pmsRequest = new GetMaintRequest();
            pmsRequest.setProdCode(config.getProdCode());
            pmsRequest.setMallId(request.getProjectId());
            pmsRequest.setGroupId(request.getGroupId());
            pmsRequest.setProjectId(request.getProjectId());

            ResultVO<BizResult<MaintSimDTO>> resultVO = pmsServiceClient.getMaintInfo(pmsRequest);
            if (resultVO.code == CodeEnum.Success.getCode()) {
                if (resultVO.data.getBizCode() == CodeEnum.Success.getCode()) {
                    MaintSimDTO dto = resultVO.data.data;
                    if (dto == null) {
                        continue;
                    }

                    //1是正常可用，其余值皆为不可用状态  2是已过期，3是已禁用
                    if (dto.getProdStatus() == 2) {
                        return new ResultVO<>(CodeEnum.PMS_FAILED.getCode(), "维保已过期");
                    }
                    if (dto.getProdStatus() == 3) {
                        return new ResultVO<>(CodeEnum.PMS_FAILED.getCode(), "您尚未开通此功能");
                    }
                    if (dto.getProdStatus() == 1) {
                        return new ResultVO<>();
                    }
                }
            }
        }

        return new ResultVO<>(CodeEnum.PMS_FAILED.getCode(), "您尚未开通此功能");
    }
}

package com.jd.mallcoo.open.api.web.service.user;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.CheckTokenModel;
import com.jd.mallcoo.open.repository.open.ext.OAuthTokenRepository;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OAuthToken;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Duration;
import java.time.LocalDateTime;

/**
 * 权限服务实现类（对应 C# AuthorityService.CheckToken）
 *
 * @author converted from C#
 */
@Slf4j
@Service
public class AuthorityService {

    @Autowired
    private OAuthTokenRepository oAuthTokenRepository;

    
    public APIResponse<CheckTokenModel> checkToken(String userToken) {
        APIResponse<CheckTokenModel> result = new APIResponse<>();

        // 查询Token是否存在
        OAuthToken oat = oAuthTokenRepository.getByToken(userToken);
        if (oat == null) {
            result.setCode(ClientCode.TOKEN_ERROR.getCode());
            result.setMessage(ClientCode.TOKEN_ERROR.getDescription());
            return result;
        }

        if (oat.getStatus() != StatusEnum.Normal.getCode()) {
            result.setCode(ClientCode.TOKEN_ERROR.getCode());
            result.setMessage(ClientCode.TOKEN_ERROR.getDescription());
            return result;
        }

        LocalDateTime endTime = oat.getEndTime();
        if (endTime == null) {
            result.setCode(ClientCode.TOKEN_EXPIRED.getCode());
            result.setMessage(ClientCode.TOKEN_EXPIRED.getDescription());
            return result;
        }

        long remainingMinutes = Duration.between(LocalDateTime.now(), endTime).toMinutes();
        // 判断Token是否已经过期
        if (remainingMinutes < 1) {
            result.setCode(ClientCode.TOKEN_EXPIRED.getCode());
            result.setMessage(ClientCode.TOKEN_EXPIRED.getDescription());
            return result;
        }

        result.setCode(ClientCode.SUCCESS.getCode());
        result.setMessage(ClientCode.SUCCESS.getDescription());
        CheckTokenModel data = new CheckTokenModel();
        data.setDevID(oat.getDevId());
        data.setEndTime(remainingMinutes);
        data.setProjectID(oat.getProjectId());
        data.setType(oat.getType());
        data.setUserID(oat.getUserId());
        data.setUserToken(oat.getUserToken());
        result.setData(data);
        return result;
    }
}

package com.jd.mallcoo.custom.core.service.sendchannel;

import com.jd.mallcoo.custom.core.service.sendchannel.dto.SendParamDto;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.SendResultDto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/17 10:47
 * @desc : 文件描述
 */
public interface ISendProvider {
    String parameterCheck(String input);

    SendResultDto send(SendParamDto sendParam);
}

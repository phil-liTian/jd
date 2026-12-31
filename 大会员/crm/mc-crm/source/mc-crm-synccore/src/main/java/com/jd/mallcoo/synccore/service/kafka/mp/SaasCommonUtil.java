package com.jd.mallcoo.synccore.service.kafka.mp;

import java.time.LocalDateTime;
import java.time.ZoneId;
import java.util.Date;

/**
 * @author wangchongfei
 * @date 2021/7/23 11:02
 */
public class SaasCommonUtil {

    /**
     * 获取bizStatus
     *  //BizStatus逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     *  //Status状态 -1 删除 0 禁用 1 正常
     * @param status
     * @return
     */
    public static Integer getBizStatus(Integer status) {
       if(status==-1)
       {
           return 3;
       }
       else if(status==0)
       {
           return 2;
       }
       else if(status==1)
       {
           return 1;
       }
       else{
           return 0;
       }
    }
}

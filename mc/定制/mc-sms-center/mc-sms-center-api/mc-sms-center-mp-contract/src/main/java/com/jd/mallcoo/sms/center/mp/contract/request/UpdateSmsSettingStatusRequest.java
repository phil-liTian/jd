package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.sms.center.mp.contract.base.IdStringBaseRequest;

/**
 * @author lxq
 * @date 2023-06-01
 */
public class UpdateSmsSettingStatusRequest extends IdStringBaseRequest {
      /**
       * -1:冻结
       * 0:正常
       * -2:删除
       */
      @JsonProperty("Status")
      private Integer status;

      public Integer getStatus() {
            return status;
      }

      public void setStatus(Integer status) {
            this.status = status;
      }
}

package com.jd.mallcoo.cardvoucher.client.hangfire.response.hangfire;


import com.jd.mallcoo.rpc.rest.entity.ResultVO;

/**
 * @author wangchongfei
 * @date 2021/6/11 15:12
 */
public class JobResponse<T> extends ResultVO {

    public JobResponse() {

    }

    public JobResponse(String msg) {
        this.msg = msg;
    }

    public JobResponse ok(String msg) {
        this.msg = msg;
        return this;
    }

    public JobResponse bad(String msg) {
        this.code = -1;
        this.msg = msg;
        return this;
    }

}

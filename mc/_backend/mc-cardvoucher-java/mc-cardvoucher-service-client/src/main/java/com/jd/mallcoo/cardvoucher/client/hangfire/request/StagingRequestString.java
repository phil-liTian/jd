package com.jd.mallcoo.cardvoucher.client.hangfire.request;

/**
 * @author yuanchengman
 * @date 2022-05-30
 */
public class StagingRequestString extends StagingRequest<String> {
    //跟沈杰确认可去掉，加了会报错：Unable to convert com.jd.mallcoo.localize.cardvoucher.common.apidto.hangfire.request.StagingRequestString@4befd794 to RequestBody (parameter #1)
    /*public StagingRequestString() {
        initHeader();
    }*/

}

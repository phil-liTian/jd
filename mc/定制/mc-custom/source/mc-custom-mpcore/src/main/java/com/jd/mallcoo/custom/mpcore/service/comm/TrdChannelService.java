package com.jd.mallcoo.custom.mpcore.service.comm;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.trdchannel.ChannelDescriptionResponse;
import com.jd.mallcoo.custom.mp.contract.dto.trdchannel.EditMallMethodsConfigRequest;
import com.jd.mallcoo.custom.mp.contract.dto.trdchannel.GetMallMethodsConfigResponse;
import com.jd.mallcoo.custom.mp.contract.dto.trdchannel.TrdMallMethodsConfigResponse;
import com.jd.mallcoo.custom.mp.contract.dto.wushang.ActivityCodeListResponse;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

@Service
public class TrdChannelService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;

    public List<ChannelDescriptionResponse> GetChannelDescriptions(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("_GetChannelDescriptions");
            setArgs(new ArrayList<>());
        }});
        if(resp.getCode()!=1){
            throw new BizException(resp.getCode(),resp.getMessage());
        }
        return resp.getFormatData(List.class, ChannelDescriptionResponse.class);
    }

    public Pager<GetMallMethodsConfigResponse> GetMallMethodsConfigs(BasePageRequestV2 request) {
        if(request.getMallID()==null){
            request.setMallID(0L);
        }
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("_GetMallMethodsConfigs");
            setArgs(new ArrayList<>() {{
                add(request.getMallID() + "");
                add(request.getPageIndex() + "");
                add(request.getPageSize() + "");
            }});
        }});
        if(resp.getCode()!=1){
            throw new BizException(resp.getCode(),resp.getMessage());
        }
       var data= JsonUtil.parseObject(resp.getData(), TrdMallMethodsConfigResponse.class);

        return new Pager<>(request.getPageIndex(),request.getPageSize(),data.getItem1(),data.getItem2());
    }

    public GetMallMethodsConfigResponse GetMallMethodsConfig(IdRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("_GetMallMethodsConfig");
            setArgs(new ArrayList<>() {{
                add(request.getId() + "");
            }});
        }});
        if(resp.getCode()!=1){
            throw new BizException(resp.getCode(),resp.getMessage());
        }
        return JsonUtil.parseObject(resp.getData(), GetMallMethodsConfigResponse.class);
    }


    public Boolean EditMallMethodsConfig(EditMallMethodsConfigRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("_EditMallMethodsConfig");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.serialize(request));
            }});
        }});
        if(resp.getCode()!=1){
            throw new BizException(resp.getCode(),resp.getMessage());
        }
        return "true".equals(resp.getData());
    }

    public Boolean DelMallMethodsConfig(IdRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("_DelMallMethodsConfig");
            setArgs(new ArrayList<>() {{
                add(request.getId() + "");
            }});
        }});
        if(resp.getCode()!=1){
            throw new BizException(resp.getCode(),resp.getMessage());
        }
        return JsonUtil.parseObject(resp.getData(), Boolean.class);
    }
}

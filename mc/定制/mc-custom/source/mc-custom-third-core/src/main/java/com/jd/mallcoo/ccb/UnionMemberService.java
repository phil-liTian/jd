package com.jd.mallcoo.ccb;

import com.ccb.alibaba.fastjson.JSON;
import com.ccb.alibaba.fastjson.JSONObject;
import com.ccb.sdk.CCBSDK;
import com.ccb.sdk.Config;
import com.jd.mallcoo.ccb.model.MemberCreateModel;
import com.jd.mallcoo.ccb.model.MemberCreateOrQueryResult;
import com.jd.mallcoo.ccb.model.MemberQueryModel;
import com.jd.mallcoo.ccb.util.ConfigUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.InitializingBean;
import org.springframework.stereotype.Service;

import java.net.URL;
import java.util.UUID;

@Service
public class UnionMemberService {

    /**
     * 联合会员创建
     * @param request
     * @return
     */
    public BizResult<String> unionMemberCreate(MemberCreateModel request)
    {
        String headJson = "{\"Rqs_Jrnl_No\":\""+UUID.randomUUID().toString()+"\"}";
        String dataJson = "{\"Tokn_Inf_ID\":\""+request.getTokn_Inf_ID()+"\"," +
                "\"Prtn_Mbsh_ID\":\""+request.getPrtn_Mbsh_ID()+"\",\"Prtn_Chnl_ID\":" +
                "\""+request.getPrtn_Chnl_ID()+"\"," +
                "\"TFT_ID\":{\"LgnID\":\""+request.getTFT_ID().getLgnID()+"\"," +
                "\"Land_TpCd\":\""+request.getTFT_ID().getLand_TpCd()+"\"}}";
        try {
            var response = CCBSDK.send("LifeSvc","AppUsrInfAcsDgtlAcctSvc",
                    "UserInfoRegisterForThirdParty", headJson,dataJson);
            var result = JSON.parseObject(response, MemberCreateOrQueryResult.class);
            return new BizResult(result.getHead().getSYS_TX_STATUS().equals("00")?1:0,
                    result.getHead().getTxn_Rsp_Inf(),result.getData()!=null?result.getData().getSvAr_ID():"");
        } catch (Exception e) {
            return new BizResult<>(0,e.getMessage());
        }

    }

    /**
     * 联合会员查询
     * @param request
     * @return
     */
    public BizResult<String> unionMemberQuery(MemberQueryModel request)
    {
        String headJson = "{\"Rqs_Jrnl_No\":\""+UUID.randomUUID().toString()+"\"}";
        String dataJson = "{\"Tokn_Inf_ID\":\""+request.getTokn_Inf_ID()+"\"," +
                "\"Prtn_Mbsh_ID\":\""+request.getPrtn_Mbsh_ID()+"\",\"Cst_Id_MtdCd\":" +
                "\""+request.getCst_Id_MtdCd()+"\"," +
                "\"TFT_ID\":{\"LgnID\":\""+request.getTFT_ID().getLgnID()+"\"," +
                "\"Land_TpCd\":\""+request.getTFT_ID().getLand_TpCd()+"\","+
                "\"Prtn_Chnl_ID\":\""+request.getTFT_ID().getPrtn_Chnl_ID()+"\"}}";
        try {
            var response = CCBSDK.send("LifeSvc","AppUsrInfAcsDgtlAcctSvc",
                    "UserInfoQueryForThirdParty", headJson,dataJson);
            var result = JSON.parseObject(response, MemberCreateOrQueryResult.class);
            if(result.getHead().getSYS_TX_STATUS().equals("00")){
                if(result.getData()!=null&& StringUtils.isNotBlank(result.getData().getSvAr_ID())){
                    return new BizResult(1,"",result.getData().getSvAr_ID());
                }
            }
            return new BizResult(0,
                    result.getHead().getTxn_Rsp_Inf(),"");
        } catch (Exception e) {
            return new BizResult<>(0,e.getMessage());
        }
    }
}

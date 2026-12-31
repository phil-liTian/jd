package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.ccb.UnionMemberService;
import com.jd.mallcoo.ccb.model.MemberCreateModel;
import com.jd.mallcoo.ccb.model.MemberCreateModel.TFT_IDModel;
import com.jd.mallcoo.ccb.model.MemberQueryModel;
import com.jd.mallcoo.custom.contract.base.SendMsgRequest;
import com.jd.mallcoo.custom.contract.request.hcgc.QueryOrCreateUnionMemberRequest;
import com.jd.mallcoo.custom.core.service.comm.MessageService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;


@RestController
@RequestMapping("/ccb")
@Api(tags = "建行接口服务")
public class CCBController extends BaseContoller {

    @Autowired
    private UnionMemberService unionMemberService;

    @PostMapping(value = "/createUnionMember")
    @ApiOperation("创建联合用户")
    public BizResult<String> createUnionMember(@RequestBody QueryOrCreateUnionMemberRequest request) {
        var create = new MemberCreateModel();
        create.setTokn_Inf_ID(request.getTokn_Inf_ID());
        create.setPrtn_Mbsh_ID(request.getPrtn_Mbsh_ID());
        create.setPrtn_Chnl_ID(request.getPrtn_Chnl_ID());
        var tft_idModel = new TFT_IDModel();
        tft_idModel.setLgnID(request.getLgnID());
        tft_idModel.setLand_TpCd(request.getLand_TpCd());
        create.setTFT_ID(tft_idModel);
        return unionMemberService.unionMemberCreate(create);
    }

    @PostMapping(value = "/queryUnionMember")
    @ApiOperation("创建联合用户")
    public BizResult<String> queryUnionMember(@RequestBody QueryOrCreateUnionMemberRequest request) {
        var query = new MemberQueryModel();
        query.setTokn_Inf_ID(request.getTokn_Inf_ID());
        query.setPrtn_Mbsh_ID(request.getPrtn_Mbsh_ID());
        query.setCst_Id_MtdCd("2");
        var tft_idModel = new MemberQueryModel.TFT_IDModel();
        tft_idModel.setLgnID(request.getLgnID());
        tft_idModel.setPrtn_Chnl_ID(request.getPrtn_Chnl_ID());
        tft_idModel.setLand_TpCd(request.getLand_TpCd());
        query.setTFT_ID(tft_idModel);
        return unionMemberService.unionMemberQuery(query);
    }
}

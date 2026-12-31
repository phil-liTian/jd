var accountGroup = function () {
    var str2Utf8 = function (str) {
        var bytes = new Array();
        var len, c;
        len = str.length;
        for (var i = 0; i < len; i++) {
            c = str.charCodeAt(i);
            if (c >= 0x010000 && c <= 0x10FFFF) {
                bytes.push(((c >> 18) & 0x07) | 0xF0);
                bytes.push(((c >> 12) & 0x3F) | 0x80);
                bytes.push(((c >> 6) & 0x3F) | 0x80);
                bytes.push((c & 0x3F) | 0x80);
            } else if (c >= 0x000800 && c <= 0x00FFFF) {
                bytes.push(((c >> 12) & 0x0F) | 0xE0);
                bytes.push(((c >> 6) & 0x3F) | 0x80);
                bytes.push((c & 0x3F) | 0x80);
            } else if (c >= 0x000080 && c <= 0x0007FF) {
                bytes.push(((c >> 6) & 0x1F) | 0xC0);
                bytes.push((c & 0x3F) | 0x80);
            } else {
                bytes.push(c & 0xFF);
            }
        }
        return bytes;
    };
    var serilizeAccountGroup = function () {
        var group = {};
        group.MpPay = {};
        group.MpPay.AppId = $("input[name=wx_Appid]").val() ? $("input[name=wx_Appid]").val().trim() : '';
        //group.MpPay.Description = $("textarea[name=wx_Description]").val();
        group.MpPay.AppSecret = $("input[name=wx_AppSecret]").val() ? $("input[name=wx_AppSecret]").val().trim() : '';
        group.MpPay.MchId = $("input[name=wx_MchId]").val() ? $("input[name=wx_MchId]").val().trim() : '';
        group.MpPay.PayKey = $("input[name=wx_PayKey]").val() ? $("input[name=wx_PayKey]").val().trim() : '';
        group.MpPay.IsSubAccount = $("#subAccount").val() == 1;
        if (group.MpPay.IsSubAccount) {
            group.MpPay.SubMpAppId = $("input[name=wx_mp_Appid]").val();
        } else {
            group.MpPay.SubMpAppId = $("input[name=wx_Appid]").val();
        }
        group.MpPay.CertificatePwd = $("input[name=wx_CertificatePwd]").val() ? $("input[name=wx_CertificatePwd]").val().trim() : '';

        group.Alipay = {};
        group.Alipay.AppId = $("input[name=zfb_Appid]").val() ? $("input[name=zfb_Appid]").val().trim() : '';
        //group.Alipay.Description = $("input[name=zfb_Description]").val();
        group.Alipay.SellerId = $("input[name=zfb_SellerId]").val() ? $("input[name=zfb_SellerId]").val().trim() : '';
        group.Alipay.PublicKey = $("textarea[name=zfb_PublicKey]").val() ? $("textarea[name=zfb_PublicKey]").val().trim() : '';
        group.Alipay.PrivateKey = $("textarea[name=zfb_PrivateKey]").val() ? $("textarea[name=zfb_PrivateKey]").val().trim() : '';

        group.OpenPay = {};
        group.OpenPay.AppId = $("input[name=wxopen_Appid]").val() ? $("input[name=wxopen_Appid]").val().trim() : '';
        //group.OpenPay.Description = $("input[name=wxopen_Description]").val();
        group.OpenPay.AppSecret = $("input[name=wxopen_AppSecret]").val() ? $("input[name=wxopen_AppSecret]").val().trim() : '';
        group.OpenPay.MchId = $("input[name=wxopen_MchId]").val() ? $("input[name=wxopen_MchId]").val().trim() : '';
        group.OpenPay.PayKey = $("input[name=wxopen_PayKey]").val() ? $("input[name=wxopen_PayKey]").val().trim() : '';
        group.OpenPay.CertificatePwd = $("input[name=wxopen_CertificatePwd]").val() ? $("input[name=wxopen_CertificatePwd]").val().trim() : '';

        group.AliOpenPay = {};
        group.AliOpenPay.AppId = $("input[name=zfbopen_Appid]").val() ? $("input[name=zfbopen_Appid]").val().trim() : '';
        //group.AliOpenPay.PayName = $("input[name=aliopen_PayName]").val()?$("input[name=aliopen_PayName]").val().trim():'';
        //group.AliOpenPay.Description = $("input[name=zfbopen_Description]").val();
        group.AliOpenPay.SellerId = $("input[name=zfbopen_SellerId]").val() ? $("input[name=zfbopen_SellerId]").val().trim() : '';
        group.AliOpenPay.PublicKey = $("textarea[name=zfbopen_PublicKey]").val() ? $("textarea[name=zfbopen_PublicKey]").val().trim() : '';
        group.AliOpenPay.PrivateKey = $("textarea[name=zfbopen_PrivateKey]").val() ? $("textarea[name=zfbopen_PrivateKey]").val().trim() : '';
        group.AliOpenPay.IsRsa2 = $("#isRsa2").is(':checked');

        group.UnionPay = {};
        group.UnionPay.MerId = $("input[name=union_merid]").val() ? $("input[name=union_merid]").val().trim() : '';
        //group.UnionPay.Description = $("input[name=union_Description]").val();
        group.UnionPay.CertPwd = $("input[name=union_certpwd]").val() ? $("input[name=union_certpwd]").val().trim() : '';
        group.UnionPay.PublicKey = $("textarea[name=union_pub_cert]").val() ? $("textarea[name=union_pub_cert]").val().trim() : '';

        group.PaPayAccount = {};
        //group.PaPayAccount.IconUrl = $("input[name=papay_Icon]").val();
        //group.PaPayAccount.PayName = $("input[name=papay_PayName]").val();
        //group.PaPayAccount.Description = $("input[name=papay_Description]").val();
        //group.PaPayAccount.Name = $("input[name=papay_name]").val();
        group.PaPayAccount.PayKey = $("textarea[name=papay_paykey]").val() ? $("textarea[name=papay_paykey]").val().trim() : '';
        group.PaPayAccount.MerId = $("input[name=papay_merid]").val() ? $("input[name=papay_merid]").val().trim() : '';

        group.UmsWxPayAccount = {};
        group.UmsWxPayAccount.PayKey = $("input[name=umswxpay_paykey]").val() ? $("input[name=umswxpay_paykey]").val().trim() : '';
        group.UmsWxPayAccount.MerId = $("input[name=umswxpay_merid]").val() ? $("input[name=umswxpay_merid]").val().trim() : '';
        group.UmsWxPayAccount.Tid = $("input[name=umswxpay_tid]").val() ? $("input[name=umswxpay_tid]").val().trim() : '';
        group.UmsWxPayAccount.MsgSrcId = $("input[name=umswxpay_srcid]").val() ? $("input[name=umswxpay_srcid]").val().trim() : '';
        group.UmsWxPayAccount.MsgSrc = $("input[name=umswxpay_src]").val() ? $("input[name=umswxpay_src]").val().trim() : '';
        group.UmsWxPayAccount.InstMid = $("input[name=umswxpay_instMid]").val() ? $("input[name=umswxpay_instMid]").val().trim() : '';

        group.WftWxPayAccount = {};
        group.WftWxPayAccount.AppId = $("input[name=wftwx_appid]").val() ? $("input[name=wftwx_appid]").val().trim() : '';
        group.WftWxPayAccount.AppSecret = $("input[name=wftwx_appsecret]").val() ? $("input[name=wftwx_appsecret]").val().trim() : '';
        group.WftWxPayAccount.MchId = $("input[name=wftwx_mchid]").val() ? $("input[name=wftwx_mchid]").val().trim() : '';
        group.WftWxPayAccount.PayKey = $("input[name=wftwx_paykey]").val() ? $("input[name=wftwx_paykey]").val().trim() : '';

        //group.WxMinPayAccount = {};
        //group.WxMinPayAccount.AppId = $("input[name=wxmin_Appid]").val() ? $("input[name=wxmin_Appid]").val().trim() : '';
        //group.WxMinPayAccount.AppSecret = $("input[name=wxmin_AppSecret]").val() ? $("input[name=wxmin_AppSecret]").val().trim() : '';
        //group.WxMinPayAccount.MchId = $("input[name=wxmin_MchId]").val() ? $("input[name=wxmin_MchId]").val().trim() : '';
        //group.WxMinPayAccount.PayKey = $("input[name=wxmin_PayKey]").val() ? $("input[name=wxmin_PayKey]").val().trim() : '';
        //group.WxMinPayAccount.IsSubAccount = $("#minsubAccount").val() == 1;
        //if (group.WxMinPayAccount.IsSubAccount) {
        //    group.WxMinPayAccount.SubMpAppId = $("input[name=wx_mp_Appid]").val();
        //} else {
        //    group.WxMinPayAccount.SubMpAppId = $("input[name=wxmin_Appid]").val();
        //}
        //group.WxMinPayAccount.CertificatePwd = $("input[name=wxmin_CertificatePwd]").val() ? $("input[name=wxmin_CertificatePwd]").val().trim() : '';

        //支持多组小程序支付
        group.WxMinPayAccounts = [];
        var miniAccount = $(".wxminiAccount");
        for (var i = 1; i < miniAccount.length; i++) {
            var WxMinPayAccount = {};
            WxMinPayAccount.AppId = $(miniAccount[i]).find("input[name=wxmin_Appid]").val() ? $(miniAccount[i]).find("input[name=wxmin_Appid]").val().trim() : '';
            WxMinPayAccount.AppSecret = $(miniAccount[i]).find("input[name=wxmin_AppSecret]").val() ? $(miniAccount[i]).find("input[name=wxmin_AppSecret]").val().trim() : '';
            WxMinPayAccount.MchId = $(miniAccount[i]).find("input[name=wxmin_MchId]").val() ? $(miniAccount[i]).find("input[name=wxmin_MchId]").val().trim() : '';
            WxMinPayAccount.PayKey = $(miniAccount[i]).find("input[name=wxmin_PayKey]").val() ? $(miniAccount[i]).find("input[name=wxmin_PayKey]").val().trim() : '';
            WxMinPayAccount.Certificate = $(miniAccount[i]).find("textarea[name=wxmin_Certificate]").val();
            WxMinPayAccount.IsSubAccount = $(miniAccount[i]).find("#minsubAccount").val() == 1;
            if (WxMinPayAccount.IsSubAccount) {
                WxMinPayAccount.SubMpAppId = $(miniAccount[i]).find("input[name=wx_mp_Appid]").val();
            } else {
                WxMinPayAccount.SubMpAppId = $(miniAccount[i]).find("input[name=wxmin_Appid]").val();
            }
            WxMinPayAccount.CertificatePwd = $(miniAccount[i]).find("input[name=wxmin_CertificatePwd]").val() ? $(miniAccount[i]).find("input[name=wxmin_CertificatePwd]").val().trim() : '';
            WxMinPayAccount.CertificateString == $(miniAccount[i]).find("textarea[name=wxmin_Certificate]").val();
            group.WxMinPayAccounts.push(WxMinPayAccount);
        }

        //这一块的逻辑等小程序支付新版发布之后去掉
        group.WxMinPayAccount = group.WxMinPayAccounts[0];
        //招行一网通支付
        group.CmbPayAccount = {};
        group.CmbPayAccount.BranchNo = $("input[name=cmb_BranchNo]").val()||"";
        group.CmbPayAccount.MerchantNo = $("input[name=cmb_MerchantNo]").val() || "";
        group.CmbPayAccount.PrivateKey = $("textarea[name=cmb_PrivateKey]").val() || "";

        //银联商务微信小程序
        group.UmsWxMinPayAccount = {};
        group.UmsWxMinPayAccount.PayKey = $("input[name=umswxminpay_paykey]").val() ? $("input[name=umswxminpay_paykey]").val().trim() : '';
        group.UmsWxMinPayAccount.MerId = $("input[name=umswxminpay_merid]").val() ? $("input[name=umswxminpay_merid]").val().trim() : '';
        group.UmsWxMinPayAccount.Tid = $("input[name=umswxminpay_tid]").val() ? $("input[name=umswxminpay_tid]").val().trim() : '';
        group.UmsWxMinPayAccount.MsgSrcId = $("input[name=umswxminpay_srcid]").val() ? $("input[name=umswxminpay_srcid]").val().trim() : '';
        group.UmsWxMinPayAccount.MsgSrc = $("input[name=umswxminpay_src]").val() ? $("input[name=umswxminpay_src]").val().trim() : '';
        group.UmsWxMinPayAccount.InstMid = $("input[name=umswxminpay_instMid]").val() ? $("input[name=umswxminpay_instMid]").val().trim() : '';
        group.UmsWxMinPayAccount.AppID = $("input[name=umswxminpay_appId]").val() ? $("input[name=umswxminpay_appId]").val().trim() : '';
        group.UmsWxMinPayAccount.AppSecret = $("input[name=umswxminpay_appsecret]").val() ? $("input[name=umswxminpay_appsecret]").val().trim() : '';

        group.JdPayAccount = {};
     
        group.JdPayAccount.MchId = $("input[name=jd_MchId]").val() ? $("input[name=jd_MchId]").val().trim() : '';
        group.JdPayAccount.DesPayKey = $("input[name=jd_DesPayKey]").val() ? $("input[name=jd_DesPayKey]").val().trim() : '';

        //京东免密支付
        group.JdNoSecPayAccount = {};
        group.JdNoSecPayAccount.MerId = $("input[name=jdnosec_MerId]").val() ? $("input[name=jdnosec_MerId]").val().trim() : '';
        group.JdNoSecPayAccount.MchId = $("input[name=jdnosec_MchId]").val() ? $("input[name=jdnosec_MchId]").val().trim() : '';
        group.JdNoSecPayAccount.PayKey = $("input[name=jdnosec_PayKey]").val() ? $("input[name=jdnosec_PayKey]").val().trim() : '';
        group.JdNoSecPayAccount.CertificatePwd = $("input[name=jdnosec_CertificatePwd]").val() ? $("input[name=jdnosec_CertificatePwd]").val().trim() : '';
        group.JdNoSecPayAccount.CategoryCode = $("input[name=jdnosec_CategoryCode]").val() ? $("input[name=jdnosec_CategoryCode]").val().trim() : '';
        group.JdNoSecPayAccount.TemplateNo = $("input[name=jdnosec_TemplateNo]").val() ? $("input[name=jdnosec_TemplateNo]").val().trim() : '';

        //建行小程序支付
        group.CCBWxMinPayAccount = {};
        group.CCBWxMinPayAccount.AppId = $("input[name=ccbWx_appid]").val() ? $("input[name=ccbWx_appid]").val().trim() : '';
        group.CCBWxMinPayAccount.AppSecret = $("input[name=ccbWx_appsecret]").val() ? $("input[name=ccbWx_appsecret]").val().trim() : '';
        group.CCBWxMinPayAccount.MerChantId = $("input[name=ccbWx_merchantid]").val() ? $("input[name=ccbWx_merchantid]").val().trim() : '';
        group.CCBWxMinPayAccount.PosID = $("input[name=ccbWx_posid]").val() ? $("input[name=ccbWx_posid]").val().trim() : '';
        group.CCBWxMinPayAccount.BankChId = $("input[name=ccbWx_bankchId]").val() ? $("input[name=ccbWx_bankchId]").val().trim() : '';
        group.CCBWxMinPayAccount.PubKey = $("textarea[name=ccbWx_pubkey]").val() ? $("textarea[name=ccbWx_pubkey]").val().trim() : '';
        group.CCBWxMinPayAccount.UserId = $("input[name=ccbWx_UserId]").val() ? $("input[name=ccbWx_UserId]").val().trim() : '';
        group.CCBWxMinPayAccount.QUPwd = $("input[name=ccbWx_QuPwd]").val() ? $("input[name=ccbWx_QuPwd]").val().trim() : '';
        group.CCBWxMinPayAccount.PayPwd = $("input[name=ccbWx_PayPwd]").val() ? $("input[name=ccbWx_PayPwd]").val().trim() : '';
        group.CCBWxMinPayAccount.LocalPlatformUrl = $("input[name=ccbWx_LocalPlatformUrl]").val() ? $("input[name=ccbWx_LocalPlatformUrl]").val().trim() : '';



        //通联支付
        group.AllInPayAccount = {};
        group.AllInPayAccount.CusId = $("input[name=allinpay_CusId]").val() ? $("input[name=allinpay_CusId]").val().trim() : '';
        group.AllInPayAccount.AppId = $("input[name=allinpay_AppId]").val() ? $("input[name=allinpay_AppId]").val().trim() : '';
        group.AllInPayAccount.PayKey = $("input[name=allinpay_PayKey]").val() ? $("input[name=allinpay_PayKey]").val().trim() : '';
        group.AllInPayAccount.WxAppId = $("input[name=allinpay_WxAppId]").val() ? $("input[name=allinpay_WxAppId]").val().trim() : '';
        group.AllInPayAccount.WxAppSecret = $("input[name=allinpay_appsecret]").val() ? $("input[name=allinpay_appsecret]").val().trim() : '';


        //全民付移动支付
        group.QmfPayAccount = {};
        group.QmfPayAccount.PayKey = $("input[name=qmfminpay_paykey]").val() ? $("input[name=qmfminpay_paykey]").val().trim() : '';
        group.QmfPayAccount.MerId = $("input[name=qmfminpay_merid]").val() ? $("input[name=qmfminpay_merid]").val().trim() : '';
        group.QmfPayAccount.Tid = $("input[name=qmfminpay_tid]").val() ? $("input[name=qmfminpay_tid]").val().trim() : '';
        group.QmfPayAccount.MsgSrcId = $("input[name=qmfminpay_srcid]").val() ? $("input[name=qmfminpay_srcid]").val().trim() : '';
        group.QmfPayAccount.InstMid = $("input[name=qmfminpay_instMid]").val() ? $("input[name=qmfminpay_instMid]").val().trim() : '';
        group.QmfPayAccount.AppID = $("input[name=qmfminpay_appId]").val() ? $("input[name=qmfminpay_appId]").val().trim() : '';
        group.QmfPayAccount.AppKey = $("input[name=qmfminpay_appkey]").val() ? $("input[name=qmfminpay_appkey]").val().trim() : '';
        group.QmfPayAccount.WxAppID = $("input[name=qmfminpay_wxAppId]").val() ? $("input[name=qmfminpay_wxAppId]").val().trim() : '';

        //江苏银行一码付
        group.JsbPayAccount = {};
        group.JsbPayAccount.MerUuId = $("input[name=jsb_MerUuId]").val() ? $("input[name=jsb_MerUuId]").val().trim() : '';
        group.JsbPayAccount.WxAppId = $("input[name=jsb_WxAppId]").val() ? $("input[name=jsb_WxAppId]").val().trim() : '';
        group.JsbPayAccount.CertPassword = $("input[name=jsb_CertPassword]").val() ? $("input[name=jsb_CertPassword]").val().trim() : '';
      

        //支持多组支付宝小程序支付
        group.AliMinPayAccounts = [];
        var aliMinAccounts = $(".aliMinAccount");
        for (var i =1; i < aliMinAccounts.length; i++) {
            var AliMinPayAccount = {};
            
            AliMinPayAccount.AppId = $(aliMinAccounts[i]).find("input[name=zfbmin_Appid]").val() ? $(aliMinAccounts[i]).find("input[name=zfbmin_Appid]").val().trim() : '';
            AliMinPayAccount.MchAppId = $(aliMinAccounts[i]).find("select[name=zfbmin_MchAppid]").val() ? $(aliMinAccounts[i]).find("select[name=zfbmin_MchAppid]").val().trim() : '';
            AliMinPayAccount.SellerId = $(aliMinAccounts[i]).find("input[name=zfbmin_SellerId]").val() ? $(aliMinAccounts[i]).find("input[name=zfbmin_SellerId]").val().trim() : '';
            AliMinPayAccount.IsRsa2 = true;
            group.AliMinPayAccounts.push(AliMinPayAccount);
        }

        //卓悦汇微信小程序支付
        group.InJoyWxminPay = {};
        group.InJoyWxminPay.MerchantNo = $("input[name=injoy_wxminmerno]").val() ? $("input[name=injoy_wxminmerno]").val().trim() : '';
        group.InJoyWxminPay.AppId = $("input[name=injoy_wxminappid]").val() ? $("input[name=injoy_wxminappid]").val().trim() : '';

        //云闪付小程序支付
        group.YSFMinPayAccount = {};
        group.YSFMinPayAccount.PayKey = $("input[name=ysfminpay_PayKey]").val() ? $("input[name=ysfminpay_PayKey]").val().trim() : '';
        group.YSFMinPayAccount.AppId = $("input[name=ysfminpay_AppId]").val() ? $("input[name=ysfminpay_AppId]").val().trim() : '';
        group.YSFMinPayAccount.MerId = $("input[name=ysfminpay_MerId]").val() ? $("input[name=ysfminpay_MerId]").val().trim() : '';
        group.YSFMinPayAccount.CertPwd = $("input[name=ysfminpay_certpwd]").val() ? $("input[name=ysfminpay_certpwd]").val().trim() : '';

        //全民付微信公众号支付
        group.QmfWxPayAccount = {};
        group.QmfWxPayAccount.PayKey = $("input[name=qmfwxpay_paykey]").val() ? $("input[name=qmfwxpay_paykey]").val().trim() : '';
        group.QmfWxPayAccount.MerId = $("input[name=qmfwxnpay_merid]").val() ? $("input[name=qmfwxnpay_merid]").val().trim() : '';
        group.QmfWxPayAccount.Tid = $("input[name=qmfwxpay_tid]").val() ? $("input[name=qmfwxpay_tid]").val().trim() : '';
        group.QmfWxPayAccount.MsgSrcId = $("input[name=qmfwxpay_srcid]").val() ? $("input[name=qmfwxpay_srcid]").val().trim() : '';
        group.QmfWxPayAccount.InstMid = $("input[name=qmfwxpay_instMid]").val() ? $("input[name=qmfwxpay_instMid]").val().trim() : '';
        group.QmfWxPayAccount.AppID = $("input[name=qmfwxpay_appId]").val() ? $("input[name=qmfwxpay_appId]").val().trim() : '';
        group.QmfWxPayAccount.AppKey = $("input[name=qmfwxpay_appkey]").val() ? $("input[name=qmfwxpay_appkey]").val().trim() : '';
        group.QmfWxPayAccount.WxAppID = $("input[name=qmfwxpay_wxAppId]").val() ? $("input[name=qmfwxpay_wxAppId]").val().trim() : '';
        group.QmfWxPayAccount.WxAppSecret = $("input[name=qmfwxpay_WxAppSecret]").val() ? $("input[name=qmfwxpay_WxAppSecret]").val().trim() : '';

        return group;
    };
    return {
        serilizeAccount: serilizeAccountGroup,
    }
}();
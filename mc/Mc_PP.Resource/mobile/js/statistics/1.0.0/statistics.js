var st_global = window;
st_global.trackPv = null;
st_global.fullSite = null;

app.onAction(function () {
    baiduStatistics();//百度统计
	if(!st_global.$st_isLazy){
        funTrackPV();
    }
	
	//猫酷百度统计
	var _hmt = _hmt || [];
	_hmt.push(['_setUserTag', '3132', '男']);//访客标签
	_hmt.push(['_setVisitTag', '3133', util.getCookie('_uid')||'']);//访问标签
	(function() {  var hm = document.createElement("script");  
	hm.src = "https://hm.baidu.com/hm.js?f285d0c8af80f4bd7768e3af2c1cb405";  
	var s = document.getElementsByTagName("script")[0];   
	s.parentNode.insertBefore(hm, s);})();

});

function funTrackPV(){
	//此判断不能移，有部分页面需要单独调用此方法。
	if (!(_st_isProSetEnv == "True" || _st_isProSetEnv)) {
        return;
    }
	
    _st_referrerUrl = getWSK(_st_referrerUrl);
    _st_url = getWSK(_st_url);
	
	var _st_rid = util.getQueryString('_st_rid') || st_global.$st_rid || 0; //具体某个（活动、商户等）ID
	var _st_title = typeof(st_global.$st_title)!='undefined' ? encodeURIComponent(st_global.$st_title) : '';//具体某个（活动、商户等）名称
    trackPv = util.getCookie("trackPv");
    trackPv = util.queryStringToObj(trackPv);
    if (!trackPv) {
        trackPv = {};
    }

    //是否为当前页
    if (trackPv["currPn"] != _st_url) {
        trackPv["prevPn"] = trackPv["currPn"];
        trackPv["currPn"] = _st_url;
        if (util.isNullOrEmpty(trackPv["prevPn"])) {
        }
        util.setCookie("trackPv", util.objToQueryString(trackPv));
    }
	
	//
	fullSite = util.getCookie('_fullSite'); 
	fullSite = util.queryStringToObj(fullSite);
	if(!fullSite){
		fullSite={};
		_st_at=0;
	}else{
		if(typeof (_st_at) == 'undefined' || _st_at==0){
			if(!util.isNullOrEmpty(fullSite['projectConfig'])){
				_st_at = fullSite.projectConfig;
			}
		}
	}
	
    //如果apptype为空时，重新取apptype值
    if (_st_at==0) {
        var postData = {
            MallID: $mid
        };
        if (_st_isSPMall == "True" || _st_isSPMall) {//TODO
            invokeAPI($sp_api_home + "Mall/GetProjectConfigIDStandard", postData, {
                successCallback: function (res) {
                    if (res != null && res.d != null) {
                        _st_at = res.d;
						fullSite['projectConfig']= _st_at;
						util.setCookie("_fullSite", util.objToQueryString(fullSite));
                        trackPV(_st_at, _st_mid, _st_sid, _st_csrc, _st_psrc, _st_dsSrc, _st_uid, _st_rid, _st_title, _st_browser);
                    }
                },
                errorCallback:function(){},
                showLoadingFun: function () { }
            });
        }
        else {
            invokeAPI($sp_api_home + "Mall/GetProjectConfigIDProject", postData, {
                successCallback: function (r) {
                    if (r.m == 1) {
                        _st_at = r.d.appSettingID;
						fullSite['projectConfig']= _st_at;
						util.setCookie("_fullSite", util.objToQueryString(fullSite));
                        trackPV(_st_at, _st_mid, _st_sid, _st_csrc, _st_psrc, _st_dsSrc, _st_uid, _st_rid, _st_title, _st_browser);
                    }
                },
                errorCallback:function(){},
                showLoadingFun: function () { }
            });
        }
    }
    else {
        trackPV(_st_at, _st_mid, _st_sid, _st_csrc, _st_psrc, _st_dsSrc, _st_uid, _st_rid, _st_title, _st_browser);
    }
	
	

    function trackPV(_st_at, _st_mid, _st_sid, _st_csrc, _st_psrc, _st_dsSrc, _st_uid, _st_rid, _st_title, _st_browser) {
		var la = 0,lo = 0;
		if($IsFromApp){
			la = app.deviceInfo.la;
			lo = app.deviceInfo.lo;
		}
		la=(!util.isNullOrEmpty(util.getCookie('wx_latitude'))&&util.getCookie('wx_latitude')!=360)?util.getCookie('wx_latitude'):'';//typeof($st_wx_latitude)!="undefined"?$st_wx_latitude:0;
		lo=(!util.isNullOrEmpty(util.getCookie('wx_longitude'))&&util.getCookie('wx_longitude')!=360)?util.getCookie('wx_longitude'):'';//typeof($st_wx_longitude)!="undefined"?$st_wx_longitude:0;
		
        var data = {
            _at: _st_at,
            mid: _st_mid,
            sid: _st_sid,
            csrc: _st_csrc,
            psrc: _st_psrc,
            src: _st_dsSrc,
            mrk: trackPv["currPn"],
            pmrk: trackPv["prevPn"],//!util.isNullOrEmpty(app.appInfo.pmrk) ? app.appInfo.pmrk : "@referrerUrl"
            uuid: app.deviceInfo.uuid,
            uid: _st_uid,
            _r: _st_rid,//具体某个（活动、商户等）ID
			_rt:_st_title,//具体某个（活动、商户等）名称
            ip: app.deviceInfo.ip,
            _mc: app.deviceInfo.mac,
            _pv: app.deviceInfo.pv,//手机系统版本
            _pm: app.deviceInfo.pm,//手机型号
            _lo: lo,//百度地图经度
            _la: la,//百度地图维度
            _c: app.deviceInfo.city,//城市
            _addr: app.deviceInfo.addr,//地址
            _av: app.deviceInfo.av,//app版本号
            _avn: app.deviceInfo.avn,//app版本名称
            _i: app.deviceInfo.imei,//IMEI
            browser: _st_browser,//客户端浏览器信息
        };

        var script = document.createElement("script");
		script.id = "mc_statistics";
        script.type = "text/javascript";
        script.src = "//track.mallcoo.cn/api/trackpageview?";
        script.src = util.addUrlParams(script.src, data);
        var body = document.getElementsByTagName("body")[0];
        body.appendChild(script);
    }
}

function getWSK(url) {
    if (util.isNullOrEmpty(url)) {
        return;
    }
    var url0 = url.split('?')[0];
    var url1 = url.split('?')[1];
    var retUrl = _st_wsk + url0;
	if(url0.indexOf(_st_wsk)>-1){
		retUrl=url0;
	}
    // if (!util.isNullOrEmpty(url1) && url1.indexOf('_st_type') > -1) {
        // retUrl += '|' + util.getQueryString('_st_type');
    // }
	var _st_type = util.getQueryString('_st_type') || st_global.$st_type || null; //具体某个（活动、商户等）ID
	if(!util.isNullOrEmpty(_st_type)){
		retUrl += '|' + _st_type;
	}
	
    return retUrl;
}

function baiduStatistics() {
    //此判断不能移，有部分页面需要单独调用funTrackPV方法
    if (!(_st_isProSetEnv == "True" || _st_isProSetEnv)) {
        return;
    }
    var st_baidu = util.getCookie('_st_baidu' + $mid);
    if (st_baidu) {
        (function () {
            var hm = document.createElement("script");
            hm.src = "https://hm.baidu.com/hm.js?" + st_baidu;
            var s = document.getElementsByTagName("script")[0];
            s.parentNode.insertBefore(hm, s);
        })();
        return;
    }

    invokeAPI($sp_api_home + "BaiDu/GetStatisticsByMallID", { MallID: $mid }, {
        successCallback: function (res) {
            if (res.m == 1) {
                var js_str = res.d.CensusJs
                $('body').append('<script>' + js_str + '</script>');
                var result = js_str.match(/hm\.js\?([^"]*)/)
                if (result != null) {
                    util.setCookie('_st_baidu' + $mid, result[1], 86400000);//存1天
                }
            }
        },
        errorCallback: function () {
            util.setCookie('_st_baidu' + $mid, 'var censusJs', 86400000);//存1天
        },
        showLoadingFun: function () { }
    });
}
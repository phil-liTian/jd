(function(){
    var loadJs = function (src, fun){
        var script = null;
        script = document.createElement("script");
        script.type = "text/javascript";
        script.src = src + "?_=" + Date.now();
		//script.src = src;
        if (typeof fun === "function") {
            script.onload = fun;
        }

        document.getElementsByTagName("head")[0].appendChild(script);
    }

    // 正式版配置
    var mall = {
        42:'bt', //上大
        179:'wifi', // 高桥
        191:'wifi', // 汇金星力城
        198:'bt', // 温州万象城
		168:'bt',
		204:'bt',
		145:'bt',
		152:'bt',
		//205:'bt',
		211:'bt',
		231:'bt',
		175:'bt',
		111:'bt',
		110:'bt',
		119:'bt'
    }
    var config = {
        'test_bt': 'http://121.199.25.195:8080/mc/trunk/lapp/map_test_bt.js',
        'test_wifi': 'http://121.199.25.195:8080/mc/trunk/lapp/map_test_wifi.js',
        'master_bt': 'http://121.199.25.195:8080/mc/trunk/lapp/map_bt.js',
        'master_wifi': 'http://121.199.25.195:8080/mc/trunk/lapp/map_wifi.js'
    }
    $(function(){
        var param = GetQueryString('dev'),
            type = 'master_wifi';
        if(mall[mallId]){
            type = 'master_' + mall[mallId];
            if(param){
                type = 'test_'+ mall[mallId];
            }
        }else{
			type = 'master_wifi';
            if(param){
                type = 'test_wifi';
            }
		}
		if(mall[mallId]=='bt' && param){
			loadJs('http://121.199.25.195:8080/mc/trunk/test/debug.js')
		}
        loadJs(config[type], function(){
			loadJs('http://121.199.25.195:8080/mc/trunk/lapp/map_base.js');
		});
    })
})()
$mcShare = {}
function isWeiXin(){
	var ua = window.navigator.userAgent.toLowerCase();
	if(ua.match(/MicroMessenger/i) == 'micromessenger'){
		return true;
	}else{
		return false;
	}
}
var isFromMp = false;
if(isWeiXin()){
	isFromMp = true
}
// 微信端隐藏头部

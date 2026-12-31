(function(){
    var loadJs = function (src, fun){
        var script = null;
        script = document.createElement("script");
        script.type = "text/javascript";
        //script.src = src + "?_=" + Date.now();
		script.src = src;
        if (typeof fun === "function") {
            script.onload = fun;
        }

        document.getElementsByTagName("head")[0].appendChild(script);
    }

    // 正式版配置
    var mall = {
        179:'wifi', // 高桥
        191:'wifi' // 汇金星力城
    }
    var config = {
        'test_bt': 'http://121.199.25.195:8080/mc/trunk/lapp_v1/map_test_bt.js',
        'test_wifi': 'http://121.199.25.195:8080/mc/trunk/lapp_v1/map_test_wifi.js',
        'master_bt': 'http://121.199.25.195:8080/mc/trunk/lapp_v1/map_bt.js',
        'master_wifi': 'http://121.199.25.195:8080/mc/trunk/lapp_v1/map_wifi.js'
    }
    $(function(){
        var param = GetQueryString('dev'),
            type = 'bt';
        if(mall[mallId]){
            type = 'wifi';
        }
		if(param){
			type = 'test_'+ type;
			loadJs('http://121.199.25.195:8080/mc/trunk/test/debug.js')
		}else{
			type = 'master_'+ type;
		}
		loadJs('http://121.199.25.195:8080/mc/trunk/lapp_v1/map_base.js', function(){
			loadJs(config[type]);
		});
    })
})()

// 路径吸附mid
var absorbpath = [231];
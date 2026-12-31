//static class functions
var Hash = {
    getWindowHash : function()
    {
        return window.location.hash.substring(1); //remove # prefix
    }
};
var Params = {
    getWindowHash : function()
    {
        return window.location.hash.substring(1); //remove # prefix
    },
    getAll : function(hash)
    {
        var params = hash.split("&");
        var pageParams = {};
        for(var paramIndex=0, paramCount=params.length; paramIndex<paramCount; paramIndex++)
        {
            var param = params[paramIndex];
            if(param != "")
            {
                var paramNameEnd = param.indexOf("=");
                if(paramNameEnd == -1)
                    paramNameEnd = param.length;

                var paramName = param.substring(0, paramNameEnd);
                paramName = unescape(paramName);

                var paramValue = param.substring(paramNameEnd+1);
                paramValue = unescape(paramValue);

                pageParams[paramName] = paramValue;
            }
        }

        return pageParams;
    },
    get : function(hash,paramName)
    {
        var pageParams = this.getAll(hash);
        return pageParams[paramName];
    }
};
// 获取URL参数 e.g. map.html?sid=122134
function getUrlParam(s,name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
    //var r = window.location.search.substr(1).match(reg);
    var r = s.substr(1).match(reg);
    if (r != null) return decodeURI(r[2]); return null;
}

function bbSPA(){}
var bbSPAProto = bbSPA.prototype ;
bbSPAProto._getDefaultHash = function(){
    return window.location.hash ;
} ;
bbSPAProto._parseHash = function(hash){
    return hash.split("#")[1] ;
} ;
bbSPAProto._fnPopStateHandler = function(target){
    var that = this ;
    var query = this._getDefaultHash() ;
    if(!query){
        var d = '#p=p1&mode=shop&fid='+fid;
        this._addToHistory(d,true) ;
        that._showContent(d);
    }
    else{
        that._showContent(query);
    }
} ;
bbSPAProto._showContent = function(action,flag){
    var that = this ;
    this._loadContent(action,function(data){
        that._renderContent(data);
        if(flag!='replace' && action.substring(1)!=Hash.getWindowHash()){
            that._addToHistory(action,false) ;
        }
    });
} ;
bbSPAProto._loadContent = function(url,callback){
    url = url.substring(1);
    var para = Params.getAll(url);
    Map.Router.init(para, callback);
} ;
bbSPAProto._renderContent = function(text){
    $('.wrap').html(text)
} ;
bbSPAProto._addToHistory = function(hash,noState){
    var stateObj = {
        hash : hash
    } ;
    if(noState){
        window.history.replaceState(stateObj,"",hash) ;
    }
    else{
        window.history.pushState(stateObj,"",hash) ;
    }
} ;
bbSPAProto._isSupportH5History = function(){
    return !!("pushState" in window.history) ;
} ;
bbSPAProto.init = function(){
    var that = this ;
    if(!this._isSupportH5History()){
        throw new Error("Not Support H5 History API !") ;
    }
    $(document).bind('click',function(e){
        var tar = e.target,
            $tar = $(tar),
            $a = $tar.closest('[data-type=a]'),
            $back = $tar.closest('[data-type=back]');
        if($a.length){
            var rh = $a.data('replace-href');
            var href = $a.data("href");
            var flag = $a.data('push');
            if(!!rh){
                window.history.replaceState(null,'',rh);
            }
            if(href!=undefined && href!=""){
                that._showContent(href, flag);
            }
            return false ;
        }
        // 回退
        if($back.length){
            history.go(-1);
        }
    })

    window.addEventListener('load', function() {
        setTimeout(function() {
            window.addEventListener('popstate', function() {
                spa._fnPopStateHandler();
            })
        }, 0)
    })
};
function updataHtml(){}
document.documentElement.style.fontSize = '16px';

// 设置cookie
function setCookie(c_name,value,expiredays){
    var exdate=new Date();
    exdate.setDate(exdate.getDate()+expiredays);
    document.cookie=c_name+ "=" +escape(value)+ ((expiredays==null) ? "" : ";expires="+exdate.toGMTString())
}
// 获取cookie
function getCookie(c_name){
    if (document.cookie.length>0){
        c_start=document.cookie.indexOf(c_name + "=")
        if (c_start!=-1){
            c_start=c_start + c_name.length+1
            c_end=document.cookie.indexOf(";",c_start)
            if (c_end==-1) c_end=document.cookie.length
                return unescape(document.cookie.substring(c_start,c_end))
        }
    }
    return ""
}

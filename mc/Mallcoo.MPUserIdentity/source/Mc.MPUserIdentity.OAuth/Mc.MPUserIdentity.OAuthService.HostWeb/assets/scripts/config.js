//congfig
require.config({

    baseUrl: '/assets/',//资源相对目录
    urlArgs: 'mc=1.0.0',//版本号

    paths: {
        //js基础
        'jquery' :['plugins/jquery-1.10.2.min']
    },

    //依赖配置
    shim:{
    }

});

require(['jquery'], function (){
    //code
});
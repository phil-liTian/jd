// views/point/list/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      cameraUrl:"https://ocr.hkritaikoohui.cn/pod-open/taiguhui/photo.html",
      isNotMember: false,//判断是否开卡

    },
  
    scanCode: function(){
      common.scanQRCode(function(res){
        console.log(res.result)
        common.checkIntegral(res.result, common);
      });
    },
    gotoCameraPage:function()
    {
       var timestamp=new Date().getTime()

       console.log(`${this.data.cameraUrl}?timestamp=${timestamp}#/`) 
       common.goRoutePage(`${this.data.cameraUrl}?timestamp=${timestamp}#/`);
    }

  })

)

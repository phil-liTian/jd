const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Component({
    properties: {
        item:{
            type:Object,
            value:{}
        },
        isShow:{
            type:Boolean,
            value:false,
            observer: function(newValue,oldValue) {
                console.log('newValue',newValue)
                if(newValue) {
                    this.showModal()
                } else {
                    this.hideModal()
                }
            }
        },
    },
    data:{
      _isShow:false,
      quitSuccess:false
    },
    methods:{
        showModal () {
            this.setData({
                quitSuccess:false,
                _isShow:true
            })
        },
        hideModal () {
            this.setData({
                _isShow:false
            })
        },
        cancelQuit () {
            this.setData({
                _isShow:false
            })
            this.triggerEvent('cancelCallback')
        },
        confirmQuit () {
           
            const params = {
                MallID: getApp().globalData.mallId,
                storeCardNo:this.data.item.storecardno,
                tradeNo:this.data.item.cardorderno
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/StoredCardRefund`,params,{
                successCallback:res => {
                    console.log('退卡',res)
                    if (res.d.data) {
                         this.triggerEvent('confirmCallback')
                        this.setData({
                            quitSuccess:true
                        })
                    } else {
                        common.showToast(res.d.msg)
                    }
                  
                }
            })
           
        },
    }
})
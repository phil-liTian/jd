const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Component({
    properties: {
      item:{
        type:Object,
      },
    },
    data:{
      jifen: getApp().globalData.jifen,
    },
    methods:{
      godetail (e) {
        const {cardid} = e.currentTarget.dataset
        this.triggerEvent('godetail',cardid)
      },
    },
   
})

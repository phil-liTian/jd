const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Component({
    properties: {
      item:{
        type:Object,
      },
    },
    data:{
      isShow:false,
    },
    methods: {
      _quitCard () {
        this.setData({
          isShow:true,
        })
        
      },
      cancelCallback () {
        this.setData({
          isShow:false,
        })
      },
      confirmCallback () {
        this.triggerEvent('confirmQuit')
      },
      goPay (e) {
        const {item} = e.currentTarget.dataset
        this.triggerEvent('goPay',item)
      },
      goConsumeDetail (e) {
        const {item} = e.currentTarget.dataset
        this.triggerEvent('goConsume',item)
      },
      gouseRules (e) {
        const {cardactivityno,cardorderno} = e.currentTarget.dataset
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', cardorderno)
        this.triggerEvent('goRules',{cardactivityno,cardorderno})
      },
    
    },
})

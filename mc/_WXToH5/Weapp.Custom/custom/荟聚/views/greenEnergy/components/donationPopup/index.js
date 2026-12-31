import commonBehaviors from '../../../../extra/components/commonBehavior'
import style from '../../behavirs/style'
import { exchangeSapling } from '../../apis/index'
Component({
  behaviors: [commonBehaviors, style],
  options: {
    addGlobalClass: true,
  },
  properties: {
    show: {
      type: Boolean,
    },
  },
  data: {
   
  },
  ready () {
    this.getThemeConfig(1)
    this.getConfig()
  },
  observers: {
    show (value) {
      if(value) {
        this.getUserEnergyInfo()
      }
    },
    
  },
  methods: {
    close () { 
      this.triggerEvent('close')
    },
    exchangeTreeHandler () {
      exchangeSapling().then(res => {
        if (res.bizCode !== 1) {
          return
        }
        this.close()
        this.triggerEvent('success')
      })
    },
  },
})

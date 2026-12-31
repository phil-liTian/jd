import style from '../../behavirs/style'
import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'
import commonBehaviors from '../../../../extra/components/commonBehavior'

Component({
  behaviors: [style, commonBehaviors],
  data: {
    isJoin: true,
    ...getPageUrl([
      { pre: 'custom', name: 'greenIndex', next: 'greenEnergyIndex' },
      { pre: 'custom', name: 'greenUser', next: 'greenEnergyUser' },
    ]),
  },
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  ready () {
    this.getThemeConfig(1)
  },
  observers: {
    isLogin (value) { 
      if (value) { 
        this.getUserEnergyInfo(false, false)
      }
    },
  },
  methods: {
    
  },
})

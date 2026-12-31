import commonBehavior from '../commonBehavior.js'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import { getMallCard, getStafferCard, stafferAuth, stafferRefresh} from '../../apis/user.js'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer (value) {
        if(value) {
          this.getMallCard()
        }
      },
    },
  },
  data: {
    ...getPageUrl([{
      pre: 'user',
      next: 'Right/Raiders',
      name: 'radiers',
    }]),
    hasEmployeeInfo: false,
  },
  methods: {
    gotAuth () {
      stafferAuth().then(res => {
        if(res.d.bizCode === 1) {
          this.getMallCard()
        }
      })
    },
    getLastPart (str = '') {
      const parts = str?.split('|') || []
      if (parts.length <= 1) {
        return str
      }
      return parts.pop()
    },
    getMallCard () {
      getStafferCard().then(res => {
        if(res.d.bizCode === 1) {
          const data = res.d.data
          const {companyName} = data || {}
          this.setData({
            hasEmployeeInfo: data.companyName,
            employeeInfo: {
              ...data,
              companyName: this.getLastPart(companyName),
            },
          })
        }
      })
     
      getMallCard().then(res => {
        this.setData({
          mallCard: res.d,
        })
      })
    },
    resetHandler () {
      stafferRefresh().then(res => {
        if(res.d.bizCode === 1) {
          this.getMallCard()
        }
      })
    },
  },
})

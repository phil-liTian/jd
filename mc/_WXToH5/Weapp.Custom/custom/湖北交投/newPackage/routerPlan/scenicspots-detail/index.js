const master = require('../../../utils/app/master.js')
import { DEF_EMPTY_IMG } from '../utils/const'
import { getScenicpotsDetail } from '../../../extra/apis/hbjt'
import { formatEditorImg } from '../utils/index'
import common from '../../../utils/common.js'
const router = require('../../../utils/route/route.js')

Page(
  master.build({
    data: {
      DEF_EMPTY_IMG,
      info: {},
      backgroundValue:'transparent',
      headTitle:''
    },
  
    onLoad(query) {
      this.initInfo(query)
      // wx.setNavigationBarColor({
      //     backgroundColor: '#c6d7eb',
      //     frontColor: '#ffffff',
      //     success: res => {
      //     console.log('res', res);
      //   },
      //   fail: err => {
      //     console.log('err', err);
          
      //   }
      // })
    },
  
    async initInfo(query = {}) {
      wx.getLocation({
        success: res => {
          const { latitude, longitude } = res
          this.getSecnicspotsDetail({ lat: latitude, lng: longitude, ...query })
        },
        fail: err => {
          this.getSecnicspotsDetail({...(query || {})})
        }
      })
    },
    onPageScroll(e){
      const top = e.scrollTop
      const rawVal = top>50?'#fff':'transparent'
      const headTitle = top>50?this.data.info.serviceAreaName:''
      this.setData({
          backgroundValue:rawVal,
          headTitle
      })
    },
    async getSecnicspotsDetail(data = {}) {
      const res = await getScenicpotsDetail(Object.assign({ areaNo: data?.id || 'HBCI_A80732123810447360', mallId: '13022' }, data))
      
      if ( res?.m === 1 && res?.d?.data ) {
        const info = res?.d?.data
        if ( info?.serviceAreaBrief ) {
          const { serviceAreaBrief } = info          
          info.serviceAreaBrief = formatEditorImg(serviceAreaBrief)
          
        }
        this.setData({ info })
      }
    },

    async handleToBuy() {
      const { info } = this.data
      const { scenicTicketAppletPath: path, scenicTicketAppletAppid: appid } = info
      if ( !appid || !path ) {
        return 
      }
      common.saAddEventArg({
        eventarg: '154ff1'
      });
      if ( path.startsWith('https:') ) {
        // 有一个购票需要配置h5
        wx.navigateTo({
          url: `/views/web/index?H=1&path=${path}`
        })
      } else {
        router.goRoutePage(`https://m.mallcoo.cn/a/liteapp/13022/navigateToMiniProgram?appId=${appid}&path=${path}?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease`, '', false, true)
      }
    },

    callPhone() {
      const { officePhone, contactNumber } = this.data.info
      wx.makePhoneCall({
        phoneNumber: officePhone || contactNumber
      })
    },

    onHandlerBar() {
      const { latitude, longitude, serviceAreaName, serviceAreaAddress  } = this.data.info

      if ( !latitude || !longitude ) {
        wx.showToast({
          title: '缺少经纬度信息，无法导航'
        })
        return 
      }
      common.saAddEventArg({
         eventarg: 'cccc59'
      })
      wx.openLocation({
        latitude: Number(latitude),
        longitude: Number(longitude),
        name: serviceAreaName,
        address: serviceAreaAddress || serviceAreaName,
        success: res => {
          console.log('res', res);
        },
        fail: err => {
          console.log('err', err);
        }
      })
    }
  })
)

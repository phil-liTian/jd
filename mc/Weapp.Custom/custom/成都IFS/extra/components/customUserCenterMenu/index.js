import common from '../../../utils/common'
import { getMallExtentionConfig } from '../../apis/common'
import { getNoticeFavoriteAndCheckinCount } from '../../apis/user/index'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'

Component({
  properties: {
    userLogged: {
      type: Boolean,
      value: false,
      observer: 'getData',
    },
  },
  data: {
    menuList: [],
  },
  ready () {
    getDataByTemplate2('userCenter', 'bottomMenu', [],    { noShowLoading: true }).then(res => { 
      if (!res.show) { 
        return
      }
      console.log(res.list)
      this.setData({
        menuList: res.list,
        
      })
    })
    // getMallExtentionConfig(
    //   {
    //     ConfigKey: 'IFSUserCenterMenu',
    //   },
    //   { isShowLoading: false }
    // ).then(res => {
    //   if (!res.d) {
    //     return
    //   }
    //   const { mallId } = getApp().globalData
    //   const { ConfigValue } = res.d
    //   this.setData({
    //     menuList: JSON.parse(ConfigValue?.replace(/\{mallId\}/g, mallId) || '[]'),
    //   })
    // })
  },
  methods: {
    getData (value) {
      if (!value || !common.isLogin()) {
        return
      }
      getNoticeFavoriteAndCheckinCount({}, { isShowLoading: false }).then(res => {
        if (!res.d) {
          return
        }
        const { UnReadNoticeCount } = res.d
        this.setData({
          unReadNoticeCount: UnReadNoticeCount < 100 ? UnReadNoticeCount : '99+',
        })
      })
    },

    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      if (!url) {
        return
      }
      common.goRoutePage(url)
    },
  },
})

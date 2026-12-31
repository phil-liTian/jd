import commonBehavior from '../../../extra/components/commonBehavior'
import {getHomeConfig} from '../../apis/home/index'
import common from '../../../utils/common'
import {getForMemberCard} from '../../apis/user/index'
Component({
  behaviors: [commonBehavior],
  properties: {
    IsGrayTheme: {
      type: String,
      value: '',
    },
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer: 'initData',
    },
  },

  data: {
    hasShowMaskAD: false,
    isFirst: true,
  },
  pageLifetimes: {
    show () {
      if(this.data.isFirst) {
        this.data.isFirst =  false
        return
      }
      this.initData()
    },
  },
  methods: {
    changeStatus (hasShowMaskAD) {
      this.setData({
        hasShowMaskAD,
      })
      this.triggerEvent('show', hasShowMaskAD)

    },
    stopPageScroll () {
      return
    },
    maskADClose () {
      this.changeStatus(false)
    },
    handleSwiper (e) {
      this.setData({
        crrentIndex: e.detail.current,
      })
    },
    async initData () {
      if(!common.isLogin()) {
        return
      }
      const res = await getForMemberCard()
      const requiredFieldsList = res?.d?.RequiredFieldsList || []
      const nameList = ['UserName', 'Gender', 'Birthday']
      const descList = ['UserName', 'Gender', 'Birthday', '联系方式', '手机']
      if(!requiredFieldsList?.some(n => {
        return (nameList.includes(n.Name) || descList.includes(n.Desc)) && (!n.Value && n.Value !== 0)
      })) {
        this.changeStatus(false)
        return
      }
      getHomeConfig().then(res => {
        if(!res.d) {
          return
        }
        const {domain, mallId} = getApp().globalData
        const item = res?.d?.find(n => n.type === 13 )
        if(!item || !item.bgImg) {
          return
        }
        this.changeStatus(true)
        this.setData({
          imgList: [{
            photo: common.formatImgUrl( item.bgImg, 750, 800, 3, 100, '_row'),
            link: `${domain}a/user/${mallId}/cardinfo`,
          }],
        })
      })
    },
  },
})

// components/mc-popad/mc-popad.js
import common from '../../../utils/common'
import { getAdsMask } from '../../apis/home/index'
import siteCommon from '../../../utils/config/site.js'

Component({
  properties: {},

  data: {
    imgUrl: '',
    linkUrl: '',
    hasShowMaskAD: false,
  },
  methods: {
    gotoPage: function(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    //页面加载时候的检查
    check() {
      this.getADSetting()
    },
    //获取遮罩广告的设置
    getADSetting() {
      getAdsMask({
        MiniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      }).then(res => {
        if (res.m && res.d) {
          this.setData({
            hasShowMaskAD: true,
            imgUrl: common.formatImgUrl(res.d.photo, 750, 800, 3, 100, '_row'),
            linkUrl: res.d.url,
          })
        }
      })
    },
    stopPageScroll() {
      return
    },
    maskADClose() {
      this.setData({
        hasShowMaskAD: false,
      })
    },
    //修改自定义setting集团商场
    setSetting() {
      this.data.setting = null
    },
    handleSwiper(e) {
      this.setData({
        crrentIndex: e.detail.current,
      })
    },
  },
  ready() {
    this.check(true)
  },
})

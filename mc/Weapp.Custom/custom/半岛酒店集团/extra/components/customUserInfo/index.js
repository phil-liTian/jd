// components/mc-head/mc-head.js
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getUserAndMallCard } from '../../apis/common'
const api = require('../../../utils/config/api.js')
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer (value) { },
    },
  },

  data: {
    currentYear: new Date().getFullYear(),
    bgUrl: '',
    isShow: false,
    isQRShow: false,
    userInfo: {},
    levelIntro: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=31700`,//消费金额等级说明
    levelConfig: {
      thresholds: [80000, 200000, 500000, 750000, 1500000, 3000000],
      labels: ['8万', '20万','50万', '75万', '150万', '300万'],
    },
  },
  ready () {
    if (common.isLogin()) {
      this.getUserAndMallCard()
      this.getBonusHistoryList()
    }
    this.setData({
      bgUrl: common.isLogin()
        ?  'https://i1.mallcoo.cn/sp_mall/77ydr45d-7feb-4793-9c5d-cb6cd47bb7da.png' ||  'https://i1.mallcoo.cn/sp_mall/8c6ey757-1bcb-4789-af5a-2c9513dfb383.png'
        : 'https://i1.mallcoo.cn/sp_mall/8454a709-4af6-4179-a339-6e1c9a8bc096.png',
      isLogin: common.isLogin(),
      isShow: true,
    })
  },
  pageLifetimes: {
    show () {
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.getBonusHistoryList()
      }
    },
  },
  methods: {
    //设置图片值
    setInfo (arr, callback) {
      let self = this
      //通过系统相册或拍照
      var fs = wx.getFileSystemManager(),
        base64Array = []
      arr.forEach((item, index, array) => {
        let base64 = [`data:image/jpg;base64,${fs.readFileSync(item, 'base64')}`]
        base64Array = base64Array.concat(base64)
      })
      common.uploadBase64('1.jpg', common.img_folder, base64Array[0], {
        successCallback: res => {
          self.sendInfo(res.filePath, callback)
        },
      })
    },
    //修改提交服务器
    sendInfo (imgpath, callback) {
      let postData = {
        MallID: getApp().globalData.mallId,
        Avatar: `${common.img_folder}/${imgpath}`,
      }
      common.invokeAPI(`${api.ApiRootUrl_User}user/UpdateUser`, postData, {
        successCallback () {
          console.log('postData', postData)
          callback && callback()
        },
      })
    },
    //更换头像调用原生组件
    onChooseAvatar (e) {
      const { avatarUrl } = e.detail
      this.setInfo([avatarUrl], () => {
        common.showToast('信息修改成功')
        this.getUserAndMallCard()
      })
    },
    //查看会员二维码
    qrShow () {
      this.setData({
        isQRShow: true,
      })
    },
    getBonusHistoryList: function () {
      let that = this
      let userInfo = this.data.userInfo
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/BanDao/GetConsume`, requestData, {
        successCallback: function (res) {
          if (res.d.bizCode == 1) {
            userInfo.TotalConsume = res.d.data.AllConsume
            userInfo.totalConsumeStr = common.numSeparateFormat(parseInt(res.d.data.AllConsume))
            userInfo.diffAmount = common.numSeparateFormat(that.getDiffAmount(Number(res.d.data.AllConsume)).toFixed(0))
            userInfo.diffAmountStr = that.getDiffAmount(Number(res.d.data.AllConsume)) > 0 ? `继续消费${userInfo.diffAmount}元即可解锁下一阶段奖赏` : '恭喜您到达最高消费门槛！'
            that.setData({
              userInfo,
            })
            that.progressCal()
          }
        }, errorCallback: function (res) {
        },
      })
    },
    getUserAndMallCard () {
      getUserAndMallCard({ noShowLoading: true }).then(res => {
        if (res.d) {
          const userInfo = this.data.userInfo
          userInfo.avatar = common.formatImgUrl(res.d.Avatar, 80, 80, 0, 80, '_raw')
          userInfo.CardNo = res.d.CardNo
          userInfo.NickName = res.d.NickName
          this.setData({
            userInfo,
          })

        }
      })
    },
    getDiffAmount (totalConsume) {
      const { thresholds } = this.data.levelConfig
      for (let threshold of thresholds) {
        if (totalConsume < threshold) {
          return threshold - totalConsume
        }
      }
      return 0
    },
    progressCal () {
      let userInfo = this.data.userInfo
      let totalConsume = Number(userInfo.TotalConsume)
      const { thresholds, labels } = this.data.levelConfig
      
      // 设置等级标签
      userInfo.levelLabel1 = labels[0]
      userInfo.levelLabel2 = labels[1]
      userInfo.levelLabel3 = labels[2]
      userInfo.levelLabel4 = labels[3]
      userInfo.levelLabel5 = labels[4]
      
      if (totalConsume < thresholds[0]) {
        userInfo.progress1 = Math.round((totalConsume / thresholds[0]) * 100)
        userInfo.progress2 = 0
        userInfo.progress3 = 0
      }
      if (totalConsume >= thresholds[0] && totalConsume < thresholds[1]) {
        userInfo.progress1 = 100
        userInfo.progress2 = Math.round(((totalConsume - thresholds[0]) / (thresholds[1] - thresholds[0])) * 100)
        userInfo.progress3 = 0
      }
      if (totalConsume >= thresholds[1] && totalConsume < thresholds[2]) {
        userInfo.progress1 = 100
        userInfo.progress2 = 100
        userInfo.progress3 = Math.round(((totalConsume - thresholds[1]) / (thresholds[2] - thresholds[1])) * 100)
      }
      if (totalConsume >= thresholds[2] && totalConsume < thresholds[3]) {
        userInfo.progress1 = 100
        userInfo.progress2 = Math.round(((totalConsume - thresholds[2]) / (thresholds[3] - thresholds[2])) * 100)
        userInfo.progress3 = 0
      }
      if (totalConsume >= thresholds[3] && totalConsume < thresholds[4]) {
        userInfo.progress1 = 100
        userInfo.progress2 = 100
        userInfo.progress3 = Math.round(((totalConsume - thresholds[3]) / (thresholds[4] - thresholds[3])) * 100)
      }
      if (totalConsume >= thresholds[4]) {
        userInfo.progress1 = 100
        userInfo.progress2 = 100
        userInfo.progress3 = 100
      }
      this.setData({
        userInfo,
        levelConfig: this.data.levelConfig,
      })
    },
    gotoUserInfo () {
      const { domain, mallId } = getApp().globalData
      let url = `${domain}a/user/${mallId}/cardinfo`
      if (this.data.userInfo.CardNo) {
        common.goRoutePage(url)
        return
      }
      common.goRoutePage(`${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(url)}`)
    },
    gotoLogin () {
      const { domain, mallId } = getApp().globalData
      common.goAuthPage(`${domain}a/user/${mallId}/center`)
    },
  },
})

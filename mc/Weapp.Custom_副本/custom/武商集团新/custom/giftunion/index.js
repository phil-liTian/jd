const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const api = require('../../utils/config/api.js')
import { getModulesByName } from '../../extra/apis/common'
Page(
  master.build({
    data: {
      userInfo: {},
      userCenterUrl: '',
      quanUrl: '',
      cardUrl: '',
      loginUrl: '',
      thisUrl: '',
      malllist: [
        {
          name: '武商MALL国广',
          mid: '10572',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=bd22e43ee3',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '武商MALL武广',
          mid: '10486',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=e60ad535e5',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '武商MALL世贸',
          mid: '10573',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=b70590d322',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '武商城市奥莱',
          mid: '10244',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=afafed60e0',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '武商亚贸',
          mid: '10748',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=8e86708dfb',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '襄阳武商MALL',
          mid: '10714',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=1c2300fb5c',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '老河口武商汇',
          mid: '10822',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=0cbcfb80d5',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '十堰武商MALL',
          mid: '10750',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=9d16fc7e99',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '仙桃武商MALL',
          mid: '10757',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=8cde23f1cb',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '黄石武商MALL',
          mid: '10747',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=84fe8956ba',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
        {
          name: '武商超市',
          mid: '12402',
          select: false,
          aUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=bd22e43ee3',
          bUrl: 'https://open1-ufunet-cn.mallcoo.co/pages/h5/2022/0829_testjfpd/#/?activity_guid=3b0d282d24',
        },
      ],
      catelistTemp: [
        {
          title: '3000积分兑',
          show: true,
          firstclick: false,
          malllist: [],
          idlist: [
            { mid: '10572', id: '9678' },
            { mid: '10486', id: '9631' },
            { mid: '10573', id: '9633' },
            { mid: '10244', id: '9690' },
            { mid: '10748', id: '9644' },
            { mid: '10747', id: '9704' },
            { mid: '10757', id: '9653' },
            { mid: '10750', id: '9712' },
            { mid: '10714', id: '9696' },
            { mid: '10822', id: '9702' },
            { mid: '12402', id: '9632' },
          ],
          giftlist: [],
        },
        {
          title: '5000积分兑',
          show: false,
          firstclick: true,
          malllist: [],
          idlist: [
            { mid: '10572', id: '9685' },
            { mid: '10486', id: '9658' },
            { mid: '10573', id: '9634' },
            { mid: '10244', id: '9691' },
            { mid: '10748', id: '9646' },
            { mid: '10747', id: '9705' },
            { mid: '10757', id: '9655' },
            { mid: '10750', id: '9713' },
            { mid: '10714', id: '9697' },
            { mid: '10822', id: '9703' },
            { mid: '12402', id: '9641' },
          ],
          giftlist: [],
        },
        {
          title: '8000积分兑',
          show: false,
          firstclick: true,
          malllist: [],
          idlist: [
            { mid: '10572', id: '9686' },
            { mid: '10486', id: '9662' },
            { mid: '10573', id: '9635' },
            { mid: '10244', id: '9692' },
            { mid: '10748', id: '9648' },
            { mid: '10747', id: '9706' },
            { mid: '10757', id: '9656' },
            { mid: '10750', id: '9714' },
            { mid: '10714', id: '9698' },
            { mid: '10822', id: '9709' },
            { mid: '12402', id: '9642' },
          ],
          giftlist: [],
        },
        {
          title: '15000积分兑',
          show: false,
          firstclick: true,
          malllist: [],
          idlist: [
            { mid: '10572', id: '9687' },
            { mid: '10486', id: '9663' },
            { mid: '10573', id: '9638' },
            { mid: '10244', id: '9693' },
            { mid: '10748', id: '9649' },
            { mid: '10747', id: '9707' },
            { mid: '10757', id: '9657' },
            { mid: '10750', id: '9716' },
            { mid: '10714', id: '9699' },
            { mid: '10822', id: '9711' },
            { mid: '12402', id: '9643' },
          ],
          giftlist: [],
        },
        {
          title: '20000积分兑',
          show: false,
          firstclick: true,
          malllist: [],
          idlist: [
            { mid: '10572', id: '9688' },
            { mid: '10486', id: '9664' },
            { mid: '10573', id: '9639' },
            { mid: '10244', id: '9694' },
            { mid: '10748', id: '9650' },
            { mid: '10747', id: '9708' },
            { mid: '10757', id: '9659' },
            { mid: '10750', id: '9717' },
            { mid: '10714', id: '9700' },
            { mid: '10822', id: '9715' },
            { mid: '12402', id: '9645' },
          ],
          giftlist: [],
        },
        {
          title: '100000积分兑',
          show: false,
          firstclick: true,
          malllist: [],
          idlist: [
            { mid: '10572', id: '9689' },
            { mid: '10486', id: '9665' },
            { mid: '10573', id: '9640' },
            { mid: '10244', id: '9695' },
            { mid: '10748', id: '9651' },
            { mid: '10747', id: '9710' },
            { mid: '10757', id: '9661' },
            { mid: '10750', id: '9718' },
            { mid: '10714', id: '9701' },
            { mid: '10822', id: '9719' },
            { mid: '12402', id: '9647' },
          ],
          giftlist: [],
        },
      ],
      catelist: [],
      loading: false,
      isNeedRefresh: true, // 首次进来或者切换了商场需要刷新
      isLogin: false,
    },

    onLoad: function (options) {
      this.setData({
        isLogin: common.isLogin(),
      })
      this.getConfig()
    },
    getConfig () {
      getModulesByName({
        templateName: '武商集团积分答谢聚合页配置',
      }).then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        res.d.data.forEach(n => {
          if (n.name === 'banner') {
            this.setBanner(n.elementList)
          }
          if (n.name === '二图模版') {
            this.setPictures(n.elementList, 'twoPictures')
          }
          if (n.name === '三图模版') {
            this.setPictures(n.elementList, 'threePictures')
          }
          if (n.name === '商场列表分类') {
            this.setMallListCategory(n.elementList)
          }
        })
      })
    },
    setMallListCategory (elementList) {
      const item = elementList?.[0] || {}
      this.setData({
        malllist: JSON.parse(item?.property?.mallList?.value || '[]'),
        catelistTemp: JSON.parse(item?.property?.category?.value || '[]'),
      })
      this.data.catelist = JSON.parse(JSON.stringify(this.data.catelistTemp))
      this.initMallList()

    },
    setPictures (elementList, key) {
      this.setData({

        [key]: elementList?.map(n => ({
          photo: common.formatImgUrl(n?.property?.photo?.value),
          name: n?.property?.name?.value,
          url: n?.linkConfig?.url,
        })),
      })
    },
    setBanner (elementList) {
      const item = elementList?.[0] || {}
      this.setData({
        bannerImg: common.formatImgUrl(item?.property?.photo?.value),
        bannerUrl: item?.linkConfig?.url,
      })
    },
    onShow: function () {
      if (common.isLogin()) {
        this.getUserAndMallCard()
      }
      if (!this.data.isNeedRefresh) {
        return
      }
      // let catelistTemp = this.data.catelistTemp
      // let catelist = JSON.parse(JSON.stringify(catelistTemp))
      let quanUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`
      let userCenterUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Center`
      let thisUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/giftunion/index`
      let cardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(thisUrl)}`
      var loginUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(thisUrl)}`
      this.setData({
        isNeedRefresh: false,
        cardUrl,
        quanUrl,
        loginUrl,
        // catelist,
        thisUrl,
        userCenterUrl,
      })
    },
    gotoLogin () {
      common.goAuthPage(encodeURIComponent(this.data.thisUrl))
    },
    bannerAClick () {
      if (getApp().globalData.mallId == '12402') {
        // 跳转第三方小程序
        wx.navigateToMiniProgram({
          appId: 'wx9cf2bb6f7fdb0678',
          path: 'pages/index/index?q=https%3A%2F%2Fopen1-ufunet-cn.mallcoo.co%2Fpages%2Fh5%2F2022%2F0829_testjfpd%2F%23%2F%3Factivity_guid%3Dbd22e43ee3',
          extraData: {},
          fail: function (res) {
            console.log('跳转小程序失败！')
          },
          success: function () {
            console.log('跳转小程序成功！')
          },
        })
        return
      }
      let url = ''
      this.data.malllist.forEach(ele => {
        url = ele.mid == getApp().globalData.mallId ? ele.aUrl : url
      })
      console.log(url)
      common.goRoutePage(url)
    },
    bannerBClick () {
      // let url = ''
      // this.data.malllist.forEach(ele => {
      //   url = ele.mid == getApp().globalData.mallId ? ele.bUrl : url
      // })
      // common.goRoutePage(url)
      // 跳转第三方小程序
      // let url = getApp().globalData.mallId == '12402' ? 'pages/index/index?q=https%3A%2F%2Fopen1-ufunet-cn.mallcoo.co%2Fpages%2Fh5%2F2022%2F0829_testjfpd%2F%23%2F%3Factivity_guid%3Dbd22e43ee3' : 'pages/index/index?q=https%3A%2F%2Fopen1-ufunet-cn.mallcoo.co%2Fpages%2Fh5%2F2022%2F0829_testjfpd%2F%23%2F%3Factivity_guid%3D3b0d282d24'
      wx.navigateToMiniProgram({
        appId: 'wx1c9f5322ca2621f3',
        path: 'pages/index/index?q=https%3A%2F%2Fopen1-ufunet-cn.mallcoo.co%2Fpages%2Fh5%2F2022%2F0829_testjfpd%2F%23%2F%3Factivity_guid%3D3b0d282d24',
        extraData: {},
        fail: function (res) {
          console.log('跳转小程序失败！')
        },
        success: function () {
          console.log('跳转小程序成功！')
        },
      })
    },
    bannerCClick () {
      // 跳转第三方小程序
      wx.navigateToMiniProgram({
        appId: 'wxe26577eec33194fc',
        path: 'package-points/pages/activity-list/activity-list',
        extraData: {},
        fail: function (res) {
          console.log('跳转小程序失败！')
        },
        success: function () {
          console.log('跳转小程序成功！')
        },
      })
    },

    initMallList () {
      let malllist = this.data.malllist
      let catelist = this.data.catelist
      let mid = getApp().globalData.mallId
      let cid = ''
      let obj = {}
      malllist.forEach((item, index) => {
        if (item.mid == getApp().globalData.mallId) {
          // item.select = true
          obj = item
          malllist.splice(index, 1)
          return
        }
      })
      if (obj && obj.mid) {
        malllist.unshift(obj)
      }
      catelist.forEach(item => {
        item.malllist = JSON.parse(JSON.stringify(malllist))?.filter(n => item.idlist.some(j => n.mid === j.mid)) // 深拷贝
      })
      catelist[0].idlist.forEach((ele, eleindex) => {
        cid = ele.mid == mid ? ele.id : cid
      })
      this.setData({
        catelist,
      })
      this.getData(mid, cid, 0)
    },
    malltap (e) {
      const index = e.currentTarget.dataset.index
      const select = e.currentTarget.dataset.select
      const mid = e.currentTarget.dataset.mid
      if (select) {
        return
      }
      let cid = ''
      let catelist = this.data.catelist
      catelist[index].malllist.forEach((ele, eleindex) => {
        ele.select = ele.mid == mid
      })
      catelist[index].idlist.forEach((ele, eleindex) => {
        cid = ele.mid == mid ? ele.id : cid
      })
      this.setData({
        catelist,
      })
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', cid)
      this.getData(mid, cid, index)
    },
    giftcateTap (e) {
      const index = e.currentTarget.dataset.index
      const show = e.currentTarget.dataset.show
      if (show) {
        // this.setData({
        //   [`catelist[${index}].show`]: false,
        //   [`catelist[${index}].firstclick`]: false,
        // })
        return
      }
      let catelist = this.data.catelist
      catelist.forEach((ele, idx) => {
        ele.show = index == idx
      })
      if (!catelist[index].firstclick) {
        catelist[index].firstclick = true
        let mid = getApp().globalData.mallId
        let cid = ''
        catelist[index].idlist.forEach((ele, eleindex) => {
          cid = ele.mid == mid ? ele.id : cid
        })
        if(!cid) {
          return
        }
        this.getData(mid, cid, index)
      }
      this.setData({
        catelist,
      })
    },
    // 关闭打开二维码弹窗
    changeCodeStatus () {
      var obj = 'userInfo.codeHide'
      if (this.data.userInfo.codeHide) {
        clearInterval(this.data.setListInterval)
      } else {
        // 获取
        this.getMallCard()
      }
      this.setData({
        [obj]: !this.data.userInfo.codeHide,
      })
    },
    // 关闭二维码，条形码
    codeClose: function () {
      let codeJson = this.data.codeJson
      codeJson.codeHide = true
      this.setData({
        codeJson: codeJson,
      })
      clearInterval(this.data.setListInterval)
    },
    // 展示二维码、条形码
    getMallCard: function () {
      let that = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let userInfo = that.data.userInfo
            let barCode = encodeURIComponent(data.BarCode)
            let qrCode = encodeURIComponent(data.QrCode)
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
            }

            let RefreshTime = common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
            let VerificationCode = data.VerificationCode
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            userInfo.RefreshTime = RefreshTime
            userInfo.VerificationCode = VerificationCode
            that.setData({
              userInfo,
            })

            if (data.RefreshTime > 0) {
              clearInterval(that.data.setListInterval)
              var setListInterval = setInterval(function () {
                that.getMallCardNew()
              }, data.RefreshTime * 1000)
              that.setData({
                setListInterval: setListInterval,
              })
            }
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    getMallCardNew: function () {
      let userInfo = this.data.userInfo
      userInfo.qrCodeShowLoading = true
      this.setData({
        userInfo,
      })
      setTimeout(() => {
        userInfo.qrCodeShowLoading = false
        this.setData({
          userInfo,
        })
      }, 500)
      this.getMallCard()
    },

    getUserAndMallCard: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            let userInfo = res.d
            if (common.isNullOrEmpty(userInfo.Avatar)) {
              userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
            } else if (userInfo.Avatar.indexOf('http') < 0) {
              userInfo.Avatar = common.formatImgUrl(userInfo.Avatar, 105, 105, 1, 100, '_raw')
            }
            if (!common.isNullOrEmpty(userInfo.QrCode)) {
              var qrCodeUrl =
                `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${userInfo.QrCode}&w=440&h=440`
              var barCodeUrl =
                `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${userInfo.BarCode}&w=710&h=140`
            }
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            userInfo.codeHide = false
            self.setData({
              userInfo,
            })
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
        },
      })
    },
    gotoDetail (e) {
      const href = e.currentTarget.dataset.href
      const mid = e.currentTarget.dataset.mid
      if (mid != getApp().globalData.mallId) {
        getApp().setMallId(mid)
        common.setCookie('selectMallId', mid)
        this.setData({
          isNeedRefresh: true,
        })
      }
      common.goRoutePage(href)
    },
    getData: function (mid, cid, index) {
      let _this = this
      if (_this.data.loading || !cid) {
        // 加载中
        return
      }
      let catelist = this.data.catelist
      let postData = {
        mid: mid,
        pi: 1,
        ps: 1000,
        cid: cid,
        bs: '',
        ce: 0,
      }
      // 加载中
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(
        `${api.ApiRootUrl_Gift}giftmanager/GetGiftInfoList`,
        postData,
        {
          successCallback: function (res) {
            wx.hideLoading()
            let result = res.d
            let list = []
            for (let i = 0; i < result.length; i++) {
              let imgUrl = common.formatImgUrl(result[i].p, 300, 300, 1)
              if (result[i].iht) {
                imgUrl = common.formatImgUrl(result[i].tn, 300, 300, 1)
              }
              var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b
              list.push({
                id: result[i].id,
                img: imgUrl,
                title: result[i].n,
                integralOrg: integral,
                mid: mid,
                integral: common.numSeparateFormat(integral),
                href: `${getApp().globalData.domain}a/gift/${mid}/detail?gid=${result[i].id}`,
              })
            }
            catelist[index].giftlist = JSON.parse(JSON.stringify(list))
            _this.setData({
              loading: false,
              catelist,
            })
          },
          errorCallback: function (res) {
            wx.hideLoading()
            _this.setData({
              loading: false,
            })
            wx.showToast({
              title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
              icon: 'none',
              duration: 2000,
            })
          },
        },
        1
      )
    },
  })
)

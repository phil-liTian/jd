const wx = require('weixin-js-sdk')
import store from '@/store/index'
import jsCookie from 'js-cookie'
import { getUid } from '@/utils/auth'
import axios from '@/utils/axios'
import initWxSdk from './wxShare'
import { isMiniProgram  } from './index'

async function shareUnionpay(data, that) {
    let res = await axios({
        url: '/api/user/Yunshanfu/GetAppID',
        data: { MallID: localStorage.getItem('mallId') },
    })
    if(res.m == 1 && res.d) {
        let url = `${process.env.VUE_APP_HOST}v/lipstickmachine/webview/index${window.location.search}&mid=${localStorage.getItem('mallId')}`,
        homeUrl = encodeURIComponent(`${process.env.VUE_APP_HOST}v/index/index?mid=${localStorage.getItem('mallId')}&url=${encodeURIComponent(url)}`)
        pageShare({
            title: data.WeixinRelay.Title,
            desc: data.WeixinRelay.Content,
            shareUrl: homeUrl,
            picUrl: data.WeixinRelay.Photo ? that.img(data.WeixinRelay.Photo) : '',
            miniAppid: res.d.MiniAppID
        })
    }
}
function share () {
    let obj = {
        title: this.shareData.WeixinRelay.Title,
        photo: this.shareData.WeixinRelay.Photo ? this.img(this.shareData.WeixinRelay.Photo) : '',
        uid: jsCookie.get('_uid') ? jsCookie.get('_uid') : getUid(),
        gameName: this.shareData.gameName ? this.shareData.gameName : 'common',
        helpGameName: this.shareData.helpGameName ? this.shareData.helpGameName : 'noHelp',
        id: this.shareData.id ? this.shareData.id : 'noId',
    }

    if(store.state.app == 'alipay') {
        my.postMessage(obj)
    }else {
        wx.miniProgram.postMessage({
            data: obj
        })
    }


    //云闪付设置title
    var that = this
    var agent = navigator.userAgent.toLowerCase(); 
    var isInsideWallet = ((new RegExp(/(com.unionpay.chsp)/).test(agent)) || (new RegExp(/(com.unionpay.mobilepay)/).test(agent)));
    if (isInsideWallet) {
        upsdk.pluginReady(function () {
            upsdk.setNavigationBarTitle({
                title: that.shareData.Name ? that.shareData.Name : '游戏',
            })
        })
        shareUnionpay(that.shareData, this)
    }else if(isMiniProgram() == 2) {
      let obj = {
        title: this.shareData.WeixinRelay.Title,
        imgUrl: this.shareData.WeixinRelay.Photo ? this.img(this.shareData.WeixinRelay.Photo) : '',
      }
      initWxSdk.call(this)
      setWxH5PageShare.call(this, obj)
    }
    
    //设置全局详情状态+触发页面埋点
    this.$mcv.trackView({ name: this.$route.meta.name, $self: this, st_rid: this.$route.query.id, st_title: this.shareData.Name })
    this.$store.commit('setDetails', this.shareData)
}
function pageShare({ title = '', desc = '', shareUrl = '', picUrl = '', miniAppid }) {
    const str = JSON.stringify({
        encryptAppId: miniAppid,
        toLink: shareUrl,
    })
    const encodeBase64Url = btoa(str)
    const baseUrl = 'https://base.95516.com/s/wl/WebAPP/helpAgree/page/help/shareRutineHelp.html?params=' + encodeBase64Url

    upsdk.pluginReady(function () {
        upsdk.setAppletShareInfo ({
            title,
            desc,
            shareUrl: baseUrl,
            picUrl,
        })
    })
}

function setWxH5PageShare({ title = '', desc = '', link = '', imgUrl = '' }) {
  var that = this
  wx.ready(function () {
    const baseUrl = `${window.location.origin}${window.location.pathname}?isShare=share&mallId=${that.$route.query.mallId}&id=${that.$route.query.id}&uid=${jsCookie.get('_uid') ? jsCookie.get('_uid') : getUid()}`
    // 自定义“分享给朋友”及“分享到QQ”按钮的分享内容
    wx.updateAppMessageShareData({
      title, // 分享标题
      desc, // 分享描述
      link: baseUrl, // 分享链接，该链接域名或路径必须与当前页面对应的公众号JS安全域名一致
      imgUrl, // 分享图标
      success: function () {
        // 设置成功
        // alert('设置成功')
      },
    })

    // 自定义“分享到朋友圈”及“分享到QQ空间”按钮的分享内容
    wx.updateTimelineShareData({
      title, // 分享标题
      link: baseUrl, // 分享链接，该链接域名或路径必须与当前页面对应的公众号JS安全域名一致
      imgUrl, // 分享图标
      success: function () {
        // 设置成功
        // alert('设置成功')
      },
    })
  })
}

export default share
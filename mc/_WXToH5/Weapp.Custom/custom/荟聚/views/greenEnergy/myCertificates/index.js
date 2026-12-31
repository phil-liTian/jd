import master from '../../../utils/app/master'
import common from '../../../utils/common'
import api from '../../../utils/config/api'
import styleBehavior from '../behavirs/style'
import { getExchangeList, certificateInterfacesMK } from '../apis/index'
import { UploadTask } from '../../../extra/extraUtils/uploadTask'
Page(master.build({
  behaviors: [styleBehavior],
  data: {
    title: '我的证书',
    ...(function () {
      return {
        isShowCertificates1: false,
        isShowCertificates5: false,
        isShowCertificates: false,
        myCertificatesCount1: 0,
        myCertificatesCount5: 0,
      }
    }()),
  },
  onLoad () {
    const { appId, mallId,domain } = getApp().globalData
    this.setData({
      qrcode: `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCode?appid=${appId}&path=${encodeURIComponent(`${domain}a/custom/${mallId}/greenEnergyIndex`)}&mallId=${mallId}`,
    })
    this.getThemeConfig()
    this.getUserEnergyInfo()
    this.getExchangeList({
      exchangeType: 1,
      icon: 'https://i1.mallcoo.cn/sp_mall/78sdk00d-0417-419d-a740-e0e2d09a2331.png',
      name: '泓森槐树树苗',
    })
    this.getExchangeList({
      exchangeType: 5,
      icon: 'https://i1.mallcoo.cn/sp_mall/72s5u377-e8f5-4317-af19-2c1773d86d8a.png',
      name: '公益捐赠',
    })
  },
  setShareData ({ detail }) {
  
    this.setData({
      shareImage: detail,
    })
    this.shareImage()

  },
  getExchangeList ({ exchangeType, icon, name }) {
    getExchangeList({
      pageSize: 999,
      pageIndex: 1,
      exchangeType,
    }).then(res => {
      if (res.bizCode === 1) {
        this.setData({
          [`myCertificatesCount${exchangeType}`]: res.data.totalCount || 0,
          [`list${exchangeType}`]: res.data.exchangeOrderModelList?.map(n => ({
            ...n,
            icon,
            name,
            time: common.dateFormat(n.exchangeTime, 'yyyy.MM.dd'),
            time2: common.dateFormat(n.exchangeTime, 'yyyy年MM月dd日'),
          })),
        })
      }
    })
  },
  async getCertificates () {
    const res = await certificateInterfacesMK()
    if (res.bizCode !== 1 || !res.data) {
      common.showToast('您暂未获得证书')
      return false
    } else {
      this.setData({
        shareImage: res.data?.base64Img,
      })
      this.shareImage()
      return false
    }
  },
  setItem ({ currentTarget: { dataset: { item,index, type} } }) {
    return new Promise((resolve) => {
      if((type === 1 || type === 5) && this.data[`list${type}`][index].imagePath) {
        this.shareImage(this.data[`list${type}`][index ].imagePath)
        resolve(false)
        return 
      }
      if(!type && this.data.carbonCertificate) {
        this.shareImage(this.data.carbonCertificate)
        resolve(false)
        return 
      }
    
      this.setData({
        currentItem: item,
        currentIndex: index,
        currentType: type,
      })
      resolve(true)
    })
  },
  getShareImage () {
    return new Promise((resolve, reject) => {
      setTimeout(async () => {
        try {
          const canvas = this.selectComponent('#wxml2canvas')
          await canvas.draw(this, this)
          const filePath = await canvas.toTempFilePath()
          const {currentType: type,currentIndex} = this.data
          if((type === 1 || type === 5) ) {
            this.setData({
              [`list${type}[${currentIndex}].imagePath`]: filePath,
            })
          }else {
            this.data.carbonCertificate = filePath
          }
          resolve(filePath)
        } catch (e) {
          reject(e)
        }
      }, 300)
    })
  },
  async shareImage (imagePath) {
    wx.showLoading({
      mask: true,
    })
    const image = imagePath || await this.getShareImage()
    wx.showShareImageMenu({
      path: image,
      entrancePath: 'views/greenEnergy/index/index',
      complete: () => {
        wx.hideLoading()
        this.setData({
          isShowCertificates1: false,
          isShowCertificates5: false,
          isShowCertificates: false,
        })
      },
    })
  },
  async saveImage () {
    wx.showLoading({
      mask: true,
    })
    const image = await this.getShareImage()
    wx.getImageInfo({
      src: image,
      fail (err) {
        wx.hideLoading()

        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: err,
        })
      },
      success (res) {
        wx.hideLoading()
        wx.saveImageToPhotosAlbum({
          filePath: res.path,
          success () {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '保存成功',
            })
          },
        })
      },
    })
  },
  async onShareAppMessage () {
    try {
      wx.showLoading({
        mask: true,
      })
      const file = await this.getShareImage()
      wx.showLoading({
        mask: true,
      })
      const image = await (new UploadTask(file)).promise
      wx.hideLoading()
      let title = '我的绿色能量证书'
      let path = '/views/greenEnergy/myCertificates/index'
      let imageUrl = image?.fullPath || this.data.certificateImage
      return {
        title: title,
        path: path,
        imageUrl: imageUrl,
      }
    } catch (error) {
      console.error('Share failed:', error)
      return {
        title: '绿色能量证书',
        path: '/views/greenEnergy/myCertificates/index',
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/default_share_image.png', // 替换为默认的分享图片
      }
    }
  },
}))

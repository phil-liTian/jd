const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import { getPunchInActivity, getPunchInRecordList, punchIn } from '../../../extra/apis/clock'
import { getMallLocation } from '../../../extra/apis/home'
import baiduToWgs84 from '../../../extra/extraUtils/map'
const statusTextList = ['已下架', '已结束', '未开始', '进行中']

function distance(lat1, lng1, lat2, lng2) {
  const radLat1 = (lat1 * Math.PI) / 180.0
  const radLat2 = (lat2 * Math.PI) / 180.0
  const a = radLat1 - radLat2
  const b = (lng1 * Math.PI) / 180.0 - (lng2 * Math.PI) / 180.0
  let s = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) + Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)))
  s = s * 6378137
  return s
}
Page(
  master.build({
    data: {
      refuseAuth: false,
      showConfirm: false,
      // outOfRange 超出范围 submitSuccess 提交成功  confirmAuth 获取授权
      confirmType: 'outOfRange',
      folder: common.img_folder,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/clock/detail',
        _signid: 0,
        _tit: '到店打卡',
      },
      needCheck: true,
      detail: {},
      list: [],
      showPopup: false,
      isLoaded: true,
      pics: [],
      pageIndex: 1,
      pageSize: 6,
      totalCount: 0,
    },
    async onLoad() {
      this.setData({
        '_st_data._tit': this.options.name,
      })
      /* 活动详情 */
      this.getDetail()
      /* 参与列表 */
      this.getList()
    },
    /* 获取当前位置 */
    async getCurrentLocation() {
      try {
        return await new Promise((resolve, reject) => {
          common.getLocation({
            type: 'wgs84',
            succFunc: res => {
              resolve(res)
            },
            failFunc(err) {
              reject(err)
            },
          })
        })
      } catch (error) {
        if (error.errMsg === 'getLocation:fail auth deny') {
          this.getLocationAuth()
        } else {
          common.showToast(error.errMsg)
        }
      }
    },
    /* 计算距离 */
    calcDistance(mallLocation, currentLocation) {
      const [mallLat, mallLong] = baiduToWgs84([mallLocation.latitude, mallLocation.longitude])
      const { latitude: currentLat, longitude: currentLatLong } = currentLocation
      const distanceToMall = distance(mallLat, mallLong, currentLat, currentLatLong)
      console.log(this.data.detail.distanceLimit * 1000, distanceToMall)
      this.data.farFormMall = distanceToMall > this.data.detail.distanceLimit * 1000
    },
    /* 授权地理位置 */
    authAddress() {
      wx.openSetting({
        success: res => {
          if (res.authSetting['scope.userLocation']) {
            this.setData({
              refuseAuth: false,
            })
          }
        },
        fail(e) {
          console.log('%c ===>holmes eeee', 'font-size:20px;color:#5c5c;', e)
        },
      })
    },
    getLocationAuth() {
      this.setData({
        showConfirm: true,
        confirmType: 'confirmAuth',
      })
    },
    declarationChange(e) {
      this.data.declaration = e.detail.value
    },
    async getMallConfig() {
      const res = await getMallLocation()
      if (!res.d) {
        return
      }
      const { Location } = res.d
      this.data.mallLocation = Location
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    async onShow() {
      !this.data.isLoaded && this.getDetail()
      /* 获取商场地理位置 */
      await this.getMallConfig()
    },
    getDetail() {
      getPunchInActivity({
        id: this.options.id,
      }).then(res => {
        if (!res?.d?.data) {
          return
        }
        const detail = res.d.data
        this.isLoaded = false
        this.setData({
          detail: res.d.data,
          statusText: statusTextList[detail.status + 2],
        })
      })
    },
    getList() {
      const { pageIndex, pageSize } = this.data
      getPunchInRecordList({
        pageSize,
        pageIndex,
        ActivityId: this.options.id,
        myPunchIn: false,
      })
        .then(res => {
          if (!res.d?.data) {
            return
          }
          const { data: list, totalCount } = res.d.data || {}
          const { domain, mallId } = getApp().globalData
          const url = `${domain}a/custom/${mallId}/clock/detail?id=`
          this.setData({
            list: this.data.list.concat(
              list?.map(n => ({
                ...n,
                url: url + n.id,
                clockTime: n?.createTime?.split(' ')[0],
              })),
            ),
            totalCount,
          })
          wx.stopPullDownRefresh()
        })
        .catch(() => {
          wx.stopPullDownRefresh()
        })
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      // wx.stopLocationUpdate({})
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {
      this.data.list = []
      this.pageIndex = 1
      this.data.pageIndex = 1
      this.getList()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      const { totalCount, list } = this.data
      if (totalCount > list.length) {
        this.data.pageIndex += 1
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
      return {}
    },
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
    /**
     * @describe: 打卡
     * @user: holmes
     * @date: 2022/6/9
     * @params:
     * @return:
     */
    async clockHandler() {
      wx.showLoading()
      const { showPopup, mallLocation } = this.data

      /* 获取当前位置 */
      let storeLocation = await this.getCurrentLocation()

      if (!storeLocation) {
        return
      }
      wx.hideLoading()
      this.calcDistance(mallLocation, storeLocation)
      const { declaration, pics, farFormMall } = this.data
      if (farFormMall) {
        this.setData({
          showConfirm: true,
          confirmType: 'outOfRange',
        })
        return
      }
      if (!showPopup) {
        this.setData({
          showPopup: true,
        })
        return
      }
      if (!declaration) {
        common.showToast('请输入打卡宣言')
        return
      }
      if (declaration?.length < 10) {
        common.showToast('打卡宣言不能少于10个字符')
        return
      }
      if (!pics[0]?.filePath) {
        common.showToast('请上传打卡图片')
        return
      }
      this.submit()
    },
    submit() {
      const { declaration: Declaration, pics } = this.data
      punchIn({
        ActivityId: this.options.id,
        Declaration,
        Picture: pics[0]?.filePath,
      }).then(res => {
        if (res.m === 1) {
          this.getDetail()
          this.setData({
            successMsg: res.d.msg,
            showConfirm: true,
            confirmType: 'submitSuccess',
            showPopup: false,
          })
        }
      })
    },
    uploadImage() {
      wx.chooseImage({
        sizeType: ['compressed'],
        sourceType: ['album', 'camera'],
        success: res => {
          this.compressImage(res)
        },
      })
    },
    async autoUploadImg(path) {
      if (this.data.autoUpload) {
        try {
          let res = await common.getUploadImageData(path)
          if (this.data.needCheck) {
            try {
              await common.checkImageFit(res.fullPath)
            } catch (e) {
              return
            }
          }
          this.setImgData([
            {
              path,
              filePath: res.filePath,
            },
          ])
          // eslint-disable-next-line no-empty
        } catch (e) {}
      } else {
        this.setImgData([
          {
            path,
            filePath: '',
          },
        ])
      }
    },
    async compressImage(res) {
      for (let i = 0, len = res.tempFiles.length; i < len; i++) {
        try {
          let wxFilePath = await common.getCompressWxImage(res.tempFiles[i])
          this.autoUploadImg(wxFilePath)
        } catch (e) {
          return
        }
      }
    },
    formatUploadResult(pics) {
      let baseFilePaths = pics.map(item => item.filePath)
      let folderFilePaths = pics.map(item => `${this.data.folder}/${item.filePath}`)
      return { baseFilePaths, folderFilePaths }
    },
    setImgData(currentPics) {
      this.data.pics = currentPics
      this.getImgUrl().then(res => {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
      })
    },
    getImgUrl() {
      return new Promise(async (resolve, reject) => {
        let { pics, needCheck } = this.data
        let isUploaded = pics.every(item => item.filePath !== '')
        if (!isUploaded) {
          wx.showLoading({
            title: '上传图片中',
          })
          for (let i = 0, len = pics.length; i < len; i++) {
            let item = pics[i]
            if (item.filePath === '') {
              try {
                let res = await common.getUploadImageData(item.path)
                if (needCheck) {
                  try {
                    await common.checkImageFit(res.fullPath)
                  } catch (e) {
                    reject()
                    return
                  }
                }
                item.filePath = res.fullPath
              } catch (e) {
                reject()
                return
              }
            }
          }
        }

        this.setData({
          pics,
        })

        let { baseFilePaths, folderFilePaths } = this.formatUploadResult(pics)

        resolve({
          baseFilePaths,
          folderFilePaths,
        })
      })
    },
    closeConfirm() {
      this.setData({
        showConfirm: false,
      })
    },
    refuseAuthHanlder() {
      this.setData({
        showConfirm: false,
      })
    },
  }),
)

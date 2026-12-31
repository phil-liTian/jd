// views/detail/index.js

let $mid = ''


const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js');


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderNo: '', //订单编号
      detailData: {}, //详情数据
      hiddenDetail: true,
      showPageContent: false,
			isIphoneX: getApp().globalData.isIphoneX || false,
			headerHeight: getApp().globalData.statusBarHeight + 44,
      scrollBodyHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      hiddenPop:true,
      hiddenLinkPop: true, //复制链接弹框
      emailDisabled: true,
      emailAddress: '',
      InvoiceMallId:'',//电商发票详情
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
			
      $mid = getApp().globalData.mallId
			
      this.setData({
        InvoiceMallId:common.isNullOrEmpty(this.options.InvoiceMallId)?'':this.options.InvoiceMallId
      })
      this.data.orderNo = this.options.orderno
      this.getDetail()
    },

    //toggle显示详情
    toggleDetail() {
      this.setData({
        hiddenDetail: !this.data.hiddenDetail,
      })
    },

    //下载、预览发票
    downloadFile(e) {
      let d = e.currentTarget.dataset;
      let self = this;
      let isImg = d.url.substring(d.url.length - 3) != 'pdf'
      wx.showLoading({
        title: '下载中..',
      })
      if (isImg) {
        wx.previewImage({
          current: d.url,
          urls: [d.url]
        })
        wx.getImageInfo({
          src: d.url,
          fail(err) {
            wx.hideLoading()
            console.log(err)
          },
          success(res) {
            wx.hideLoading()
            console.log(res)
            wx.saveImageToPhotosAlbum({
              filePath: res.path,
              success: function (data) {
                wx.showToast({
                  title: '保存成功',
                  icon: 'success',
                  duration: 2000,
                })
              },
              fail: function (err) {
                console.log(err)
                if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                  console.log('当初用户拒绝，再次发起授权')
                  common.showToast("图片保存失败，请开启图片保存权限")

                  wx.openSetting({
                    success(settingdata) {
                      console.log(settingdata)
                      if (settingdata.authSetting['scope.writePhotosAlbum']) {
                        console.log(
                          '获取权限成功，给出再次点击图片保存到相册的提示。'
                        )
                      } else {
                        console.log(
                          '获取权限失败，给出不给权限就无法正常使用的提示'
                        )
                      }
                    },
                  })
                }
              },
              complete(res) {
                wx.hideLoading()
                console.log(res)
              },
            })
          }, complete(res) {
            wx.hideLoading()
          },
        })
      } else {
        var fileurl = self.domain + 'a/invoicecenter/' + getApp().globalData.mallId + "/Common/PdfStream?" + 'pdf=' + d.url;
      
        wx.downloadFile({
          url: fileurl,
          success: res => {
            let path = res.tempFilePath
          //	console.log('下载文件成功', path)
            wx.openDocument({
              filePath: path,
              fileType:'pdf',
              showMenu:true,
              success: res => {
                wx.hideLoading();
                //console.log('打开文件成功',res)
              },
              fail: res => {
                wx.hideLoading();
                //console.log('打开文件失败', res)
              },
              complete: res => {
                wx.hideLoading();
                //console.log('打开文件完成', res)
              },
            })
          },
          fail: res => {
            wx.hideLoading();
          },
          complete: res => {},
        })
      }
    },
    inputCallBack(e) {

			let inputName = e.detail.inputName

			this.setData({
				[inputName]: e.detail.value
			})
		
			if (!common.isNullOrEmpty(e.detail.value) && common.isEmail(e.detail.value)) {
        this.setData({
          emailDisabled: false,
        })
      } else {
        this.setData({
          emailDisabled: true,
        })
      }
    },

    sendEmail() {
			let self = this;
			if (this.data.emailDisabled) return

      var postData = {
        MallID: $mid,
        InvoiceOrderNo: this.data.orderNo,
        Email: this.data.emailAddress,
      }

      common.invokeAPI(
        api.ApiRootUrl_Invoicecenter + '/InvoiceEmail/SendEmail',
        postData,
        {
          successCallback: res => {
            self.closeSendPop()
            common.showToast('发票发送成功，请查收')
          },
          errorCallback: res => {
            console.log('errorCallback = ' + JSON.stringify(res))
            common.showToast('发票发送失败，请重试')
          },
        }
      )
    },
    closeSendPop() {
      this.setData({
        hiddenPop: true,
      })
    },
    sendAgain(){
      this.setData({
        hiddenPop:false
      })
    },
    //显示复制链接弹框
    showLinkPop() {
      this.setData({
        hiddenLinkPop: false,
      })
    },
    //关闭复制链接弹框
    closeLinkPop() {
      this.setData({
        hiddenLinkPop: true,
      })
    },
    //复制链接到剪贴板
    copyLink(e) {
      let url = e.currentTarget.dataset.link
      if (common.isNullOrEmpty(url)) {
        common.showToast('链接不存在')
        return
      }
      wx.setClipboardData({
        data: url,
        success: () => {
          wx.showToast({
            title: '已复制',
            icon: 'success',
            duration: 1500,
          })
        },
      })
    },
    //获取开票详情
    getDetail() {
			let self = this;
      let postData = {
        MallID:common.isNullOrEmpty(self.data.InvoiceMallId)? $mid:self.data.InvoiceMallId,
        InvoiceOrderNo: self.data.orderNo,
      }

      common.invokeAPI(
        api.ApiRootUrl_Invoicecenter + 'InvoiceOrder/QueryInvoiceOrder',
        postData,
        {
          successCallback: res => {
            console.log('qqqqqqq',res)

            if (res == null || res.d == null) return
            let data = res.d

            if (
              data.InvoiceStatus == 2 ||
              data.InvoiceStatus == 3 ||
              data.InvoiceStatus == -3
            ) {
              self.setData({
                showPageContent: true,
              })
            } else {
              return
            }

            data.showWxMenu = true
            data.showEmailMenu = true
            data.showPdfBtn = false
            data.showTime = false

            if (data.InvoiceStatus == 3) {
              //开票成功
              if (!common.isNullOrEmpty(data.InvoiceUrl)){
                data.showPdfBtn = true
              }
              data.showTime = true
            } else if (data.InvoiceStatus == -3) {
              //开票失败
              data.showWxMenu = false
              data.showEmailMenu = false
            }

            // 复制链接弹框用：预构造可直接在浏览器下载的链接
            if (!common.isNullOrEmpty(data.InvoiceUrl)) {
              data.pdfLink = self.domain + 'a/invoicecenter/' + getApp().globalData.mallId + '/Common/PdfStream?pdf=' + data.InvoiceUrl
            }
            data.xmlLink = data.XmlUrl || ''
            data.ofdLink = data.OdfUrl || ''
            data.showLinkBtn = !common.isNullOrEmpty(data.pdfLink) || !common.isNullOrEmpty(data.xmlLink) || !common.isNullOrEmpty(data.ofdLink)

            switch (data.WxCardStatus) {
              case 0:
              case -1:
                data.showWxMenu = false
                data.wxMenuText = ''
                break
              case 1:
                data.wxMenuText = '待放入微信卡包'
                break
              case 2:
                data.wxMenuText = '已放入微信卡包'
                break
              default:
                data.wxMenuText = '放入微信卡包失败'
            }

            switch (data.EmailStatus) {
              case 0:
              case -1:
                data.showEmailMenu = false
                data.emailMenuText = ''
                break
              case 1:
                data.emailMenuText = '待发送'
                break
              case 2:
                data.emailMenuText = '已发送至邮箱'
                break
              default:
                data.emailMenuText = '发送至邮箱失败'
            }
            if(!common.isNullOrEmpty(data.Email)){
               self.setData({
                emailAddress:data.Email,
                emailDisabled:false
               })
            }
            if (!common.isNullOrEmpty(data.ProjectList)) {
              self.setData({
                detailData: data,
              })
            }
          },
          errorCallback: res => {
            self.setData({
              showPageContent: false,
            })
          },
        }
      )
    },
  })
)

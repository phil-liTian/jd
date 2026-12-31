const app = getApp()
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const { domain, statusBarHeight, windowHeight } = app.globalData;

Page(
  master.build({
    data: {
      isShowAdd: false,
      current: 0,
      bool: false
    },
    onLoad(options) {
      let { SID, ID } = options;
      this.setData({
        SID,
        ID,
        bool: true
      }, () => {
        this.getPets();
      })
      wx.getSystemInfo({
        success: (res) => {
          console.log(res, '手机')
          let bool = /iPhone 11|iPhone X/.test(res.model);
          this.setData({
            isIphone11: bool
          })
        },
      });
    },
    onShow() {
      let { bool } = this.data,
        ID = common.getCookie('ID', ID);
      ID = ID ? ID : '';

      if (bool) {
        this.setData({
          ID
        }, () => {
          this.getPets();
        })
      }
    },
    changeHandle(e) {
      let { current } = e.detail;
      this.setData({ current })
    },
    //添加和修改
    updateHandle(e) {
      let { id,sid } = e.currentTarget.dataset,
        { SID = 0, AncillaryInfos, current } = this.data;
      if(sid){
        SID=sid
      }
      let gourl = `${domain}a/custom/${getApp().globalData.mallId}/addcare?SID=${SID}&InfoID=${id}`
      common.setCookie('carelength', AncillaryInfos.length)
      common.goRoutePage(gourl);
    },
    getHeight() {
      wx.createSelectorQuery()
        .select('.pets-imgline')
        .fields({ node: true, size: true },
          (res) => {
            let { height } = res||{height:0},
              pageHeight = windowHeight - 44 - statusBarHeight - 76,//66->76
              middleHeight = pageHeight - 59 - height;
            this.setData({
              pageHeight,
              middleHeight
            })
          }
        )
        .exec()
    },
    //获取当前滚动索引
    getCurrent() {
      let { ID, AncillaryInfos } = this.data,
        current = AncillaryInfos.findIndex((item) => {
          return item.ID == ID;
        })
      if (current >= 0) {
        this.setData({
          current
        })
      }
    },
    //获取宠物
    getPets() {
      let { SID } = this.data,
        data = { MallID: getApp().globalData.mallId, SID };

      common.invokeAPI(domain + "api/custom/xtd/GetAncillaryInfoList", data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let { AncillaryInfos, Title, LimitCount } = res.d,
              { SID  } = this.data,
              isShowAdd = AncillaryInfos.length < LimitCount || LimitCount == 0 ? true : false,
              gourl = `${domain}a/custom/${getApp().globalData.mallId}/addcare?SID=${SID}&InfoID=0`;

            if (!AncillaryInfos.length) {
              common.goRoutePage(gourl, 'redirectTo');
              return;
            }

            AncillaryInfos.forEach((item) => {
              item.AncillaryFields.forEach((pet) => {
                if (pet.Type == 15 && pet.Value) {
                  pet.Value = common.formatImgUrl(pet.Value, 622, 418, 0, 100, '_raw')
                }
              })
            });
            
            this.setData({
              isShowAdd,
              Title,
              AncillaryInfos
            }, () => {
              this.getHeight();
              this.getCurrent();
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    }
  })
)
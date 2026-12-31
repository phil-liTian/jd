const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import { getUserAndMallCard2, } from '../../extra/apis/common.js';

Page(
  master.build({
    data: {
      bottomHeight: 0,
      userData: {},
      userAvatar: '',
      benefitsList: [
        {
          title: '华住会85折',
          icon: 'https://i1.ltdhy.com/sp_mall/8d47e8d9-04b9-4826-8a56-621a822c8e3d.png',
          desc: '会员权益描述',
        },
        {
          title: '海航直减优惠',
          icon: 'https://i1.ltdhy.com/sp_mall/8c44eb81-0a87-4981-b850-e4c2d4798a49.png'
        },
        {
          title: '滴滴送券',
          icon: 'https://i1.ltdhy.com/sp_mall/884be2b0-c29c-4374-b54e-fe66d1d82c71.png'
        },
        {
          title: '京东98折',
          icon: 'https://i1.ltdhy.com/sp_mall/814eec66-9905-4b88-81c6-30fe99855c00.png'
        }
      ]
    },

    onLoad() {
      this.safeAreaHandle();
      this.getUserAndMallCard2();
    },

    async safeAreaHandle() {
      let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
      this.setData({
        bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },

    getUserAndMallCard2: function () {
      let self = this;
      getUserAndMallCard2({ MallId: getApp().globalData.mallId })
        .then(res => {
          if (res != null && res.d != null) {
            self.setData({
              userAvatar: res.d.Avatar || getApp().globalData.defaultImgUrl,
              userData: {
                name: res.d.NickName,
                CardTitle: res.d.CardTitle,
              },
            })
            let logo = new Promise((resolve, reject) => {
              wx.downloadFile({
                url: common.formatImgUrl(res.d.Avatar, 120, 120),
                success(res) {
                  self.setData({
                    userAvatar: res.tempFilePath,
                  })
                  resolve()
                },
              })
            }).catch(err => {
              console.log(err)
            })
          }
        })
        .catch(err => {
          console.error('getUserAndMallCard2 error', err);
        });
    },
  }),

)
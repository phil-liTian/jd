// views/user/rights/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { getArticleDetail } = require('../../../../extra/apis/common')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      detail: {},
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      getArticleDetail({
        ID: this.options.id,
      }).then(res => {
        if (res.d) {
          this.setData({
            detail: {
              ...res.d,
              ps: common.formatImgUrl(res.d.ps, null, null, null, null, '_raw'),
            },
          })
        }
      })
    },
  }),
)

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')

Page(
  master.build({
    data: {
      zhifubaoImage: '',
      title:'',
    },
    onShow () {
      this.getTemplateImage()
    },
    //获取 支付宝图片 模板
    async getTemplateImage () {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '恒隆支付宝无感积分图片配置',
      }
      const {
        d: { bizCode, data },
      } = await common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`,
        params
      )
      if (bizCode === 1) {
        if (data.length > 0) {
          let zhifubaoImage =
            data[0]?.elementList[0]?.property?.pointsImage?.value
          zhifubaoImage && (zhifubaoImage = common.formatImgUrl(zhifubaoImage))
          let title = 
            data[0]?.elementList[0]?.property?.pointsImage?.name
          this.setData({
            zhifubaoImage,
            title,
          })
        }
      }
    },
  })
)

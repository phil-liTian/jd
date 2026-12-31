const master = require('../../../utils/app/master')
import { getArticleContent, getMallExtentionConfig } from '../../../extra/apis/common'
import { getPolyImageURL } from '../../../extra/apis/user/index'
Page(
  master.build({
    data: {
      content: {},
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    },
    onLoad() {
      getMallExtentionConfig({
        ConfigKey: 'virtualImageArticleId',
      }).then(res => {
        if (res.d) {
          const ConfigValue = JSON.parse(res.d?.ConfigValue)
          this.setData({
            title: ConfigValue?.title,
          })
          this.getContent(ConfigValue?.id)
        }
      })

      this.getPolyImageURL()
    },
    /**
     * @describe: 获取虚拟形象图片
     * @user: holmes
     * @date: 2022/7/21
     * @params:
     * @return:
     */
    getPolyImageURL() {
      getPolyImageURL().then(res => {
        if (res.d) {
          this.setData({
            virtualImage: res.d,
          })
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
        }
      })
    },
    getContent(id) {
      getArticleContent({
        id,
      }).then(res => {
        if (res.d) {
          this.setData({
            content: res.d,
          })
        }
      })
    },
  }),
)

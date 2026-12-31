const common = require("../../../../utils/common.js")
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.list) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String | Number,
      value: 0,
    },
  },

  data: {
    ui: {},
    // mock 数据兜底（无真实消息时展示）
    newsList: [
      {
        id: 1,
        cover:
          "https://i1.mallcoo.cn/sp_mall/83afj8e5-9b8a-43e7-81d0-fb7332ea8e84.png",
        title: "上海荟聚屋顶儿童乐园撒欢登场",
        date: "2026.1.23",
      },
      {
        id: 2,
        cover:
          "https://i1.mallcoo.cn/sp_mall/8ca5j977-2f4b-4778-add7-00856bc52b81.png",
        title: "上海荟聚屋顶儿童乐园撒欢登场",
        date: "2026.1.23",
      },
    ],
    // 静态 UI 资源
    mainIcon:
      "https://i1.mallcoo.cn/sp_mall/8ba7j9c3-f00a-494c-b1a0-d29590bf7f5c.png",
    titleImgKuai:
      "https://i1.mallcoo.cn/sp_mall/83a0j0d5-80c9-4d18-a8f8-2385b4ad7aa3.png",
  },

  methods: {
    handleMessageObj(message) {
      // 将 mcObj.list 字段映射为 newsList 格式
      const raw = message.ui.mcObj.list || []
      const newsList = raw.map(item => ({
        id: item.id,
        cover: item.photo,
        title: item.title,
        date: item.publishTime ? item.publishTime.replace(/\//g, '.') : '',
      }))
      this.setData({ ui: message.ui, newsList })
    },

    onNewsItemTap(e) {
      const { id, index } = e.currentTarget.dataset
      const app = getApp()
      const mallId = app.globalData.mallId
      const domain = app.globalData.domain
      common.goRoutePage(`${domain}a/content/${mallId}/article/detail?id=${id}`)
    },
  },
})

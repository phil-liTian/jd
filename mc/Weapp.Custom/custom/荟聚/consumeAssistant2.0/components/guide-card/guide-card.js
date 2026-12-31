// 4012 · 游逛指南 HUIJU_GUIDE
// mcObj: { list: [{ type: 1|2|3, typeName: '活动'|'优惠'|'新品', imageUrl: 'xxx' }] }
Component({
  properties: {
    // ===== MC 消息接入 =====
    message: {
      type: Object,
      value: {},
      observer(newVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String | Number,
      value: 0,
    },
    iconParking: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/84aai9a2-0d3b-457b-8c83-27d46206be6f.png',
    },
    iconParkTextImage: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/88d4g8d4-2ac1-45d6-91ad-5bd3bcb9811a.png',
    },
    fingerIcon: {
      type: String,
      value: 'https://img12.360buyimg.com/ling/jfs/t1/503065/2/10495/1267/6a87c20cF89a8cdff/027602401acffebf.png',
    },
    // ===== 静态 UI 资源 =====

    tipText: {
      type: String,
      value: '左右滑动查看更多，点击单张图片可放大查看',
    },
    descText: {
      type: String,
      value: '您的专属商场游逛指南已生成！内容涵盖「商场活动」、「新品发布」与「优惠福利」三大板块，快跟着指南开启您的探索之旅吧！',
    },
  },

  data: {
    ui: {},
    activeIndex: 0,
    // mock 数据兜底（无真实消息时展示）
    imageList: [
      {
        type: 1,
        typeName: '活动',
        url: 'https://img30.360buyimg.com/ling/jfs/t1/498615/23/15011/627766/6a87c20dF5facb7c0/02761f2374cb2305.png',
      },
      {
        type: 2,
        typeName: '优惠',
        url: 'https://img12.360buyimg.com/ling/jfs/t1/491399/29/15014/699380/6a87c20dFba2b60ea/02761f23744c18c3.png',
      },
      {
        type: 3,
        typeName: '新品',
        url: 'https://img12.360buyimg.com/ling/jfs/t1/491399/29/15014/699380/6a87c20dFba2b60ea/02761f23744c18c3.png',
      },
    ],
  },

  methods: {
    // 将 mcObj.list 映射为组件内部 imageList 格式
    handleMessageObj(message) {
      const mcObj = message.ui.mcObj || {}
      const raw = Array.isArray(mcObj.list) ? mcObj.list : []
      // 过滤掉没有图片地址的项，避免出现空白轮播页
      const imageList = raw
        .filter(item => item && item.imageUrl)
        .map(item => ({
          type: item.type,
          typeName: item.typeName || '',
          url: item.imageUrl,
        }))

      const data = { ui: message.ui, activeIndex: 0 }
      // 无有效数据时保留 mock 兜底，避免卡片渲染空白
      if (imageList.length) {
        data.imageList = imageList
      }
      this.setData(data)
    },

    handleSwiperChange(e) {
      this.setData({ activeIndex: e.detail.current })
    },

    onImageTap(e) {
      const { index } = e.currentTarget.dataset
      const list = this.data.imageList || []
      if (!list.length) return

      const item = list[index]
      if (!item || !item.url) return

      // 交由页面弹出自定义图片弹窗（避免组件被滚动容器层叠上下文限制）
      this.triggerEvent('imagetap', { index, item, url: item.url })
    },
  },
})

const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common')
Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      statusMap: {
        1: {
          //待审批
          icon:
            'https://i1.mallcoo.cn/sp_mall/8d4alf40-95c4-4afc-980f-063e22abc3b5.png',
          oneColor: '#727272',
          text: '调整中',
        },
        2: {
          //成功
          icon:
            'https://i1.mallcoo.cn/sp_mall/8f4bl20a-aee8-4ca1-875d-5259ed39c32e.png',
          oneColor: '#2E9076',
          text: '已完成',
        },
        4: {
          //成功
          icon:
            'https://i1.mallcoo.cn/sp_mall/8f4bl20a-aee8-4ca1-875d-5259ed39c32e.png',
          oneColor: '#2E9076',
          text: '已完成',
        },
        3: {
          icon:
            'https://i1.mallcoo.cn/sp_mall/8b42l043-71ec-43f1-8340-f28f5d3a3efe.png',
          oneColor: '#E05050',
          text: '已驳回',
          refresherTriggered: false,
        },
      },
      pages: {
        pageIndex: 1,
        pageSize: 10,
      },
      safeAreaBottom:0,
      list: [],
      refresherTriggered:false,
      isNext:true, //是否可以下一页
    },
    onLoad () {
      this.computedBottom()
      this.getList()
    },
    onShow () {
    },
    computedBottom () {
      const systemInfo = wx.getSystemInfoSync()
      const safeArea = systemInfo.safeArea
      const screenHeight = systemInfo.screenHeight
      const bottomSafeArea = screenHeight - safeArea.bottom
      this.setData({
        safeAreaBottom: bottomSafeArea,
      })
    },
    async onRefresh () {
      this.setData({refresherTriggered:true,'pages.pageIndex':1,isNext:true,list:[]})
      await this.getList()
      this.setData({refresherTriggered:false})
    },
    async getList () {
      const { domain, mallId } = getApp().globalData
      const { d } = await common.invokeAPI(
        `${domain}api/customv3/HL/GetMembershipChangeHistory `,
        {
          MallID: mallId,
          ...this.data.pages,
        }
      )
      if (d.bizCode === 1) {
        if(d.data?.length === 0){
          this.setData({isNext:false})
          return
        }
        const list = d.data.map(i => {
          return {
            ...i,
            ApplyTimeFormat: this.formatDate(i.ApplyTime),
            ExecuteTimeFormat: this.formatDate(i.ExecuteTime),
            ...this.data.statusMap[i.AuditStatus],
          }
        })
        this.setData({ list:[...this.data.list,...list] })
      }
    },
    formatDate (str) {
      if (!str) return str
      str = str.split(' ')[0]
      const [y, m, d] = str.split('-')
      return `${y}年${m}月${d}日`
    },
    scrolltolower (){
      if(this.data.isNext){
        const pageIndex = this.data.pages.pageIndex + 1
        this.setData({'pages.pageIndex':pageIndex})
        this.getList()
      }
    },
  })
)

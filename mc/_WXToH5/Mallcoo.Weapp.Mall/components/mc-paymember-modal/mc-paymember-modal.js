const app = getApp()
const common = require('../../utils/common.js')
Component({
  properties: {
    data: {
      type: Object,
      value: {},
      observer: function(val) {
        // console.log(val)
        this.setData({
          style: val.MemberCardStyle,
          MarginTop: val.MarginTop,
          TitleStyle: val.TitleStyle,
          TitleColer: val.TitleColer,
          TitleImg: common.formatImgUrl(val.TitleImg, 48, 48, 4, 100, '_raw'),
          NameColor: val.NameColor,
          DescColor: val.DescColor,
          SplitLineColor: val.SplitLineColor,
          ShowCountByLine: val.ShowCountByLine,
          Showeffect: val.Showeffect,
          rowWidth: `${Math.floor(100/val.ShowCountByLine * 100)/100}%`,
          lineNum: val.RevealRows,
        })
      }
    }
  },
  data: {
    style: 2,
    MarginTop: '',
    TitleStyle: '',
    TitleColer: '',
    TitleImg: '',
    NameColor: '',
    DescColor: '',
    SplitLineColor: '',
    titleIcon: common.formatImgUrl('sp_mall/7a55m0c4-a9df-4656-adda-c5b5b17e4d10.png', 20, 20, 1, 100, '_raw'),
    ShowCountByLine: 3,
    Showeffect: 1,
    rowWidth: '33.33%',
    lineNum: 1,
    list: [],
    listItems: 0,
    Title: '',
    showTitle: false,
  },
  methods: {
    getAll(CardLevelID='', CardLevelName="") {
      const _this = this
      common.invokeAPI(app.globalData.domain+'a/vip/api/MemberPlus/GetByCardLevelID', {MallID: app.globalData.mallId, CardLevelID}, {
        successCallback: (res) => {
          if(res.m === 1) {
            _this.setData({
              list: res.d.PrivilegeList.map(m => {
                m.Photo = common.formatImgUrl(m.Photo, 100, 100, 1, 80, '_row')
                m.mppDetailUrl = app.globalData.domain + 'a/vip/' + app.globalData.mallId + '/Privilege/Detail?id=' + m.ID + '&cardlevelid=' + CardLevelID
                m.SubName = m.SubName ? m.SubName : ''
                return m
              }),
              Title: CardLevelName + '专享' + res.d.PrivilegeList.length + '项权益',
              showTitle: true,
            })
            _this.countListItems()
          }
        }
      })
    },
    countListItems() {
      const listNum = this.data.list.length
      const lineNum = this.data.lineNum
      const rows = this.data.ShowCountByLine
      this.setData({
        listItems: Math.ceil(listNum/(lineNum*rows))
      })
    },
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
  },
  lifetimes: {
    ready() {
      this.getAll()
    }
  }
})

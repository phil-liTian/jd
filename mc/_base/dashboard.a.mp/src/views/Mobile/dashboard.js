import initMarkV1 from '@/script/bookmarkV1/initMarkV1'
import initMarkV2 from '@/script/bookmarkV2/initMarkV2'

let dashbdjs = {
  getChartData: (_this, BI_config, v, el, i, scheduler) => {
    //卡片根据 1.0 还是 2.0 来区分处理
    let chart = {}
    if (el.version == '2.0') {
      chart = initMarkV2.init(_this, BI_config, v, el, i)
    } else {
      chart = initMarkV1.init(_this, BI_config, v, el, i)
    }
    const mobilebookmarks = _this.dashboard?.mobileSettings?.bookmarks ?? []
    let findsettings = ''
    if (mobilebookmarks && mobilebookmarks.length > 0) {
      findsettings = mobilebookmarks.find(x => x.id === chart.id)
    }
    if (findsettings && findsettings.settings) {
      chart.cardinfos.settings = JSON.parse(findsettings.settings)
    }
    _this.chartdatacache.push(chart)
    _this.chartData.push(chart)

    if (_this.position.length === _this.bookmarks.length) {
      _this.gridData = _this.position
      _this.gridData2 = _this.position
      _this.chartData = _this.chartdatacache
    }
    if (el.version == '2.0') {
      initMarkV2.searchRequest2(_this, i, scheduler)
    } else {
      initMarkV1.searchRequest(_this, i)
    }
  },
}
export default dashbdjs

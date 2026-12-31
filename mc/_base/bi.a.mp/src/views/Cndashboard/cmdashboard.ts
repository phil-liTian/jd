import storeGlobal from '@/stores/global'
import _ from 'lodash'
import { postComplexreportInjection, getComplexreportSearch } from '@/api/biapi'
import commonSheetJs from '@/script/commonSheet'
import bus from '@/plugin/bus'
const cnDashboardJs = {
  initChartDefinition({ bookmark }) {
    // 文本 筛选器
    if (['text', 'filter'].includes(bookmark.category)) {
      const definition = JSON.parse(bookmark.definition)
      definition.settings.elementSet = definition.settings.elementSet && JSON.parse(definition.settings.elementSet)
      return {
        id: bookmark.id,
        category: bookmark.category,
        name: bookmark.name,
        definition,
        loading: false,
      }
    } else if (bookmark.category == 'complexreport') {
      const definition = JSON.parse(bookmark.definition)
      return {
        id: bookmark.id,
        category: bookmark.category,
        name: bookmark.name,
        definition,
        cardData: null,
        loading: true,
      }
    }
  },
  async initChartData({ bookmark, scheduler, datasets, refresh }) {
    if (scheduler) {
      await scheduler.add(() => {
        return cnDashboardJs.getSearchData({ bookmark, datasets })
      })
    } else {
      return cnDashboardJs.getSearchData({ bookmark, datasets, refresh })
    }
  },
  async getSearchData({ bookmark, datasets, refresh }) {
    let param = { id: bookmark.id, datasets: datasets || [] }
    if (refresh) {
      param.forceRefresh = true
    }
    const res = await postComplexreportInjection(param)
    try {
      const complexreportRes = await cnDashboardJs.searchPolling(res)
      bus.emit('search-end', { bookmark, searchData: complexreportRes })
      return complexreportRes
    } catch (e) {}
  },

  async searchPolling(res: any) {
    if (res && res.code === 200) {
      return res.data // 当 code 为 200 时，直接返回 res.data
    } else if (res && res.code === 201) {
      return new Promise((resolve) => {
        setTimeout(async () => {
          try {
            const newres = await getComplexreportSearch(res.data.requestID)
            if (newres && newres.code == 200) {
              const result = await cnDashboardJs.searchPolling(newres)
              resolve(result)
            } else if (newres && newres.code == 202) {
              const result = await cnDashboardJs.searchPolling(res)
              resolve(result)
            } else if (newres && newres.code == 201) {
              const result = await cnDashboardJs.searchPolling(newres)
              resolve(result)
            } // 递归调用 searchPolling 函数，并将结果返回
          } catch (e) {
            resolve([])
          }
        }, 2000)
      })
    }
  },

  // 获取卡片上筛选器集合
  addDatasets(chart) {
    const findChart = _.cloneDeep(chart)
    let dataSets: any = []
    for (let key in findChart.filterSets) {
      const findIdx = dataSets.findIndex((x) => x.id == findChart.filterSets[key].id)
      if (findIdx >= 0) {
        dataSets[findIdx].prefilter.conditions = dataSets[findIdx].prefilter.conditions.concat(findChart.filterSets[key].prefilter.conditions)
      } else {
        dataSets = dataSets.concat(findChart.filterSets[key].dataSets)
      }
    }
    // 合并相同事件的数据
    let newdatasets: any = []
    dataSets.forEach((x: any) => {
      const findIdx = newdatasets.findIndex((c: any) => c.id == x.id)
      if (findIdx >= 0) {
        newdatasets[findIdx].prefilter.conditions = newdatasets[findIdx].prefilter.conditions.concat(x.prefilter.conditions)
      } else {
        newdatasets = newdatasets.concat(x)
      }
    })
    // 清掉value 空的选项
    newdatasets = newdatasets.filter((x) => {
      x.prefilter.conditions = x.prefilter.conditions.filter((c) => c.values.length)
      return x.prefilter.conditions.length
    })
    return newdatasets
  },
}

export default cnDashboardJs

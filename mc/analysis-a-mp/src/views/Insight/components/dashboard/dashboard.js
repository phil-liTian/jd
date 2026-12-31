import _ from 'lodash'
import initMarkV2 from './initMarkV2'

const dashbdjs = {
  addChartData: ({ _this, el, idx, scheduler = '', enableTGI }) => {
    let chart = {}
    chart = initMarkV2.init({ _this, el, idx })
    chart.uniqueID = _this.selectionDetail.targets[0].result.uniqueID
    chart.targetData = _this.selectionDetail.targets[0]
    chart.bookmark.definition.parameter.prefilter = {
      conditions: [
        {
          category: 'user',
          code: 'user_temp_tag',
          dataType: 'Tag',
          operator: 'tag_eq',
          values: [_this.selectionDetail.targets[0].result.uniqueID],
        },
      ],
      operator: 'and',
    }
    _this.chartData.push(chart)
    initMarkV2.searchRequest2({
      _this,
      chart,
      idx,
      enableTGI,
    })
  },
  updateSingleChartData({ _this, el, idx, enableTGI }) {
    let chart = {}
    chart = initMarkV2.init({ _this, el, idx })
    chart.uniqueID = _this.selectionDetail.targets[0].result.uniqueID
    chart.targetData = _this.selectionDetail.targets[0]
    chart.bookmark.definition.parameter.prefilter = {
      conditions: [
        {
          category: 'user',
          code: 'user_temp_tag',
          dataType: 'Tag',
          operator: 'tag_eq',
          values: [_this.selectionDetail.targets[0].result.uniqueID],
        },
      ],
      operator: 'and',
    }
    _this.chartData[idx] = chart
    initMarkV2.searchRequest2({
      _this,
      chart,
      idx,
      enableTGI,
    })
  },
  updateChartData({ _this, el, idx, enableTGI, newTarget }) {
    let chart = {}
    chart = initMarkV2.init({ _this, el, idx })
    chart.uniqueID = _this.chartData[idx].uniqueID
    chart.targetData = _this.chartData[idx].targetData
    if (newTarget) {
      chart.uniqueID = newTarget.result.uniqueID
      chart.targetData = newTarget
    }
    chart.bookmark.definition.parameter.prefilter = {
      conditions: [
        {
          category: 'user',
          code: 'user_temp_tag',
          dataType: 'Tag',
          operator: 'tag_eq',
          values: [chart.uniqueID],
        },
      ],
      operator: 'and',
    }
    _this.chartData[idx] = chart
    initMarkV2.searchRequest2({
      _this,
      chart,
      idx,
      enableTGI,
    })
  },

  addCompareChartData: ({ _this, el, scheduler = '', enableTGI }) => {
    _this.selectionDetail.targets.forEach(x => {
      const idx = _this.chartData.length
      let chart = {}
      chart = initMarkV2.init({ _this, el, idx })
      chart.uniqueID = x.result.uniqueID
      chart.targetData = _this.selectionDetail.targets[0]
      chart.bookmark.definition.parameter.prefilter = {
        conditions: [
          {
            category: 'user',
            code: 'user_temp_tag',
            dataType: 'Tag',
            operator: 'tag_eq',
            values: [x.result.uniqueID],
          },
        ],
        operator: 'and',
      }
      _this.chartData.push(chart)
      initMarkV2.searchRequest2({
        _this,
        chart,
        idx,
        enableTGI,
      })
      _this.copyChartData.push({})
    })

    return
    chart.targetPrefilters = _this.selectionDetail.targets.map(x => {
      return {
        prefilter: {
          conditions: [
            {
              category: 'user',
              code: 'user_temp_tag',
              dataType: 'Tag',
              operator: 'tag_eq',
              values: [x.result.uniqueID],
            },
          ],
          operator: 'and',
        },
      }
    })
    _this.chartData.push(chart)
    _this.selectionDetail.targets.forEach(x => {
      chart.bookmark.definition.parameter.prefilter = {
        conditions: [
          {
            category: 'user',
            code: 'user_temp_tag',
            dataType: 'Tag',
            operator: 'tag_eq',
            values: [x.result.uniqueID],
          },
        ],
        operator: 'and',
      }

      initMarkV2.searchRequest2({ _this, chart, idx })
    })
  },
  addNewCompareChartData: ({ _this, el, scheduler = '', enableTGI }) => {
    const lastTarget = _this.selectionDetail.targets[_this.selectionDetail.targets.length - 1]
    const idx = _this.chartData.length
    let chart = {}
    chart = initMarkV2.init({ _this, el, idx })
    chart.uniqueID = lastTarget.result.uniqueID
    chart.targetData = _this.selectionDetail.targets[0]
    chart.bookmark.definition.parameter.prefilter = {
      conditions: [
        {
          category: 'user',
          code: 'user_temp_tag',
          dataType: 'Tag',
          operator: 'tag_eq',
          values: [lastTarget.result.uniqueID],
        },
      ],
      operator: 'and',
    }
    _this.chartData.push(chart)
    initMarkV2.searchRequest2({
      _this,
      chart,
      idx,
      enableTGI,
    })
    _this.copyChartData.push({})
  },
}

export default dashbdjs

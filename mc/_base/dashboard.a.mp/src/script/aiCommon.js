let aiCommonJs = {
  getCardDatasets({ chartd }) {
    let analyses = []
    let injection = {}

    const contrastObj = {
      nocontrast: 'Current',
      contrast: 'Contrast',
      last: 'Last',
      circle: 'Circle',
      lastAndCircle: 'LastAndCircle',
      lastandcircle: 'LastAndCircle',
    }
    if (chartd.searchCode == 'combination') {
      analyses = chartd.reqObj.cardlist
        .filter(x => x.injectsearchparam && x.cardtype != 'word')
        .map(x => {
          return {
            id: x.bookmark.id,
            columns: x.data.columns.map(c => {
              return {
                alias: c.alias,
                fullAlias: c.fullAlias,
                title: c.title,
                unit: c.unit,
              }
            }),
          }
        })

      const reqObj = chartd.reqObj
      if (reqObj.contrastType) {
        injection['contrastType'] = contrastObj[reqObj.contrastType]
      }
      if (reqObj.timeRange) {
        injection['timeRanges'] = reqObj.timeRange
      }
      if (reqObj.injectedArguments.prefilter) {
        injection['prefilter'] = reqObj.injectedArguments.prefilter
      }
    } else {
      const chartdata = chartd.data || chartd.rawdata
      analyses = [
        {
          id: chartd.id,
          columns:
            chartdata &&
            chartdata.columns.map(x => {
              return {
                alias: x.alias,
                fullAlias: x.fullAlias,
                title: x.title,
                unit: x.unit,
              }
            }),
        },
      ]
      const injectsearchparam = chartd.injectsearchparam
      if (injectsearchparam && injectsearchparam.contrastType) {
        injection['contrastType'] = contrastObj[injectsearchparam.contrastType]
      }
      if (injectsearchparam && injectsearchparam.timeRanges) {
        injection['timeRanges'] = injectsearchparam.timeRanges
      }
      if (injectsearchparam && injectsearchparam.preFilter) {
        injection['preFilter'] = injectsearchparam.preFilter
      }
      if (injectsearchparam && injectsearchparam.groups) {
        injection['groups'] = injectsearchparam.groups
      }
    }

    return { analyses, injection }
  },
  getCardsNumbers({ chartData, checkedCards }) {
    const filterCards = chartData.filter(x => checkedCards.includes(x.id))
    let rowsLen = 0
    filterCards.forEach(x => {
      if (x.searchCode == 'combination') {
        x.reqObj.cardlist.forEach(c => {
          if (c.cardtype != 'word' && c.data && c.data.rows) {
            rowsLen += c.data.rows.length
          }
        })
      } else {
        if (x.data && x.data.rows) {
          rowsLen += x.data.rows.length
        }
      }
    })
    return rowsLen
  },
  getAllCardsNumbers({ chartData }) {
    return chartData.map(x => {
      if (x.searchCode == 'combination') {
        let rowsLen = 0
        x.reqObj.cardlist.forEach(c => {
          if (c.cardtype != 'word' && c.data && c.data.rows && !c.option.noData) {
            rowsLen += c.data.rows.length
          }
        })
        return {
          id: x.id,
          numbers: rowsLen,
        }
      } else {
        return {
          id: x.id,
          numbers: (!x.option.noData && x.data && x.data.rows && x.data.rows.length) || 0,
        }
      }
    })
  },
}

export default aiCommonJs

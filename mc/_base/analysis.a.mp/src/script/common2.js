import BI_config from '@/utils/config'
let commJs2 = {
  initMetaData(actor, metadata) {
    let d = metadata.map(m => {
      let t = {}
      t.groupName = m.groupName
      t.events = m.events.filter(k => {
        return k.actors.includes(actor)
      })
      return t
    })
    return d
  },
  isSameGroup(item, d) {
    let samename = true
    let curevt = []
    d.forEach(g => {
      if (g.child[0].properties && g.child.length > 1) {
        g.child.forEach(c => {
          if (c.child) {
            c.child.forEach(c2 => {
              const cur = c2.properties.find(p => {
                return p.code == item.code && p.name == item.name
              })
              if (cur) {
                curevt = g.child
              }
            })
          } else {
            const cur = c.properties.find(p => {
              return p.code == item.code && p.name == item.name
            })
            if (cur) {
              curevt = g.child
            }
          }
        })
      }
    })
    curevt.forEach(c => {
      if (c.child) {
        c.child.forEach(c2 => {
          const cur = c2.properties.find(p => {
            return p.name == item.name
          })
          if (!cur) {
            samename = false
          }
        })
      } else {
        const cur = c.properties.find(p => {
          return p.name == item.name
        })
        if (!cur) {
          samename = false
        }
      }
    })
    return curevt.length > 0 ? samename : false
  },

  // cascader 增加关键字搜索相关
  filterCascad() {},
  hideCascader() {},

  //千分位
  thousandBitNum: num => {
    num = typeof num == 'number' ? num.toString() : num
    if (num.indexOf('.') !== -1) {
      let nums = num.split('.')
      const num0 = nums[0].replace(/(\d)(?=(?:\d{3})+$)/g, '$1,')
      num = String(num0) + '.' + nums[1]
    } else {
      num = num.replace(/(\d)(?=(?:\d{3})+$)/g, '$1,')
    }
    return num
  },

  //跳转
  onRedirection(_this, item, k, col, type, parameter, isadvance) {
    if (!_this.$commonJs._point('BI_F0003')) {
      _this.$alert(`您的权限不足, 无法查看明细`, '提示', {
        confirmButtonText: '我知道了',
      })
      return false
    }
    let analysisType = type.category ? type.category : type
    let enablePivot = _this.opts.enablePivot || _this.opts?.styleSet?.enablePivot
    const cardid =
      enablePivot === 'closed'
        ? Number(k.split('_')[0])
        : enablePivot === 'full'
        ? Number(item.prop.split('_')[0])
        : Number(
            k
              .split('[&]')
              .pop()
              .split('_')[0]
          )
    let rows = _this.orginResult.rows
    let columns = []
    if (isadvance) {
      // columns = _this.chartoption.searchParam.columns
      //   .filter(x => {
      //     return cardid === x.bookmarkID
      //   })
      //   .map(x => {
      //     x.id_alias = x.bookmarkID + '_' + x.alias
      //     return x
      //   })
      columns = _this.orginResult.columns.filter(x => {
        return x.alias.includes(cardid)
      })
    } else {
      columns = _this.orginResult.columns
    }

    let groups = JSON.parse(JSON.stringify(parameter.groups || []))
    // 单条数据
    let row = item
    if (enablePivot === 'full') {
      row = rows[k.split('_')[1]]
    }
    if (enablePivot == 'part') {
      let currow = rows.filter(x => {
        let sys = item[_this.groupskey[0]] + '[|]' + k.split('[&]')[0]
        return sys == x.sys_gen_key
      })
      row = currow[0]
    }
    let query = {}
    // 标签回跳搭建地址
    query.referer = window.location.href

    let enablealias = enablePivot === 'full' ? item['prop'] : enablePivot === 'part' ? k.split('[&]')[1] : k
    if (isadvance) {
      const _idx = enablealias.indexOf('_')
      enablealias = enablealias.substring(_idx + 1)
    }
    //点击列
    k = enablePivot === 'full' ? item['prop'] : enablePivot === 'part' ? k.split('[&]')[1] : k
    let curevent = columns.find(x => {
      return isadvance ? x.alias == k : x.alias == k
    })
    if (analysisType == 'behavior') {
      query.filter = parameter.filter
      query.prop = {
        alias: enablealias,
        value: item[k],
      }
      // 事件id
      // 事件名称
      query.eventID = curevent.eventID
      query.actor = curevent.clickableType
      let event = parameter.events.find(x => {
        return curevent.eventID == x.id
      })
      let measure = event.measures.find(x => {
        return curevent.code == x.code
      })
      query.eventName = measure.text
      // 对比类型
      let contrastType = 'Current'
      if (k.match(/_last$/)) {
        contrastType = 'Last'
      }
      if (k.match(/_circle$/)) {
        contrastType = 'Circle'
      }
      if (k.match(/_contrast$/)) {
        contrastType = 'Contrast'
      }
      // if (parameter.enableHistory) query.enableHistory = true
      query.contrastType = isadvance ? 'Current' : contrastType
      // 时间
      query.timeRanges = isadvance ? commJs2.getAdvanceTimeRanges(_this.chartoption.searchRes.timeRanges, contrastType) : parameter.timeRanges
      // groups 分组数据
      query.groups = groups.filter(x => !x.eventID || x.eventID == query.eventID)
      commJs2.getFormatValue(cardid, query.groups, analysisType, columns, contrastType, row, isadvance)

      if (query.filter) {
        query.filter.conditions = query.filter.conditions.filter(x => !x.eventID || x.eventID == query.eventID)
      }
    } else if (analysisType == 'attribute') {
      query.filter = parameter.filter
      query.prop = {
        alias: enablealias,
        value: item[k],
      }
      // 属性分析 user_fixed_user_mid_distinct_circleRate 取user
      query.actor = curevent.clickableType
      // groups 分组数据
      // groups.forEach(group => {
      //   let alias =
      //     analysisType == 'advance'
      //       ? columns.find(x => {
      //           return x.code == group.code
      //         }).alias
      //       : group.alias
      //   let rawalias = `${alias}_raw`
      //   if (row[rawalias]) {
      //     group.value = row[rawalias]
      //   } else {
      //     group.value = row[alias]
      //   }
      //   delete group.alias
      //   delete group.mode
      //   delete group.dataType
      //   delete group.eventID
      // })
      query.groups = groups
      commJs2.getFormatValue(cardid, query.groups, analysisType, columns, '', row, isadvance)
    } else if (analysisType == 'segment') {
      query.filter = parameter.filter
      query.prop = {
        alias: enablealias,
        value: item[k],
      }

      let que = _this.$commonJs.getUrl(_this.$route.hash)
      query.actor = curevent.clickableType
      query.uniqueID = que.uniqueID
      query.segmentName = que.segmentName
    } else if (analysisType == 'template') {
      query = JSON.parse(JSON.stringify(_this.chartoption.searchParam))
      // 高级分析
      if (isadvance) {
        let contrastType = 'Current'
        if (k.match(/_last$/)) {
          contrastType = 'Last'
        }
        if (k.match(/_circle$/)) {
          contrastType = 'Circle'
        }
        if (k.match(/_contrast$/)) {
          contrastType = 'Contrast'
        }
        query = JSON.parse(JSON.stringify(parameter))
        query.components.forEach(x => {
          if (x.type === 'TimePicker') {
            // x.timeRange = _this.chartoption.searchParam.timeRanges[0]
            x.timeRange = commJs2.getAdvanceTimeRanges(_this.chartoption.searchRes.timeRanges, contrastType, 'template')
          }
        })
      }
      query.actor = curevent.clickableType
      query.name = _this.chartoption.chartSetting.nameCN || _this.chartoption.chartSetting.nameEN
      const usage = type.usage

      let tempgroup = columns.filter(x => {
        return x.usage == 'Group'
      })
      if (usage == 'Common') {
        let posgroup = commJs2.getTemplateFormatValue(tempgroup, row, isadvance)

        let position = {
          type: 'Position',
          positions: [
            {
              alias: enablealias,
              value: item[k],
              usage: 'Measure',
            },
            ...posgroup,
          ],
        }
        query.components.push(position)
      } else if (usage == 'Path') {
        let position = {
          type: 'Position',
          positions: [
            {
              alias: enablealias,
              value: item[k],
              usage: 'Measure',
            },
            {
              alias: 'path',
              value: item['path_raw'],
              usage: 'Group',
            },
          ],
        }
        query.components.push(position)
      } else if (usage == 'Association') {
        let posgroup = commJs2.getTemplateFormatValue(tempgroup, row, isadvance)
        let position = {
          type: 'Position',
          positions: [
            {
              alias: enablealias,
              value: item[k],
              usage: 'Measure',
            },
            ...posgroup,
          ],
        }
        query.components.push(position)
      } else if (usage == 'Scatter') {
        let posgroup = commJs2.getTemplateFormatValue(tempgroup, row, isadvance)
        if (k == 'total') {
          let position = {
            type: 'Position',
            positions: [
              {
                alias: enablealias,
                value: item[k],
                usage: 'Measure',
              },
              ...posgroup,
            ],
          }
          query.components.push(position)
        } else {
          const scatter_event = _this.chartoption.searchParam.components.find(x => {
            return x.type == 'Scatter'
          }).events
          const preset = scatter_event[0].measures[0].preset

          let groupval = col['fullAlias'].split('duration_')[1]
          let position = {
            type: 'Position',
            positions: [
              {
                alias: 'count',
                value: item[k],
                usage: 'Measure',
              },
              {
                alias: 'm0',
                value: ['discrete', 'accumulate'].includes(preset) ? Number(groupval.replace(/[^0-9]/gi, '')) : groupval,
                usage: 'Group',
              },
              ...posgroup,
            ],
          }
          query.components.push(position)
        }
      } else if (usage == 'Retention') {
        let posgroup = commJs2.getTemplateFormatValue(tempgroup, row, isadvance)
        if (k == 'total') {
          let position = {
            type: 'Position',
            positions: [
              {
                alias: enablealias,
                value: item[k],
                usage: 'Measure',
              },
              ...posgroup,
            ],
          }
          query.components.push(position)
        } else {
          let position = {
            type: 'Position',
            positions: [
              {
                alias: 'count',
                value: item[k],
                usage: 'Measure',
              },
              {
                alias: 'duration',
                value: Number(col['fullAlias'].split('duration_')[1]),
                usage: 'Group',
              },
              ...posgroup,
            ],
          }
          query.components.push(position)
        }
      }
    }
    let urlquery = _this.$commonJs.setUrl(query)
    let routes = _this.$router.resolve({
      path: `${BI_config.analysisProxy}/${analysisType}/entityList/${_this.$route.params.projectID}/${query.actor}`,
      hash: urlquery,
    })
    window.open(routes.href)
  },
  // 时间格式化的取正确的值
  getFormatValue(cardid, groups, analysisType, columns, contrastType, row, isadvance) {
    groups.forEach(group => {
      // 分组会返回不同的参数
      let alias = '',
        alias_contrastType = '',
        alias_row = ''

      if (isadvance) {
        const advancegroup = isadvance.columns.find(x => {
          return x.code == group.code && x.bookmarkID == cardid
        })
        alias = `${advancegroup.bookmarkID + '_' + advancegroup.alias}`
      } else {
        alias = group.alias
          ? group.alias
          : columns.find(x => {
              return x.code == group.code
            }).alias
      }

      if (group.code == 'time') {
        alias_contrastType = alias + `_${contrastType.toLowerCase()}`
      }
      alias_row = `${alias}_raw`
      if (row[alias_contrastType]) {
        group.value = row[alias_contrastType]
      } else if (row[alias_row]) {
        group.value = row[alias_row]
      } else {
        group.value = row[alias]
      }
      delete group.alias
      delete group.mode
      delete group.dataType
    })
  },
  getTemplateFormatValue(tempgroup, item, isadvance) {
    //高级分析 去掉
    let group = tempgroup.map(x => {
      const alias_current = `${x.alias}_current`
      const alias_raw = `${x.alias}_raw`
      return {
        alias: isadvance ? x.alias.substring(x.alias.indexOf('_') + 1) : x.alias,
        value: item[alias_current] ? item[alias_current] : item[alias_raw] ? item[alias_raw] : isadvance ? item[x.alias] : item[x.alias],
        usage: 'Group',
      }
    })
    return group
  },
  //高级分析的 事件分析和模板分析 时间取值
  getAdvanceTimeRanges(times, contrastType, template) {
    let timeranges = []
    const list = times.filter(x => {
      return x.contrastType.toLowerCase() === contrastType.toLowerCase()
    })
    timeranges = list.map(x => {
      return {
        mode: 'Absolute',
        start: x.start,
        end: x.end,
      }
    })
    return template ? timeranges[0] : timeranges
  },
  //函数防抖 和 函数节流 防止多次点击按钮
  debounce(fn, delay, immediate) {
    let timer = null
    return () => {
      let context = this
      let args = arguments
      clearTimeout(timer)
      if (immediate) {
        //连续动作只初次生效
        //如果启动了定时器 表示已经执行过，不再执行
        !timer && fn.apply(context, args) //启动定时器标识 delay时间后的动作才能执行下一次
        timer = setTimeout(function() {
          timer = null
        }, delay)
      } else {
        //连续动作只末次生效
        timer = setTimeout(function() {
          fn.apply(context, args)
        }, delay)
      }
    }
  },
}

export default commJs2

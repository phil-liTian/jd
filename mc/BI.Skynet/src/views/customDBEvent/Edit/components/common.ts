import store from '@/store/index'

const componentJS = {
  // 获取事件输出数据 ,根据数据源节点获取所有业务表，根据列筛选筛选业务表属性（暂时不支持）
  getOutputData(fields: any, nodejson: any) {
    const dbEventNodeData: any = store.state.dbEventNodeData
    let tableList: any = []
    tableList = fields.map((x: any) => {
      const showname = componentJS.getshowname(x)
      return {
        alias: x.alias,
        name: x.name,
        dataType: x.dataType,
        expr: `$_$[[${nodejson.id}.${x.alias}]]$_$`,
        outputField: x.outputField || '',
        dict: x.dict || '',
        showname,
      }
    })
    return tableList
  },
  // 转译
  transInfo(field: any) {
    const dbEventNodeData: any = store.state.dbEventNodeData
    let expr = field.expr
    if (expr && expr.includes('$_$')) {
      const arrs = expr
        .split('$_$')
        .filter((x: any) => x)
        .map((x: any) => {
          if (x.includes('[[') && x.includes(']]')) {
            const codes = x.replace(/\[\[|\]\]/g, '').split('.')
            const findnode = dbEventNodeData[codes[0]]
            if (findnode && findnode.fields) {
              const findfield = findnode.fields.find((f: any) => f.alias === codes[1])
              x = `[[${findfield.name}]]`
            }
          } else {
          }
          return x
        })
      field.expr = arrs.join('')
    }
    return field
  },
  // 获取显示名称
  getshowname(item: any) {
    const field = JSON.parse(JSON.stringify(item))
    const dbEventNodeData: any = store.state.dbEventNodeData
    let expr = field.expr
    if (expr && expr.includes('$_$')) {
      const arrs = expr
        .split('$_$')
        .filter((x: any) => x)
        .map((x: any) => {
          if (x.includes('[[') && x.includes(']]')) {
            const codes = x.replace(/\[\[|\]\]/g, '').split('.')
            const findnode = dbEventNodeData[codes[0]]
            if (findnode && findnode.fields) {
              const findfield = findnode.fields.find((f: any) => f.alias === codes[1])
              x = `[[${findfield.name}]]`
            }
          } else {
          }
          return x
        })
      field.expr = arrs.join('')
    }
    return field.name || field.expr
  },
}

export default componentJS

const componentJS = {
  funcOpts: [
    {
      name: 'ABS',
      code: 'ABS',
      temp: 'ABS()'
    },
    {
      name: 'CEIL',
      code: 'CEIL',
      temp: 'CEIL()'
    },
    {
      name: 'FLOOR',
      code: 'FLOOR',
      temp: 'FLOOR()'
    },
    {
      name: 'LOG',
      code: 'LOG',
      temp: 'LOG()'
    },
    {
      name: 'POW',
      code: 'POW',
      temp: 'POW()'
    }
  ],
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
  }
}

export default componentJS

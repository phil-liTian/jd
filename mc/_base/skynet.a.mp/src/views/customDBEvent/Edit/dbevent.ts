import store from '@/store/index'
import { ElMessage, ElMessageBox } from 'element-plus'
import { stencilShapes, nodesPorts, typeKeys } from './antvdata'
import componentJS from './components/common'

const dbeventJS = {
  // 初始化 节点/边/线桩 配置
  initAddTools(graph: any) {
    // 控制连接桩显示/隐藏
    const showPorts = (ports: NodeListOf<SVGElement>, show: boolean) => {
      for (let i = 0, len = ports.length; i < len; i += 1) {
        ports[i].style.visibility = show ? 'visible' : 'hidden'
      }
    }
    graph.on('node:mouseenter', () => {
      const container = document.getElementById('graph-container')!
      const ports = container.querySelectorAll('.x6-port-body') as NodeListOf<SVGElement>
      showPorts(ports, true)
    })
    graph.on('node:mouseleave', () => {
      const container = document.getElementById('graph-container')!
      const ports = container.querySelectorAll('.x6-port-body') as NodeListOf<SVGElement>
      showPorts(ports, false)
    })

    // 增加删除按钮
    graph.on('cell:mouseenter', (item: any) => {
      const cell = item.cell
      if (cell.isNode()) {
        cell.addTools([
          {
            name: 'button-remove',
            args: {
              x: 0,
              y: 0,
              offset: { x: 45, y: 0 },
              onClick({ view, btn }: any) {
                ElMessageBox.confirm(`删除输出数据集节点，将丢失与ETL的关联，是否继续？`)
                  .then(async () => {
                    btn.parent.remove()
                    view.cell.remove({ ui: true, toolId: btn.cid })
                    ElMessage.success('删除成功')
                  })
                  .catch(() => {})
              },
            },
          },
        ])
      } else {
        // cell.addTools(['vertices', 'segments'])
      }
    })
    graph.on('cell:mouseleave', ({ cell }: any) => {
      cell.removeTools()
    })
    graph.on('cell:click', ({ e, x, y, node, view }: any) => {})

    // 增加连接线修改按钮
    graph.on('edge:mouseenter', (item: any) => {
      item.cell.addTools([
        'source-arrowhead',
        {
          name: 'target-arrowhead',
          args: {
            attrs: {
              fill: '#2c3e50',
            },
          },
        },
      ])
    })
    graph.on('edge:mouseleave', (item: any) => {
      item.cell.removeTools()
    })
  },
  // 当前节点 是否可编辑
  isNodeEdit(nodejson: any, graphjson: any, dbEventNodeData?: any) {
    const nodeshape = nodejson.shape
    // 数据源
    if (nodeshape === 'datasource-node') return true
    // 非数据源 看当前节点 上一级节点是否有数据
    const nodeid = nodejson.id
    const edges = graphjson.cells.filter(
      (x: { shape: string; target: any }) => x.shape === 'edge' && x.target.cell === nodeid
    )
    const ids = edges.map((x: any) => x.source.cell)
    // const findSourceNode = graphjson.cells.filter(x=>ids.includes(x.id))
    if (!ids.length) return
    let fieldNode = {}
    ids.find((x: string) => {
      if (dbEventNodeData[x] && dbEventNodeData[x].fields && dbEventNodeData[x].fields.length) {
        fieldNode = dbEventNodeData[x]
        return true
      } else {
        return false
      }
    })
    return fieldNode
  },
  isNodeEdit2(nodejson: any, graphjson: any) {
    console.log(nodejson)
    console.log(graphjson)
    const nodeshape = nodejson.shape
    // 数据源
    if (nodeshape === 'datasource-node') return true
    // 非数据源 递归查找是否连线到数据源
    const nodeid = nodejson.id
    const edges = graphjson.cells.filter((x: { shape: string }) => x.shape === 'edge')
    // const findnodeedge = edges.find((x: { target: { cell: string } }) => x.target.cell === nodeid)
    // if (findnodeedge) return findnodeedge
    return loopLine(edges.length, nodeid)

    function loopLine(len: number, targetcell: string): any {
      if (!len) {
        return false
      } else {
        // 连线还有时 查找连线起点是否数据源
        const findnodeedge = edges.find((x: { target: { cell: string } }) => x.target.cell === targetcell)
        if (findnodeedge) {
          const findnode = graphjson.cells.find((x: { id: string }) => x.id === findnodeedge.source.cell)
          if (findnode && findnode.shape === 'datasource-node') {
            return findnode
          } else {
            return loopLine(len - 1, findnode.id)
          }
        } else {
          return false
        }
      }
    }
  },
  findLastNode(nodejson: any, graphjson: any, dbEventNodeData?: any) {
    const nodeshape = nodejson.shape
    const nodeid = nodejson.id
    const edges = graphjson.cells.filter(
      (x: { shape: string; target: any }) => x.shape === 'edge' && x.target.cell === nodeid
    )
    const ids = edges.map((x: any) => x.source.cell)
    if (!ids.length) return
    let fieldNode = {}
    ids.find((x: string) => {
      if (dbEventNodeData[x] && dbEventNodeData[x].fields) {
        fieldNode = JSON.parse(JSON.stringify(dbEventNodeData[x]))
        return true
      } else {
        return false
      }
    })
    return fieldNode
  },
  // 替换id
  replaceCellId(findlast: any) {
    let fields = (findlast && findlast.fields) || []
    fields.forEach((x: any) => {
      x.cellid = findlast.nodecellid
    })

    return fields
  },

  // 保存时 根据节点对象和 节点绑定数据 得到接口需要的定义 ，
  cellToParams(cellJson: any, nodeDatas: any) {
    const edges = cellJson.cells.filter((x: { shape: string }) => x.shape === 'edge')
    let definition: any = []
    let isnodeok = true
    const newcellJson = cellJson.cells.map((cell: any) => {
      let nodeparam = null
      switch (cell.shape) {
        case 'datasource-node':
          nodeparam = dbeventJS.datasource(cell, nodeDatas)
          break
        case 'maintable-node':
          nodeparam = dbeventJS.maintable(cell, nodeDatas, edges)
          break
        case 'columnselect-node':
          nodeparam = dbeventJS.columnselect(cell, nodeDatas, edges)
          break
        case 'rowfilter-node':
          nodeparam = dbeventJS.rowfilter(cell, nodeDatas, edges)
          break
        case 'eventoutput-node':
          nodeparam = dbeventJS.eventoutput(cell, nodeDatas, edges)
          break
      }
      if (nodeparam) {
        definition.push(nodeparam)
      } else if (cell.shape !== 'edge' && !nodeparam) {
        ElMessage.error('节点信息不能为空')
        isnodeok = false
      }
    })
    const styleSettings = dbeventJS.initcells(cellJson.cells)
    return isnodeok ? { styleSettings, definition } : { styleSettings: null, definition: null }
  },
  initcells(cells: any) {
    const newJson = cells.map((cell: any) => {
      if (cell.shape === 'edge') {
        return {
          shape: cell.shape,
          id: cell.id,
          source: cell.source,
          target: cell.target,
        }
      } else {
        return {
          position: cell.position,
          size: cell.size,
          shape: cell.shape,
          nodeLabel: cell.data.item.label,
          id: cell.id,
          zIndex: cell.zIndex,
          ports: { items: cell.ports.items },
        }
      }
    })
    return { cells: newJson }
  },
  datasource(cell: { id: string; shape: string }, nodeDatas: any) {
    if (!nodeDatas[cell.id]) return
    const columns = nodeDatas[cell.id].fields.map(
      (x: { alias?: string; name?: string; dataType?: string; expr: string }) => {
        return {
          alias: x.alias,
          name: x.name,
          dataType: x.dataType,
          expr: x.expr,
        }
      }
    )
    const json = {
      type: typeKeys[cell.shape],
      id: cell.id,
      table: nodeDatas[cell.id].datasource.fieldNameEn,
      tableName: nodeDatas[cell.id].datasource.fieldNameCh,
      columns,
    }
    return json
  },
  maintable(cell: { id: string; shape: string }, nodeDatas: any, edges: any) {
    if (!nodeDatas[cell.id]) return
    const nodeinfo = nodeDatas[cell.id].nodeinfo
    const json = {
      type: typeKeys[cell.shape],
      id: cell.id,
      ...nodeinfo,
      columns: nodeinfo.columns.map((x: any) => {
        return {
          alias: x.alias,
          name: x.name,
          dataType: x.dataType,
          expr: x.expr,
        }
      }),
    }
    return json
  },
  rowfilter(cell: { id: string; shape: string }, nodeDatas: any, edges: any) {
    if (!nodeDatas[cell.id]) return
    const filter = nodeDatas[cell.id].filter
    const sourceIds = edges
      .filter((x: { target: { cell: string } }) => x.target.cell === cell.id)
      .map((x: { source: { cell: string } }) => x.source.cell)
    const conditions = filter.conditions.map((c: any) => {
      const left = {
        alias: c.left.alias,
        name: c.left.name,
        dataType: c.left.dataType,
        expr: c.left.expr,
      }
      const right = c.right
        ? {
            alias: c.right.alias,
            name: c.right.name,
            dataType: c.right.dataType,
            expr: c.right.expr,
          }
        : null
      return {
        left,
        operator: c.operator,
        right,
      }
    })
    const json = {
      type: typeKeys[cell.shape],
      id: cell.id,
      sources: sourceIds,
      combineType: filter.combineType || filter.operator,
      conditions,
    }
    return json
  },
  columnselect(cell: { id: string; shape: string }, nodeDatas: any, edges: any) {
    if (!nodeDatas[cell.id]) return
    const fields = nodeDatas[cell.id].fields.map((x: any) => {
      return {
        alias: x.alias,
        name: x.name,
        dataType: x.dataType,
        expr: x.expr,
      }
    })
    const sourceIds = edges
      .filter((x: { target: { cell: string } }) => x.target.cell === cell.id)
      .map((x: { source: { cell: string } }) => x.source.cell)
    const json = {
      type: typeKeys[cell.shape],
      id: cell.id,
      sources: sourceIds,
      columns: fields,
    }
    return json
  },

  eventoutput(cell: { id: string; shape: string }, nodeDatas: any, edges: any) {
    if (!nodeDatas[cell.id]) return
    const sourceIds = edges
      .filter((x: { target: { cell: string } }) => x.target.cell === cell.id)
      .map((x: { source: { cell: string } }) => x.source.cell)
    const columns = nodeDatas[cell.id].fields.map((x: any) => {
      return {
        inputField: {
          alias: x.alias,
          name: x.name,
          dataType: x.dataType,
          expr: x.expr,
        },
        outputField: x.outputField,
        dict: x.dict,
      }
    })
    const json = {
      type: typeKeys[cell.shape],
      id: cell.id,
      sources: sourceIds,
      columns,
    }
    return json
  },

  // 回显时根据定义 得到节点对象和节点绑定对应数据
  paramsToCell(antvDef: any) {
    const dbEventNodeData: any = store.state.dbEventNodeData
    const { definition, style } = antvDef
    if (!style) return
    const { cells } = style
    const newcells = cells.map((cell: any) => {
      const finditem = stencilShapes.find((s) => cell.shape.includes(s.type))
      if (finditem) {
        finditem.label = cell.nodeLabel || finditem.label
        const ports = { ...nodesPorts, items: cell.ports.items }
        cell.view = 'vue-shape-view'
        cell.data = { item: finditem }
        cell.ports = ports
      }
      if (cell.shape === 'edge') {
        cell.attrs = {
          line: {
            stroke: '#999',
            strokeWidth: 1,
            targetMarker: {
              name: 'block',
              width: 10,
              height: 8,
            },
          },
        }
      }
      return cell
    })

    // 存到store
    definition.forEach((x: any) => {
      if (x.type == 'INPUT_TABLE') {
        const columns = x.columns.map((c: any) => {
          x.showname = componentJS.getshowname(c)
          return x
        })
        dbEventNodeData[x.id] = {
          datasource: {
            fieldNameEn: x.table,
            fieldNameCh: x.tableName,
          },
          fields: columns,
        }
      }
      if (x.type == 'MAIN_TABLE') {
        dbEventNodeData[x.id] = {
          id: x.id,
          nodeinfo: x,
          fields: x.columns.map((c: any) => {
            c.showname = componentJS.getshowname(c)
            c.cellid = x.id
            return c
          }),
        }
      }
      if (x.type == 'FILTER_ROWS') {
        const conditions = x.conditions.map((c: any) => {
          if (c.left) {
            c.left.showname = componentJS.getshowname(c.left)
          }
          if (c.right) {
            c.right.showname = componentJS.getshowname(c.right)
          }
          return c
        })
        dbEventNodeData[x.id] = {
          filter: {
            operator: x.combineType,
            conditions: conditions,
          },
          fields: dbEventNodeData[x.sources[0]].fields.map((f: any) => {
            f.showname = componentJS.getshowname(f)
            f.cellid = x.sources[0]
            return f
          }),
        }
      }
      if (x.type == 'SELECT_COLUMNS') {
        dbEventNodeData[x.id] = {
          fields: x.columns.map((f: any) => {
            f.showname = componentJS.getshowname(f)
            f.cellid = x.id
            return f
          }),
        }
      }
      if (x.type == 'OUTPUT_TABLE') {
        dbEventNodeData[x.id] = {
          fields: x.columns.map((c: any) => {
            return {
              ...c.inputField,
              dict: c.dict,
              outputField: c.outputField,
              showname: componentJS.getshowname(c.inputField),
            }
          }),
        }
      }
      dbEventNodeData[x.id].nodecellid = x.id
    })
    store.commit('setDBEventNodeData', dbEventNodeData)
    return { cells: newcells }
  },
}

export default dbeventJS

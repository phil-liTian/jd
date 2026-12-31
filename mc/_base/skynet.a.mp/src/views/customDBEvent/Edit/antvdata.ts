import { Dnd } from '@antv/x6-plugin-dnd'

import datasourceNode from './nodemodels/datasourceNode.vue'
import eventoutputNode from './nodemodels/eventoutputNode.vue'
import columnselectNode from './nodemodels/columnselectNode.vue'
import rowfilterNode from './nodemodels/rowfilterNode.vue'
import rowconcatNode from './nodemodels/rowconcatNode.vue'
import datarelevanceNode from './nodemodels/datarelevanceNode.vue'
import maintableNode from './nodemodels/maintableNode.vue'

// 每个节点拖拽完成后 点击编辑先判断是否可编辑 编辑后把数据存到 store dbEventNodeData
export const stencilShapes = [
  {
    label: '数据源',
    type: 'datasource',
    icon: 'icon-shujuyuan',
    ports: ['right'],
  },
  {
    label: '事件输出',
    type: 'eventoutput',
    icon: 'icon-shijianshuchu',
    ports: ['left'],
  },
  {
    label: '行筛选',
    type: 'rowfilter',
    icon: 'icon-hangshaixuan',
    ports: ['left', 'right'],
  },
  {
    label: '列选择',
    type: 'columnselect',
    icon: 'icon-ziduanshezhi',
    ports: ['left', 'right'],
  },
  // {
  //   label: '行拼接',
  //   type: 'rowconcat',
  //   icon: 'icon-hangpinjie',
  //   ports: ['left', 'right'],
  // },
  // {
  //   label: '数据关联',
  //   type: 'datarelevance',
  //   icon: 'icon-shujuguanlian',
  //   ports: ['left', 'right'],
  // },
  {
    label: '数据主表',
    type: 'maintable',
    icon: 'icon-changshuju',
    ports: ['right'],
  },
]

export const typeKeys: any = {
  'datasource-node': 'INPUT_TABLE', //数据源
  'rowfilter-node': 'FILTER_ROWS', //筛选数据行
  'eventoutput-node': 'OUTPUT_TABLE', // 输出表
  // 'eventoutput-node': 'UNION_ROWS', // 行拼接
  // 'eventoutput-node': 'JOIN_DATA', // 关联数据
  'columnselect-node': 'SELECT_COLUMNS', // 选择列
  'maintable-node': 'MAIN_TABLE', // 主表

  // INPUT_TABLE: 'datasource-node',
  // FILTER_ROWS: 'rowfilter-node',
  // OUTPUT_TABLE: 'eventoutput-node',
}

export const nodesPorts = {
  groups: {
    top: {
      position: 'top',
      attrs: {
        circle: {
          r: 6,
          magnet: true,
          stroke: '#5F95FF',
          strokeWidth: 1,
          fill: '#fff',
          style: {
            visibility: 'hidden',
          },
        },
      },
    },
    right: {
      position: 'right',
      attrs: {
        circle: {
          r: 6,
          magnet: true,
          stroke: '#5F95FF',
          strokeWidth: 1,
          fill: '#fff',
          style: {
            visibility: 'hidden',
          },
        },
      },
    },
    bottom: {
      position: 'bottom',
      attrs: {
        circle: {
          r: 6,
          magnet: true,
          stroke: '#5F95FF',
          strokeWidth: 1,
          fill: '#fff',
          style: {
            visibility: 'hidden',
          },
        },
      },
    },
    left: {
      position: 'left',
      attrs: {
        circle: {
          r: 6,
          magnet: true,
          stroke: '#5F95FF',
          strokeWidth: 1,
          fill: '#fff',
          style: {
            visibility: 'hidden',
          },
        },
      },
    },
  },
}

export const initRegister = (register: any) => {
  stencilShapes.forEach((x) => {
    let item = {
      shape: `${x.type}-node`,
      width: 44,
      height: 36,
      component: datasourceNode,
    }
    switch (x.type) {
      case 'datasource':
        item.component = datasourceNode
        break
      case 'eventoutput':
        item.component = eventoutputNode
        break
      case 'columnselect':
        item.component = columnselectNode
        break
      case 'rowfilter':
        item.component = rowfilterNode
        break
      case 'rowconcat':
        item.component = rowconcatNode
        break
      case 'datarelevance':
        item.component = datarelevanceNode
        break
      case 'maintable':
        item.component = maintableNode
        break
    }
    register(item)
  })
}
export const initDndNode = (graph: any, item: any) => {
  const portsitems = item.ports.map((x: string) => {
    return { group: x }
  })
  const ports = { ...nodesPorts, items: portsitems }
  let node = graph.createNode({
    shape: `${item.type}-node`,
    x: 0,
    y: 0,
    data: {
      item,
    },
    ports: ports,
  })
  return node
}
export const startDragToGraph = (graph: any, type: any, e: any) => {
  const node = graph.createNode({
    width: 44, //节点的宽度
    height: 36, //节点的高度
    attrs: {
      label: {
        text: type,
        fill: '#000000',
        fontSize: 14,
        textWrap: {
          width: -10,
          height: -10,
          ellipsis: true,
        },
      },
      body: {
        stroke: '#000000',
        strokeWidth: 0.1,
        fill: '#ffffff',
      },
    },
    ports: nodesPorts,
  })
  const dnd = new Dnd({ target: graph })
  dnd.start(node, e)
}

export const funcOpts = [
  {
    name: 'ABS',
    code: 'ABS',
    temp: 'ABS()',
  },
  {
    name: 'CEIL',
    code: 'CEIL',
    temp: 'CEIL()',
  },
  {
    name: 'FLOOR',
    code: 'FLOOR',
    temp: 'FLOOR()',
  },
  {
    name: 'LOG',
    code: 'LOG',
    temp: 'LOG()',
  },
  {
    name: 'POW',
    code: 'POW',
    temp: 'POW()',
  },
]
export const fieldTypeOptions = [
  {
    label: 'Int',
    value: 'Int',
  },
  {
    label: 'String',
    value: 'String',
  },
  {
    label: 'Double',
    value: 'Double',
  },
  {
    label: 'Date',
    value: 'Date',
  },
  {
    label: 'Boolean',
    value: 'Boolean',
  },
]

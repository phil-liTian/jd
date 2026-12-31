<template>
  <div class="antv-chart">
    <div id="stencil">
      <h3>添加操作</h3>
      <div class="dnd-item" v-for="item in stencilShapes" :key="item.type" @mousedown="startDrag($event, item)">
        <i class="iconfont" :class="item.icon"></i>
        <span>{{ item.label }}</span>
      </div>
    </div>
    <div class="searchSQL" @click="searchSQL">查看SQL</div>
    <div class="antv-container">
      <div ref="containerref" id="graph-container"></div>
      <TeleportContainer v-if="isteleportok" />
    </div>
    <el-dialog custom-class="sqldialog" v-model="dialogVisible" :append-to-body="true" title="查看SQL语句" width="80%">
      <div class="sqlbox" v-if="dialogVisible">
        <Codemirror ref="sqlcodemirror" v-model:value="sqlvalue" :options="cmOptions" border />
      </div>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" @click="dialogVisible = false">关 闭</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import { useStore } from 'vuex'
import { useRoute } from 'vue-router'
import { ElLoading } from 'element-plus'
import { Graph, Shape } from '@antv/x6'
import { Selection } from '@antv/x6-plugin-selection'
import { Snapline } from '@antv/x6-plugin-snapline'
import { Dnd } from '@antv/x6-plugin-dnd'
import { register, getTeleport } from '@antv/x6-vue-shape'

import Codemirror from 'codemirror-editor-vue3'
import sqlFormatter from 'sql-formatter'
// language
import 'codemirror/mode/javascript/javascript.js'
// // theme
import 'codemirror/theme/dracula.css'

import { getActiveeventMetadata } from '@/api/activeevent'
import { stencilShapes, initDndNode, initRegister } from './antvdata'
import { getDatasetInstances } from '@/api/dataGather'
import { getEtlOperator, getEtlEventSql, postEtlEventSql } from '@/api/etl'
const route = useRoute()

import dbeventJS from './dbevent'
const store = useStore()

const props = defineProps<{
  antvDef: string
}>()

let TeleportContainer = ref(null)
let graph = ref()
let containerref = ref(null)
// 初始化 设置
const initGraph = () => {
  graph.value = new Graph({
    container: containerref.value,
    grid: {
      size: 10, // 网格大小 10px
      // type: 'dot', // 指定网格类型
      visible: true, // 绘制网格，默认绘制 dot 类型网格
    },
    panning: true, //可拖拽
    autoResize: true,
    background: {
      color: '#F2F7FA',
    },
    mousewheel: {
      enabled: true,
      modifiers: ['ctrl', 'meta'],
    },
    connecting: {
      router: {
        name: 'manhattan',
        args: {
          step: 20,
          excludeTerminals: ['source'],
          padding: 30,
        },
      },
      anchor: 'left',
      // allowMulti: 'withPort',
      allowBlank: false, //是否可以连接到空白位置
      allowLoop: false,
      allowNode: false,
      allowPort: true,
      allowEdge: false,
      highlight: true,
      createEdge() {
        return new Shape.Edge({
          attrs: {
            line: {
              stroke: '#999',
              strokeWidth: 1,
              targetMarker: {
                name: 'block',
                width: 10,
                height: 8,
              },
            },
          },
          zIndex: 0,
        })
      },
    },
  })

  graph.value.use(
    new Snapline({
      enabled: true,
      sharp: true,
    })
  )
  // 初始化 节点/边/线桩 配置
  dbeventJS.initAddTools(graph.value)
}
// 初始化 数据
// 元数据
let activeMeta = ref([])
const init = () => {
  const loading = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  activeMeta.value = store.state.activeeventMetadata
  if (!activeMeta.value.length) {
    Promise.all([getActiveeventMetadata(), getEtlOperator()]).then((values: any) => {
      // activeMeta.value = values[0].eventGroups
      store.commit('setActiveeventMetadata', values[0].eventGroups)
      store.commit('setEtlOperator', values[1])
      loading.close()
    })
  } else {
    loading.close()
  }

  getDatasetInstances().then((v: any) => {
    v.forEach((x: { value: number; children: []; isfile: boolean }, idx: number) => {
      if (!x.value) {
        x.value = (idx + 1) * 10000
        x.isfile = true
      }
      if (x.children) {
        x.children.forEach((c: { value: number; isfile: boolean }, cidx: number) => {
          if (!c.value) {
            c.value = (idx + 1) * 10000 + (cidx + 1)
            c.isfile = true
          }
        })
      }
    })
    store.commit('setDBdatasourceData', v)
  })
}

const startDrag = (e: any, item: any) => {
  let dndnode = initDndNode(graph.value, item)
  const dnd = new Dnd({
    target: graph.value,
    getDragNode: (node) => node.clone({ keepId: true }),
    getDropNode: (node) => node.clone({ keepId: true }),
  })
  dnd.start(dndnode, e)
}
const submit = () => {
  const getjson = graph.value.toJSON()
  console.log(getjson)
  console.log(JSON.stringify(getjson))
}

// 查看 sql
const dialogVisible = ref(false)
const sqlcodemirror = ref(null)
const cmOptions = {
  mode: 'text/javascript', // Language mode
  theme: 'dracula', // Theme
  lineNumbers: true, // Show line number
  smartIndent: true, // Smart indent
  indentUnit: 2, // The smart indent unit is 2 spaces in length
  foldGutter: true, // Code folding
  styleActiveLine: true, // Display the style of the selected row
  readOnly: true,
  cursorHeight: 1,
  indentWithTabs: true,
  matchBrackets: true,
}
let sqlvalue = ref('')
const searchSQL = async () => {
  dialogVisible.value = true
  // const statementRes: any = await getEtlEventSql(route.query.id)

  const cellJson = graph.value.toJSON()
  const nodeDatas = store.state.dbEventNodeData
  const { styleSettings, definition } = dbeventJS.cellToParams(cellJson, nodeDatas)
  let param = {
    baseEvent: route.query.id,
    definition,
  }
  const statementRes: any = await postEtlEventSql(param)

  const cminstance = sqlcodemirror.value.cminstance
  cminstance.setValue(sqlFormatter.format(statementRes))
}

const exportJson = () => {
  return graph.value.toJSON()
}
let isteleportok = ref(false)
onMounted(async () => {
  await initGraph()
  await init()
  await initRegister(register)
  TeleportContainer.value = getTeleport()
  isteleportok.value = true

  if (props.antvDef) {
    const antvjson = dbeventJS.paramsToCell(props.antvDef)
    if (antvjson) {
      graph.value.fromJSON(antvjson)
    }
  }
})
defineExpose({ exportJson })
</script>

<style lang="scss" scoped>
@import '@/assets/style/pages/editantv.scss';
</style>
<style lang="scss">
.sqldialog {
  height: 80%;
  margin-top: 3%;
  .el-dialog__body {
    height: calc(100% - 120px);
  }
  .sqlbox {
    border: 1px solid #ccc;
    min-height: 150px;
    height: 100%;
    > textarea {
      width: 100%;
      height: 100%;
    }
  }
}
</style>

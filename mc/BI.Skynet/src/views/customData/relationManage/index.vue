<template>
  <div class="pageitem page-m">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex_between">
        <h2>数据集关系管理</h2>
        <div>
          <el-button round @click="backBtn">取消</el-button>
          <el-button type="primary" round @click="save">保存</el-button>
        </div>
      </div>
      <div class="page-main" v-if="viewinfos">
        <div class="page-search dis_flex">
          <h3>{{ viewinfos.name }}</h3>
          <div v-if="checkedValues.length > 0" class="filterbox">
            <span class="cursor_pointer" @click="fitlerVisible = true">数据筛选</span>
            <!-- <el-tooltip class="box-item" effect="dark" content="数据集筛选器" placement="bottom">
            <i class="iconfont icon-Rrl_s_049" @click="fitlerVisible = true"></i>
          </el-tooltip> -->
            <span v-if="filterdata && filterdata.conditions && filterdata.conditions.length > 0">(已选{{ filterdata.conditions.length }}项)</span>
          </div>
        </div>
        <div class="page-content">
          <DndProvider :backend="HTML5Backend">
            <div :key="leftkey" class="relation-l">
              <el-input v-model="searchtreeval" placeholder="请输入内容" suffix-icon="Search" @input="inputChanged"></el-input>
              <div class="dndlefttree">
                <el-tree-v2
                  ref="treeRef"
                  :key="treekey"
                  :data="leftlist"
                  :props="treeprops"
                  :height="treeHeight"
                  :filter-method="filterMethod"
                  node-key="value"
                  :default-expanded-keys="expandedkeys"
                  :default-checked-keys="checkedkey">
                  <template #default="{ node, data }">
                    <span class="prefix" :class="{ 'is-leaf': node.isLeaf }"></span>
                    <leftitem
                      :key="leftitemkey"
                      :item="data"
                      :type="data.type"
                      :checkedValues="checkedValues"
                      @mousedown="downleftitem(data)"
                      @mouseup="upleftitem(data)" /> </template
                ></el-tree-v2>
              </div>
            </div>
            <div class="relation-r">
              <template v-if="checksheet.length > 0">
                <rightDustbin
                  :key="dustbinkey"
                  :viewinfos="viewinfos"
                  :checksheet="checksheet"
                  :checkedFields="checkedFields"
                  :getRelation="getjoinrelation"
                  @droped="handleDrop" />
                <relationTable
                  v-if="checkedValues.length > 0"
                  ref="relationTableRef"
                  :key="tablekey"
                  :getRelation="getjoinrelation"
                  :checkedFields="checkedFields"
                  :checkedValues="checkedValues"
                  :checksheet="checksheet"
                  :relationfilter="relations.filter"
                  @reload="reload"
                  @delTableField="delTableField" />
              </template>
              <div v-else class="nodata">
                <span>
                  <img src="" alt="" />
                  <b>拖拽左侧业务表</b>
                </span>
              </div>
            </div>
          </DndProvider>
        </div>
      </div>
    </div>
  </div>

  <!-- 筛选器 -->
  <filterDrawer
    v-if="fitlerVisible"
    :fitlerVisible="fitlerVisible"
    :checkedFields="checkedFields"
    :checkedValues="checkedValues"
    :relationfilter="relations.filter"
    @cancle="cancleFilter"
    @submit="submitFilter" />
</template>

<script lang="ts">
import { defineComponent, ref, provide, reactive, onMounted, computed, onUnmounted, getCurrentInstance, ComponentInternalInstance } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { DndProvider } from 'vue3-dnd'
import { NativeTypes, HTML5Backend } from 'react-dnd-html5-backend'
import _ from 'lodash'
import { ElMessage, ElMessageBox, ElTreeV2, ElLoading } from 'element-plus'
import type { TreeNode, TreeNodeData } from 'element-plus/es/components/tree-v2/src/types'

import bus from '@/utils/mittbus'
import leftitem from './components/leftitem.vue'
import rightDustbin from './components/rightDustbin.vue'
import relationTable from './components/relationTable.vue'
import filterDrawer from './filterDrawer.vue'
import relationJS from './relation'
import {
  getDatasetInstances,
  getDatasetView,
  getDatasetViewTableFields,
  getDatasetViewFields,
  getViewTableJoinrelation,
  putViewTableJoinrelation,
} from '@/api/dataGather'

export default defineComponent({
  name: 'relationManage',
  components: { leftitem, DndProvider, rightDustbin, relationTable, filterDrawer },
  setup() {
    const router = useRouter()
    const route = useRoute()
    const store = useStore()

    let searchtreeval = ref('')
    let leftdata: any = ref([])
    let leftlist = ref([])
    let leftDics: any = ref({})
    let leftkey = ref(0)
    let leftitemkey = ref(0)
    let treeHeight = ref(0)
    let relations: any = ref({})

    // 表
    let checkedValues: any = ref([])
    let checkedFields: any = ref({})
    let storageFields: any = ref({})
    let dropTable: any = ref({})

    const getInstance = async () => {
      let instanceRes: any = await getDatasetInstances()
      instanceRes = instanceRes.map((x: any, i: number) => {
        if (!x.value || typeof x.value != 'number') {
          x.value = -(i + 1)
        }
        if (x.children && x.children.length > 0) {
          x.children = x.children.map((c: any, ci: number) => {
            if (!c.value || typeof x.value != 'number') {
              c.value = -((i + 1) * 1000 + ci)
            }
            return c
          })
        }
        return x
      })
      leftdata.value = instanceRes
      leftlist.value = instanceRes.map((x: any) => {
        x.type = 'type' + x.value
        leftDics.value[x.value] = {
          label: x.label,
          value: x.value,
          type: x.type,
        }
        x.children = x.children.map((c: any) => {
          c.type = 'type' + c.value
          leftDics.value[c.value] = {
            label: c.label,
            value: c.value,
            type: c.type,
          }
          c.children = c.children.map((t: any) => {
            t.type = 'type' + t.value
            leftDics.value[t.value] = {
              label: t.label,
              value: t.value,
              type: t.type,
            }
            return t
          })
          return c
        })
        return x
      })
      leftkey.value++
    }
    getInstance()
    let viewinfos = ref()
    const getView = async (id: any) => {
      const viewres = await getDatasetView({ viewId: id })
      viewinfos.value = viewres
      // 初始化如果数据集已经配置关系
      if (viewres) {
        const relationres: any = await getViewTableJoinrelation({ viewId: id })
        if (relationres) {
          relations.value = relationres
          filterdata.value = relations.value.filter
          initRelation()
        }
      }
    }

    let checkedIds: any = ref([])
    const initRelation = async () => {
      loopRelation(relations.value.joinHead)
      let viewFields: any = await getDatasetViewFields({ viewId: Number(viewId.value) })
      viewFields.forEach((k: any) => {
        k.realtableId = k.tableId
        k.tableId = `${k.tableId}_${k.tableJoinSequence}`
        k.tableFieldId = `${k.tableFieldId}_${k.tableJoinSequence}`
      })
      checkedIds.value.forEach((x: any, i: number) => {
        let filterlist = JSON.parse(JSON.stringify(viewFields)).filter((v: any) => v.tableId == x)
        if (filterlist.length == 0) {
          filterlist = viewFields
        }
        const valarr = x.split('_')

        let oldTables = store.state.allTablesName
        oldTables.push({
          value: Number(valarr[0]),
          tableJoinSequence: Number(valarr[1]),
        })
        store.commit('setAllTables', oldTables)
        checkedFields.value[x] = {
          label: leftDics.value[Number(valarr[0])].label,
          value: x,
          children: filterlist,
        }
      })
      checkedValues.value = checkedIds.value
      checksheet.value = relationJS.paramtochecksheet(relations.value, leftDics.value)
    }
    const loopRelation = (obj: any) => {
      let newid = obj.tableId
      if (!String(obj.tableId).includes('_')) {
        newid = obj.tableJoinSequence ? `${obj.tableId}_${obj.tableJoinSequence}` : `${obj.tableId}_0`
      }
      checkedIds.value.push(newid)
      if (obj.child && obj.child.length > 0) {
        obj.child.forEach((x: any) => {
          loopRelation(x)
        })
      }
    }

    // 左侧业务表tree
    const treeprops = {
      value: 'value',
      label: 'label',
      children: 'children',
    }
    const treeRef: any = ref<InstanceType<typeof ElTreeV2>>()
    let treekey = ref(0)
    let expandedkeys = ref([])
    let checkedkey: any = ref([])
    let treedata = leftlist.value
    const filterMethod = (query: string, node: TreeNode) => {
      return node.label!.includes(query)
    }
    // 获取展开节点
    let dustbinkey = ref(0)
    const inputChanged = _.debounce(
      (query: string) => {
        treeRef.value!.filter(query)
      },
      300,
      {
        trailing: true,
      }
    )

    // 已选数据数组
    let checksheet: any = ref([])
    // 放置目标数组 初始为空时 新增个空盒子
    const droppedBoxNames = ref<string[]>([])

    const isDropped = (item: any) => {
      // return droppedBoxNames.value.includes(boxName)
      if (item.value < 0 || checkedValues.value.includes(item.value)) {
        return false
      } else {
        return true
      }
    }

    let tablekey = ref(0)
    const relationTableRef: any = ref()
    // 拖拽完成后，获取拖拽表信息并暂存起来，得到新的checksheet
    let curcheck = ref()
    const handleDrop = async (item: any) => {
      console.log('拖拽完成')
      let fieldres: any = []
      let id = JSON.parse(JSON.stringify(curcheck.value.value))
      // if (storageFields.value[id]) {
      //   fieldres = storageFields.value[id]
      // } else {
      if (String(id).includes('_')) {
        const idarr = id.split('_')
        id = idarr[0]
      }
      fieldres = await getDatasetViewTableFields({
        tableId: id,
        viewId: Number(viewId.value),
        tableJoinSequence: dropTable.value.tableJoinSequence,
      })
      fieldres.forEach((x: any) => {
        x.tableId = `${x.tableId}_${dropTable.value.tableJoinSequence}`
        x.tableFieldId = `${x.tableFieldId}_${dropTable.value.tableJoinSequence}`
      })
      // storageFields.value[id] = fieldres.map((x: any) => {
      //   x.position = x.position || 0
      //   return x
      // })
      // }
      checkedFields.value[`${id}_${dropTable.value.tableJoinSequence}`] = {
        label: curcheck.value.label,
        value: `${id}_${dropTable.value.tableJoinSequence}`,
        children: fieldres,
      }
      getViewField(fieldres)
      provide('checkedFields', checkedFields)
      checksheet.value = await relationJS.initchecksheet(item, checkedFields.value)
      leftitemkey.value++

      checkedValues.value = []
      loopchecked(checksheet.value)
      tablekey.value++
    }

    const loopchecked = (arr: any) => {
      arr.forEach((x: any) => {
        checkedValues.value.push(x.value)
        if (x.children && x.children.length > 0) {
          loopchecked(x.children)
        }
      })
    }

    const loopdust = (arr: any, item: any, iscandrag?: string) => {
      const newarr = arr.map((x: any) => {
        x.dust.accepts = iscandrag ? 'mc-nodrag' : [item.type]
        x.dust.newid = item.value
        if (x.children && x.children.length > 0) {
          x.children = loopdust(x.children, item, iscandrag)
        }
        return x
      })
      return newarr
    }

    const downleftitem = (item: { value: any; type: string }) => {
      // 如果value是负的 不可拖拽
      let newsequence = relationJS.getSequence(item.value)
      if (item.value < 0) {
        checksheet.value = loopdust(checksheet.value, item, 'notdrag')
      } else if (checksheet.value.length === 0) {
        checksheet.value = [
          {
            value: `${item.value}_${newsequence}`,
            type: item.type,
            dust: { accepts: [item.type], lastDroppedItem: null, newid: `${item.value}_${newsequence}` },
            children: [],
          },
        ]
        curcheck.value = item
      } else {
        let newitem = {
          ...item,
          value: `${item.value}_${newsequence}`,
        }
        checksheet.value = loopdust(checksheet.value, newitem)
        curcheck.value = newitem
      }
      dustbinkey.value++
    }
    const upleftitem = () => {
      // 移除无效的
      const newsheet = loopdel(checksheet.value)
      checksheet.value = newsheet
    }
    const loopdel = (sheet: any) => {
      const newchild = sheet.filter((x: any) => {
        if (x.children && x.children.length > 0) {
          x.children = loopdel(x.children)
        }
        return x.dust.lastDroppedItem
      })
      return newchild
    }

    const loopparam = (child: any) => {
      const newchild = child.map((x: any) => {
        if (x.children && x.children.length > 0) {
          x.children = loopparam(x.children)
        }
        const valarr = String(x.value).split('_')
        const sequence = valarr[1] || ''
        const conditions = x.conditions.map((c: any) => {
          const tableIdarr = String(c.tableId).split('_')
          c.tableId = Number(tableIdarr[0])
          c.tableJoinSequence = (tableIdarr[1] && Number(tableIdarr[1])) || 0

          const tableFieldIdarr = String(c.tableFieldId).split('_')
          c.tableFieldId = Number(tableFieldIdarr[0])
          if (c.values) {
            c.values = c.values.map((v: any) => {
              const valuesIdarr = String(v.tableId).split('_')
              v.tableId = Number(valuesIdarr[0])
              v.tableJoinSequence = (valuesIdarr[1] && Number(valuesIdarr[1])) || 0

              const valuearr = String(v.value).split('_')
              v.value = Number(valuearr[0])
              return v
            })
          }
          return c
        })
        return {
          tableId: Number(valarr[0]),
          tableJoinSequence: (valarr[1] && Number(valarr[1])) || 0,
          join: x.join,
          conditions: conditions,
          child: x.children,
        }
      })
      return newchild
    }

    // 筛选器
    let filterdata = ref()
    let fitlerVisible = ref(false)
    const cancleFilter = () => {
      fitlerVisible.value = false
    }
    const submitFilter = (item: any) => {
      filterdata.value = item
      relations.value.filter = item
      fitlerVisible.value = false
    }

    // 保存 首先
    const save = async () => {
      let joinrelation = getjoinrelation()
      if (!joinrelation) {
        return
      }
      const loadingInstance = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
      putViewTableJoinrelation(joinrelation)
        .then((v) => {
          ElMessage.success('保存成功')
          loadingInstance.close()
        })
        .catch((err) => {
          loadingInstance.close()
        })
    }

    const getjoinrelation = () => {
      const copychecked = _.cloneDeep(checksheet.value)
      if (!copychecked[0]) {
        ElMessage.error('选择业务表不能为空')
        return
      }
      const child = loopparam(copychecked[0].children)
      if (child) {
        let isOK = true
        child.forEach((x: any) => {
          if (!x.join) {
            isOK = false
          }
        })
        if (!isOK) {
          ElMessage.error('关联规则不完整')
          return
        }
      }

      const tableIdarr = String(copychecked[0].value).split('_')
      const joinparam = {
        tableId: Number(tableIdarr[0]),
        tableJoinSequence: (tableIdarr[1] && Number(tableIdarr[1])) || 0,
        child,
      }

      // 筛选条件
      const filter = filterdata.value
      // 设置表 join 关系
      return {
        viewId: Number(viewId.value),
        relation: {
          filter,
          joinHead: joinparam,
        },
        fields: relationTableRef.value.exportParam(),
      }
    }
    // bus
    const deldustbin = (id: any) => {
      checkedValues.value = []
      loopchecked(checksheet.value)
      checkedkey.value = checkedValues.value
      delete checkedFields.value[id]
      leftitemkey.value++
      tablekey.value++
      dustbinkey.value++
      // 删除表 清空筛选条件
      relations.value.filter = null
      filterdata.value = null
      // 删除 vuex
      let oldTables = store.state.allTablesName
      oldTables = oldTables.filter((x: any) => {
        const idarr = id.split('_')
        return !(Number(idarr[0]) === x.value && Number(idarr[1]) === x.tableJoinSequence)
      })

      store.commit('setAllTables', oldTables)
    }
    const { appContext } = getCurrentInstance() as ComponentInternalInstance
    appContext.config.globalProperties.$bus.on('deldustbin', deldustbin)

    const getViewField = async (fieldres: any) => {}
    const gettreeHeight = () => {
      let height = document.documentElement.clientHeight
      treeHeight.value = height - 300
    }

    const reload = async () => {
      checkedValues.value = []
      await getView(viewId.value)
      tablekey.value++
    }
    const delTableField = (row: any) => {
      const ididx = checkedFields.value[row.tableId].children.findIndex((x: any) => x.bizField == row.bizField)
      checkedFields.value[row.tableId].children.splice(ididx, 1)

      dustbinkey.value++
    }
    const backBtn = () => {
      router.go(-1)
    }
    window.onresize = function () {
      gettreeHeight()
    }

    let viewId = computed(() => route.query.viewId)
    onMounted(async () => {
      if (viewId.value) {
        getView(viewId.value)
      }
      gettreeHeight()

      if (route.query.tableId && treeRef.value.setChecked) {
        checkedkey.value = [Number(route.query.tableId)]
        setTimeout(() => {
          expandedkeys.value = treeRef.value.getCheckedKeys()
          treekey.value++
        }, 10)
      }

      // 拖拽的表信息
      console.log('start')
      bus.on('onDropTable', (e) => {
        console.log(e)
        dropTable.value = e
      })
    })

    onUnmounted(() => {
      console.log('unmounted')
      bus.off('onDropTable')
    })

    return {
      dustbinkey,
      treeRef,
      leftlist,
      checksheet,
      checkedFields,
      filterdata,
      treeHeight,
      relations,
      tablekey,
      searchtreeval,
      inputChanged,
      relationTableRef,

      treekey,
      leftitemkey,
      checkedValues,
      treeprops,
      expandedkeys,
      checkedkey,
      treedata,
      filterMethod,
      viewinfos,

      isDropped,
      handleDrop,
      HTML5Backend,
      downleftitem,
      upleftitem,

      fitlerVisible,
      cancleFilter,
      submitFilter,
      save,
      getjoinrelation,
      delTableField,
      reload,
      backBtn,
    }
  },
})
</script>

<style lang="scss" scoped>
@import '@/assets/style/pages/relationManage.scss';
</style>

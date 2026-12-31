<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex_between">
        <h2>批量添加组合事件属性</h2>
        <div class="page-top-r">
          <el-button round @click="toFiled">取消</el-button>
          <el-button round @click="saveEventfields" type="primary">保存</el-button>
        </div>
      </div>
      <div class="page-main">
        <div class="page-content">
          <h4>{{ enentName }}</h4>
          <el-table :data="showList" :height="maxHeight" border style="width: 100%">
            <el-table-column v-for="(list, index) in listdata" :key="index" :label="list.label" :min-width="list.tableWidth">
              <template #header>
                <span><i v-if="list.ismust" class="redicon">*</i>{{ list.label }}</span>
              </template>
              <template #default="scope">
                <component
                  v-if="scope.row.field || (!scope.row.field && list.isGetApi)"
                  :is="list.type + 'Temp'"
                  :fieldList="bizfieldList"
                  :itemprop="list"
                  :key="scope.row.field"
                  v-model:modelval="scope.row[list.code]"
                  @selectField="(code) => selectField(code, scope.$index)"
                  @selectevt="(t) => selectevt(t, scope.$index)"></component>
              </template>
            </el-table-column>
            <el-table-column width="70" fixed="right" label="操作">
              <template #default="scope">
                <el-button type="text" v-if="scope.row.field" @click="delrow(scope.$index)">删除</el-button>
                <!-- <div class="table_edit">
                  <el-icon v-if="scope.row.field"><Delete @click="delrow(scope.$index)" /></el-icon>
                </div> -->
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>

      <el-drawer :title="isedit ? '编辑组合事件属性' : '新建组合事件属性'" v-model="drawer" direction="rtl" :destroy-on-close="true">
        <div class="drawer-main">
          <div v-for="(item, index) in showdetail" :key="index" class="item">
            <label><i v-if="item.ismust">*</i>{{ item.label }}</label>
            <div class="label-r">
              <component :is="item.type + 'Temp'" :itemprop="item" v-model:modelval="item.default"></component>
            </div>
          </div>
        </div>
        <div class="footbtns">
          <el-button class="cancel" @click.stop="cancel">取消</el-button>
          <el-button type="primary" @click.stop="savefield">保存</el-button>
        </div>
      </el-drawer>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onBeforeMount, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import * as allTemp from '@/components/fieldTypes'
import evtcatchdata from './batchbi'
import { getEventbizfield, batchAddCondbizfield, getCondEvent, postEventbizfield, putEventbizfield } from '@/api/eventfield'

export default defineComponent({
  name: 'batchAddBI',
  components: { ...allTemp },
  setup(props) {
    const route = useRoute()
    const router = useRouter()
    const condEventID = route.params.eventID
    const source = route.params.source || 'bi'
    let maxHeight = ref(0)
    const getMaxHeight = () => {
      const height = document.documentElement.clientHeight
      maxHeight.value = height
    }

    //获取新增字段并初始化 新增list
    let bizfieldList = ref([])
    let listdata = reactive(JSON.parse(JSON.stringify(evtcatchdata.listdata)))

    // 获取事件属性列表 和 BI显示字段列表
    let enentName = ref()
    onBeforeMount(async () => {
      getCondEvent(condEventID).then((v: any) => {
        enentName.value = v.name
      })
    })

    //表格数据
    let showList = ref([{}])

    const delrow = (idx: number) => {
      let orgin = showList.value[idx] as any
      if (orgin.field) {
        const matched = bizfieldList.value.find((x: any) => x.field === orgin.field) as any
        matched.disabled = false
      }
      showList.value.splice(idx, 1)
    }
    const selectField = (item: string, idx: number) => {
      let curlist: any = {}
      const curbizfield = bizfieldList.value.find((x: any) => x.field === item) as any
      curbizfield.disabled = true
      let orgin = showList.value[idx] as any
      if (orgin.field) {
        const matched = bizfieldList.value.find((x: any) => x.field === orgin.field) as any
        matched.disabled = false
      }
      listdata.forEach((el: any) => {
        curlist[el.code] = el.default
      })
      curlist['field'] = item
      curlist['nameZh'] = curbizfield.nameZh
      curlist['bizField'] = curbizfield.id
      curlist['type'] = curbizfield.type
      showList.value[idx] = curlist
      showList.value.push({})
    }
    const selectevt = (item: any, idx: number) => {
      let adddata = reactive(JSON.parse(JSON.stringify(evtcatchdata.addfield)))
      if (item.code === 'add') {
        adddata = adddata.filter((x: { code: string }) => {
          return x.code !== 'id'
        })
        drawer.value = true
        isedit.value = false
        showdetail.value = adddata
      }
      if (item.code === 'edit') {
        showdetail.value = adddata.map((x: { default: string; code: string }) => {
          x.default = item.item[x.code]
          return x
        })
        drawer.value = true
        isedit.value = true
      }
      if (item.code === 'refresh') {
        getFields()
      }
    }

    //BI显示字段
    let isedit = ref(false)
    let drawer = ref(false)
    let showdetail = ref([{}])
    const savefield = async () => {
      let paramlist: any = {}
      let isok = ref(true)
      let label = ''
      showdetail.value.forEach((x: any) => {
        if (x.ismust && x.default !== 0 && !x.default) {
          isok.value = false
          label = x.label
        }
        paramlist[x.code] = x.default
      })
      if (!isok.value) {
        ElMessage.error(label + '不能为空')
        return
      }
      if (isedit.value) {
        if (bizfieldList.value.some((x: any) => x.id != paramlist.id && x.field == paramlist.field)) {
          ElMessage.error('字段名称已存在')
          return
        }
        if (bizfieldList.value.some((x: any) => x.id != paramlist.id && x.nameZh == paramlist.nameZh)) {
          ElMessage.error('中文描述已存在')
          return
        }
        let v = await putEventbizfield(paramlist)
        if (v == 0) {
          ElMessage.error('字段名称已存在')
          return
        } else {
          getFields()
        }
      } else {
        if (bizfieldList.value.some((x: any) => x.field == paramlist.field)) {
          ElMessage.error('字段名称已存在')
          return
        }
        if (bizfieldList.value.some((x: any) => x.nameZh == paramlist.nameZh)) {
          ElMessage.error('中文描述已存在')
          return
        }
        let v = await postEventbizfield(paramlist)
        if (v == 0) {
          ElMessage.error('字段名称已存在')
          return
        } else {
          getFields()
        }
      }
      drawer.value = false
    }
    const cancel = () => {
      drawer.value = false
    }

    //批量保存组合事件属性
    const saveEventfields = () => {
      const param = showList.value
        .filter((x: any) => x.field)
        .map((x: any) => {
          return {
            condEvent: Number(condEventID),
            bizField: x.bizField,
            nameZh: x.nameZh,
            nameEn: x.nameEn,
            unitZh: x.unitZh,
            unitEn: x.unitEn,
            displayType: x.displayType ? x.displayType : null,
            defaultZh: x.defaultZh,
            defaultEn: x.defaultEn,
            isVisible: x.isVisible,
            isCommon: x.isCommon,
            position: x.position,
            usages: (x.usages || []).reduce((sum: any, x: any) => sum + x),
            description: x.description,
            groupIDs: [],
            projectIDs: [],
          }
        })
      batchAddCondbizfield(param).then((v: any) => {
        router.push({ path: `/${source}/Event/Filed/` + route.params.eventID })
      })
    }
    const toFiled = () => {
      router.push({ path: `/${source}/Event/Filed/` + route.params.eventID })
    }

    const getFields = async () => {
      let res = await getEventbizfield(condEventID)
      bizfieldList.value = res as any
      showList.value
        .filter((s: any) => s.field)
        .forEach((s: any) => {
          const matched = bizfieldList.value.find((x: any) => x.field === s.field) as any
          matched.disabled = true
        })
    }
    onMounted(() => {
      showList.value = Array.from({ length: 1 }).map((v, k) => {
        return {}
      })
      getFields()
      getMaxHeight()
      window.onresize = () => {
        getMaxHeight()
      }
    })
    return {
      maxHeight,
      listdata,
      bizfieldList,

      enentName,
      showList,
      selectField,
      selectevt,
      delrow,

      drawer,
      isedit,
      showdetail,
      savefield,
      cancel,

      saveEventfields,
      toFiled,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    padding: 15px;
    .page-content {
      height: 100%;
      > h4 {
        line-height: 24px;
        margin-bottom: 6px;
      }
      .el-table {
        max-height: calc(100% - 30px);
        .redicon {
          color: #f56c6c;
          margin-right: 4px;
        }
        :deep(.el-table__body) {
          td {
            height: 50px;
          }
        }
        .table_edit {
          i {
            cursor: pointer;
          }
        }
      }
    }
  }
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>

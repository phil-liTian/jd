<template>
  <div class="tablebox">
    <el-table :data="tableData" :max-height="maxHeight" border size="small" style="width: 100%">
      <el-table-column label="DB事件及字段">
        <template #default="scope"> {{ baseEventsObj[scope.row.baseEvent] }} ({{ scope.row.dbField }}) </template>
      </el-table-column>
      <el-table-column prop="mallId" label="组合事件及字段">
        <template #default="scope">
          <div v-for="(relation, index) in scope.row.relations" :key="index">
            {{ condEventsObj[relation.condEvent] }} ({{ relation.bizFieldName }})
          </div>
        </template>
      </el-table-column>
      <el-table-column prop="dict" label="枚举类型" width="150"> </el-table-column>
      <el-table-column prop="abnormalCode" label="枚举异常值" width="150"> </el-table-column>
      <el-table-column label="状态" width="150">
        <template #default="scope">
          <span v-if="scope.row.status === 1">已配置</span>
          <span v-else-if="scope.row.status === 2">已排除</span>
          <span v-else>待处理</span>
        </template>
      </el-table-column>
      <el-table-column v-if="$commJS._point('abnormalEnum_manage')" fixed="right" label="操作" width="200">
        <template #default="scope">
          <el-button v-if="scope.row.status === 0" type="text" size="small" @click="exclude(scope.row)">排除</el-button>
          <el-button v-if="scope.row.status === 1" type="text" size="small" @click="del(scope.row)">删除记录</el-button>
          <el-button v-if="scope.row.status === 0" type="text" size="small" @click="edit(scope.row)"
            >配置枚举</el-button
          >
          <span v-if="scope.row.status === 1" class="tips">（已配置）</span>

          <el-popover
            popper-class="no-transition"
            v-if="scope.row.uniqueId"
            placement="left"
            width="fit-content"
            trigger="click"
          >
            <div v-if="scope.row.dataInfo && scope.row.dataInfo.hasParsed" class="data-info-popover">
              <div class="data-info">
                <span class="title">数据库实例：</span> <span>{{ scope.row.dataInfo.instance }}</span>
              </div>
              <div class="data-info">
                <span class="title"> 数据库名：</span> <span>{{ scope.row.dataInfo.database }}</span>
              </div>
              <div class="data-info">
                <span class="title"> 业务表名：</span> <span>{{ scope.row.dataInfo.table }} </span>
              </div>
              <div class="data-info">
                <span class="title"> 主键ID：</span> <span>{{ scope.row.dataInfo.id }} </span>
              </div>
            </div>
            <div v-if="scope.row.dataInfo && !scope.row.dataInfo.hasParsed" class="data-info-popover">
              <div class="data-info">
                <span class="title">唯一标识：</span> <span>{{ scope.row.dataInfo.uniqueId }}</span>
              </div>
            </div>
            <template #reference>
              <el-button @click="showDataInfo(scope.row)" type="text">异常数据</el-button>
            </template>
          </el-popover>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next"
      :total="paging.availCnt"
      :page-size="paging.size"
      :page-sizes="paging.sizes"
      :current-page="paging.index"
      @size-change="onSizeChanged"
      @current-change="onPageChanged"
    ></el-pagination>
  </div>
  <el-drawer
    :title="'编辑枚举值'"
    v-model="drawerenumer"
    direction="rtl"
    @close="drawerenumer = false"
    :destroy-on-close="true"
    :size="500"
  >
    <div class="drawer-main drawer-main-event">
      <div class="item">
        <label>枚举类型:</label>
        <div class="label-r">
          <el-input v-model="curenum.type" size="small" disabled></el-input>
        </div>
      </div>
      <div class="item">
        <label>枚举值:</label>
        <div class="label-r">
          <el-input v-model="curenum.code" size="small" disabled></el-input>
        </div>
      </div>
      <div class="item">
        <label><i class="redicon">*</i>中文描述:</label>
        <div class="label-r">
          <el-input v-model="curenum.name" size="small"></el-input>
        </div>
      </div>
    </div>
    <div class="footbtns">
      <el-button class="cancel" size="small" @click="drawerenumer = false">取 消</el-button>
      <el-button class="cancel" type="primary" size="small" @click="repair">保 存</el-button>
    </div>
  </el-drawer>
</template>

<script lang="ts">
import { defineComponent, onMounted, ref, reactive, toRefs } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import report from '../Diagnosis/report.vue'
import {
  delTaskGenerate,
  postAbnormalRepair,
  postAbnormalExclude,
  postAbnormalRecord,
  putReviewTask,
  getIncrementCheckList,
} from '@/api/dataQuality'

export default defineComponent({
  props: ['TableData', 'BaseEvents', 'CondEvents', 'EventRelations', 'MallData', 'Paging'],
  components: { report },
  emits: ['tableChange'],
  setup(props, context) {
    const route = useRoute()
    const router = useRouter()

    let maxHeight = ref(0)
    const getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 230
    }
    getMaxHeight()

    const state = reactive({
      drawerenumer: false,
      curenum: {},
      mallObjs: {} as any,
      baseEventsObj: {} as any,
      condEventsObj: {} as any,
    })

    props.BaseEvents.forEach((x: any) => {
      state.baseEventsObj[x.id] = x.name
    })
    props.CondEvents.forEach((x: any) => {
      state.condEventsObj[x.id] = x.name
    })

    let tableData = ref([{}])
    tableData.value = props.TableData
    let propPaging: any = {}
    propPaging = props.Paging
    let paging = reactive({
      availCnt: propPaging.availCnt,
      index: propPaging.index,
      sizes: [10, 20, 30, 50, 100],
      size: propPaging.size,
    })

    const onSizeChanged = (size: number) => {
      paging.size = size
      context.emit('tableChange', paging)
    }
    const onPageChanged = (page: number) => {
      paging.index = page
      context.emit('tableChange', paging)
    }

    const exclude = (row: any) => {
      postAbnormalExclude(row.id).then(() => {
        ElMessage.success('排除成功')
        context.emit('tableChange', paging)
      })
    }
    const edit = (row: any) => {
      const abnormalCode = row.abnormalCode
      const splicecode = abnormalCode.split('_')
      if (splicecode[0] !== row.dict) {
        ElMessage.error('异常枚举值前缀与枚举类型不一致，请与数据研发人员确认')
        return
      }
      state.drawerenumer = true
      state.curenum = {
        type: splicecode[0],
        code: splicecode[1],
        name: '',
      }
    }
    const repair = (row: any) => {
      const repair: any = state.curenum
      if (!repair.name) {
        ElMessage.error('中文描述不能为空')
        return
      }
      postAbnormalRepair(repair).then(() => {
        ElMessage.success('配置成功')
        state.drawerenumer = false
        context.emit('tableChange', paging)
      })
    }
    const del = (row: any) => {
      ElMessageBox.confirm('是否删除当前记录？')
        .then(async () => {
          postAbnormalRecord(row.id).then((v: any) => {
            context.emit('tableChange', paging)
          })
        })
        .catch(() => {})
    }

    onMounted(() => {})
    window.onresize = function () {
      getMaxHeight()
    }

    const showDataInfo = (row: any) => {
      // 实例.库名.表名@主键
      let tableInfos = row.uniqueId.split('.')
      if (tableInfos.length != 3) {
        row.dataInfo = {
          hasParsed: false,
          uniqueId: row.uniqueId,
        }
        return
      }

      let table = tableInfos[2].split('@')[0]
      row.dataInfo = {
        hasParsed: true,
        instance: tableInfos[0],
        database: tableInfos[1],
        table: table,
        id: tableInfos[2].slice(table.length + 1),
      }
    }

    return {
      ...toRefs(state),
      maxHeight,
      tableData,
      paging,
      onSizeChanged,
      onPageChanged,

      edit,
      exclude,
      repair,
      del,
      showDataInfo,
    }
  },
})
</script>

<style lang="scss" scoped>
.tablebox {
  height: 100%;
  .success {
    color: #67c23a;
  }
  .tips {
    font-size: 12px;
    color: #aaa;
  }
}
</style>
<style lang="scss">
.el-drawer {
  .drawer-main {
    .item {
      margin-bottom: 15px !important;
      .label-r {
        width: 100%;
      }
    }
  }
}

.el-popover {
  .data-info-popover {
    padding: 5px;

    .data-info {
      display: flex;
      margin: 5px 0;

      .title {
        width: 100px;
        text-align: right;
        font-weight: bold;
      }
    }
  }
}
</style>

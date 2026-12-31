<template>
  <div class="pageitem">
    <div class="page-top dis_flex">
      <h2>事件分区管理</h2>
      <div class="page-top-r">
        <el-input v-model.trim="keyword" autofocus clearable placeholder="请输入关键字" @input="searchEvt"></el-input>
      </div>
    </div>
    <div class="page-main">
      <div class="page-search dis_flex"></div>
      <div class="page-content">
        <el-table :data="showList" :max-height="maxHeight" border style="width: 100%">
          <el-table-column prop="id" label="事件ID" width="180"> </el-table-column>
          <el-table-column prop="name" label="事件名称" min-width="180"> </el-table-column>
          <el-table-column prop="nameZh" label="中文描述" min-width="180"> </el-table-column>
          <el-table-column prop="nameEn" label="事件分区">
            <template #default="scope">
              分区详情
              <el-popover popper-class="dt-popper" placement="bottom" title="" :width="400" trigger="click">
                <div class="dtlist">
                  <div class="item" v-for="(dt, idx) in scope.row.dtList" :key="idx">
                    <label>分区{{ idx + 1 }}：</label>
                    <span>{{ dt.startDate }} ~ {{ dt.endDate }}</span>
                    <span> {{ dt.dt }}</span>
                  </div>
                </div>
                <template #reference>
                  <span>
                    <el-icon v-if="scope.row.dtList && scope.row.dtList.length > 0 && $commJS._point('eventPartition_view')" class="color_hign cursor_pointer"
                      ><i class="iconfont icon-chakan"></i
                    ></el-icon>
                  </span>
                </template>
              </el-popover>
            </template>
          </el-table-column>
          <el-table-column prop="updaterName" label="更新人"> </el-table-column>
          <el-table-column prop="updateTime" label="更新时间">
            <template #default="scope">
              {{ scope.row.latestTime && $moment(scope.row.latestTime).format('YYYY-MM-DD HH:mm:ss') }}
            </template>
          </el-table-column>
          <el-table-column v-if="$commJS._point('eventPartition_manage')" fixed="right" label="操作" width="100">
            <template #default="scope">
              <el-icon v-if="$commJS._point('eventPartition_manage')">
                <EditPen @click="edit(scope.row)" />
              </el-icon>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          v-if="paging && paging.index"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
          :current-page="paging.index"
          :page-sizes="[10, 20, 30, 40]"
          :page-size="paging.size"
          layout="total, sizes, prev, pager, next, "
          :total="paging.availCnt">
        </el-pagination>
      </div>
    </div>

    <el-drawer title="事件分区编辑" v-model="drawer" direction="rtl" :destroy-on-close="true" size="600px">
      <div class="drawer-main">
        <div class="dtlist">
          <div class="item" v-for="(dt, idx) in editrow.dtList" :key="idx">
            <label>分区{{ idx + 1 }}：</label>
            <el-date-picker
              v-model="dt.dateValue"
              type="daterange"
              value-format="YYYY-MM-DD"
              range-separator="~"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              @change="datePickerChange" />
            <el-date-picker v-model="dt.dt" type="date" value-format="YYYY-MM-DD" placeholder="分区标识" />
            <el-icon>
              <Close @click="del(idx)" />
            </el-icon>
          </div>
        </div>
        <el-button type="text" @click="add">+添加分区</el-button>
      </div>
      <div class="footbtns">
        <el-button class="cancel" @click="cancel">取 消</el-button>
        <el-button type="primary" @click="submit">保 存</el-button>
      </div>
    </el-drawer>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import evtdata from './evtclass'
import { getBaseeventdtList, postBaseeventdt, putBaseeventdt, delBaseeventdt } from '@/api/entity'

let maxHeight = ref(0)
let getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 240
}

let paging: any = ref({})
let showList = ref([{}])
const getList = () => {
  const param = {
    keyword: keyword.value,
    paging: {
      index: paging.value && paging.value.index ? paging.value.index : 1,
      size: paging.value && paging.value.size ? paging.value.size : 20,
    },
  }
  getBaseeventdtList(param).then((v: any) => {
    showList.value = (v && v.list) || []
    paging.value = (v && v.paging) || {
      index: 1,
      size: 10,
    }
  })
}
const handleSizeChange = (item: number) => {
  paging.value.size = item
  getList()
}
const handleCurrentChange = (item: number) => {
  paging.value.index = item
  getList()
}
let drawer = ref(false)
let copyrow = ref()
let editrow = ref()
const edit = (item: any) => {
  copyrow.value = _.cloneDeep(item)
  editrow.value = _.cloneDeep(item)
  editrow.value.dtList.forEach((x: any) => {
    x.dateValue = [x.startDate, x.endDate]
  })
  drawer.value = true
}
const add = (item: any) => {
  const list = {
    dateValue: [],
    dt: '',
  }
  editrow.value.dtList.push(list)
}
const datePickerChange = (item: any) => {}
const del = (idx: number) => {
  editrow.value.dtList.splice(idx, 1)
}

let keyword = ref('')
const searchEvt = _.debounce(
  () => {
    getList()
  },
  500,
  {
    trailing: true,
  }
)

const cancel = () => {
  editrow.value = _.cloneDeep(copyrow.value)
  drawer.value = false
}
const submit = () => {
  let isok = true
  editrow.value.dtList.forEach((x: any) => {
    if (x.dateValue && x.dateValue.length === 2) {
      x.startDate = x.dateValue[0]
      x.endDate = x.dateValue[1]
    }
    if (!x.startDate || !x.endDate || !x.dt) {
      isok = false
    }
  })
  if (!isok) {
    ElMessage.error('时间不能为空！')
    return
  }
  console.log(evtdata)
  if (editrow.value.dtList.length > 1) {
    const ischeckok = evtdata.checkdt(editrow.value.dtList)
    if (!ischeckok) {
      ElMessage.error('时间区间不能重复！')
      return
    }
  }

  // 比较新旧row 无id的新增 有id值切时间改变的更新 移除的删除
  // 新增
  const addlist = editrow.value.dtList.filter((x: any) => !x.id)
  // 编辑
  const idlist = copyrow.value.dtList.filter((x: any) => x.id)
  const editlist = editrow.value.dtList.filter((x: any) => {
    const findlist = idlist.find((r: any) => r.id === x.id)
    return findlist && (findlist.startDate !== x.startDate || findlist.endDate !== x.endDate || findlist.dt !== x.dt)
  })
  // 删除
  const ids = editrow.value.dtList.map((x: any) => x.id)
  const dellist = copyrow.value.dtList.filter((x: any) => x.id && !ids.includes(x.id))

  ElMessageBox.confirm('确认保存？')
    .then(async () => {
      const adddts = addlist.map((x: any) => {
        const p = {
          baseEvent: copyrow.value.id,
          startDate: x.startDate,
          endDate: x.endDate,
          dt: x.dt,
        }
        return postBaseeventdt(p)
      })
      const editdts = editlist.map((x: any) => {
        const p = {
          id: x.id,
          baseEvent: copyrow.value.id,
          startDate: x.startDate,
          endDate: x.endDate,
          dt: x.dt,
        }
        return putBaseeventdt(p)
      })
      const deldts = dellist.map((x: any) => {
        return delBaseeventdt(x.id)
      })
      Promise.all([...adddts, ...editdts, ...deldts]).then((values: any) => {
        console.log(values)
        getList()
        drawer.value = false
      })
    })
    .catch(() => {})
}

getList()
getMaxHeight()
window.onresize = function () {
  getMaxHeight()
}
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    .page-content {
      height: calc(100% - 140px);
    }
  }
  .el-icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
  .drawer-main {
    .dtlist {
      .item {
        display: flex;
        align-items: center;
        :deep(.el-date-picker),
        :deep(.el-date-editor) {
          margin: 0 10px;
        }
      }
    }
    > .el-button {
      margin-left: 30px;
    }
  }
}
</style>
<style lang="scss">
.dt-popper {
  .dtlist {
    .item {
      line-height: 28px;
      span {
        margin-right: 20px;
      }
    }
  }
}
</style>

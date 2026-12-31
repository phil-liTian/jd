<template>
  <div class="pageitem page-m">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>自定义数据集</h2>
      </div>
      <div class="page-main">
        <div class="page-search dis_flex_between">
          <div>
            <el-select clearable v-model="applyValue" filterable @change="changeApply" size="large" placeholder="适用项目">
              <el-option label="所有项目" value="1" key="1"> </el-option>
              <el-option label="指定项目" value="2" key="2"> </el-option>
            </el-select>
            <el-input class="input_round" size="large" v-model="keyword" placeholder="请输入关键字" clearable @input="inputkeyword">
              <template #prefix>
                <el-icon class="el-input__icon">
                  <search />
                </el-icon> </template
            ></el-input>
          </div>
          <el-button type="primary" round size="large" @click="addView">+自定义数据集</el-button>
        </div>
        <div class="page-content">
          <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
            <el-table-column prop="viewId" label="ID" width="80">
              <template #default="scope">
                <el-button type="text" @click="jump(scope.row)">{{ scope.row.viewId }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="viewName" label="数据集" min-width="150">
              <template #default="scope">
                <el-icon class="el-icon-nocolor">
                  <i v-if="scope.row.visible" class="iconfont icon-xianshi"></i>
                  <i v-else class="iconfont icon-yincang"></i>
                </el-icon>
                &nbsp;<span>{{ scope.row.viewName }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="desc" label="中文描述" min-width="150"> </el-table-column>
            <el-table-column prop="tableName" label="视图名称" min-width="210"> </el-table-column>
            <el-table-column prop="projects" label="适用项目" min-width="120">
              <template #default="scope">
                <span v-if="scope.row.projects.length == 0">全部项目</span>
                <span v-else>
                  指定项目
                  <el-popover ref="popoverRef" popper-class="partprojectpopper" trigger="click" :width="550">
                    <ul>
                      <li v-for="(item, index) in curpartproject" :key="index">{{ projectJson[item] }}({{ item }})</li>
                    </ul>
                    <template #reference>
                      <el-icon class="color_hign cursor_pointer">
                        <i class="iconfont icon-chakan" @click="configEnum(scope.row)"></i>
                      </el-icon>
                    </template>
                  </el-popover>
                </span>
              </template>
            </el-table-column>
            <el-table-column prop="remark" label="备注" min-width="200"> </el-table-column>
            <el-table-column prop="position" label="显示顺序" min-width="100"> </el-table-column>
            <el-table-column prop="updaterName" label="更新人" min-width="160"> </el-table-column>
            <el-table-column prop="updateTime" label="更新时间" width="160"> </el-table-column>
            <el-table-column fixed="right" label="操作" width="140">
              <template #default="scope">
                <el-button type="text" @click="edit(scope.row)">编辑</el-button>
                <el-button type="text" v-if="scope.row.canPreview" @click="showpreview(scope.row)">查询</el-button>
                <el-button type="text" @click="del(scope.row)">删除</el-button>
                <!-- <div class="caozuo">
                  <el-icon class="icon_i" @click="edit(scope.row)">
                    <EditPen />
                  </el-icon>
                  <el-icon v-if="scope.row.canPreview" class="icon_i color_hign cursor_pointer">
                    <i class="iconfont icon-yulan" @click="showpreview(scope.row)"></i>
                  </el-icon>
                  <el-icon class="icon_i" @click="del(scope.row)">
                    <Delete />
                  </el-icon>
                </div> -->
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="page.index"
            :page-sizes="page.sizes"
            :page-size="page.size"
            layout="total, sizes, prev, pager, next, "
            :total="page.total">
          </el-pagination>
        </div>
      </div>
    </div>
  </div>
  <!-- 新增/编辑数据集 -->
  <editDrawer v-if="editdrawer" :editdrawer="editdrawer" :editdata="editdata" :projectsList="projectsList" @cancle="cancle" @submit="submit" />
  <!-- 预览 -->
  <!-- <previewDialog v-if="previewVisible" :previewVisible="previewVisible" :viewId="curviewId" @cancle="canclepreview" /> -->
  <dataPreview v-if="previewVisible" :previewVisible="previewVisible" :projectsList="projectsList" :viewId="curviewId" @cancle="canclepreview" />
</template>
<script lang="ts" setup>
import { ref, unref, reactive, onMounted } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import editDrawer from './editDrawer'
import previewDialog from './preview.vue'
import dataPreview from '../dataPreview/index.vue'
import { getProjects } from '@/api/eventfield'
import { getViews, deleteDatasetView } from '@/api/dataGather'

const router = useRouter()
const route = useRoute()

// 头部
const keyword = ref('')
const inputkeyword = () => {
  filterTableData()
}
const applyValue = ref('')
let showProjectList = ref([])
const changeApply = (item: any) => {
  filterTableData()
}

// 表格
let showTableData = ref([])
let page = reactive({
  sizes: [10, 20, 30, 50, 100],
  size: 10,
  index: 1,
  total: 0,
})
let tableData = ref([])
const getViewsList = async () => {
  const viewres: any = await getViews()
  tableData.value = viewres
  page.total = viewres.length
  filterTableData()
}
const projectsList = ref([])
const buttonRef = ref()
const popoverRef = ref()
let projectJson: any = ref({})
const getProjectsList = async () => {
  const vprojectres: any = await getProjects()
  projectsList.value = vprojectres
  projectsList.value.forEach((x: any) => {
    x.vname = `${x.name}(${x.projectID})`
  })
  showProjectList.value = projectsList.value
  vprojectres.forEach((x: any) => {
    projectJson.value[x.projectID] = x.name
  })
}
let curpartproject = ref()
const configEnum = (row: any) => {
  unref(popoverRef).popperRef?.delayHide?.()
  curpartproject.value = row.projects
}
const handleSizeChange = (size: number) => {
  page.size = size
  page.index = 1
  filterTableData()
}
const handleCurrentChange = (index: number) => {
  page.index = index
  filterTableData()
}
const filterTableData = () => {
  let copydata = _.cloneDeep(tableData.value)
  if (keyword.value) {
    copydata = copydata.filter((x: any) => {
      return x.viewName.includes(keyword.value) || x.desc.includes(keyword.value)
    })
  }
  if (applyValue.value == '1') {
    copydata = copydata.filter((x: any) => !x.projects || x.projects.length == 0)
  }
  if (applyValue.value == '2') {
    copydata = copydata.filter((x: any) => x.projects && x.projects.length > 0)
  }
  page.total = copydata.length
  showTableData.value = copydata.slice((page.index - 1) * page.size, page.index * page.size)
}
const jump = (item: any) => {
  // let { href } = router.resolve({
  //   path: `/dataset/relationManage`,
  //   query: { viewId: item.viewId },
  // })
  // window.open(href, '_blank')
  router.push({ path: `/dataset/relationManage`, query: { viewId: item.viewId } })
}
const edit = (row: any) => {
  editdata.value = _.cloneDeep(row)
  editdrawer.value = true
}
const previewVisible = ref(false)
let curviewId = ref()
const showpreview = (row: any) => {
  curviewId.value = row.viewId
  previewVisible.value = true
}
const canclepreview = (item: any) => {
  previewVisible.value = false
}
const del = (row: any) => {
  const param = {
    viewId: row.viewId,
  }
  ElMessageBox.confirm(`确认删除该数据集：${row.desc || row.viewName}？`, { roundButton: true })
    .then(async () => {
      deleteDatasetView(param).then((v: any) => {
        ElMessage.success('删除成功')
        tableData.value = tableData.value.filter((x: any) => x.viewId !== row.viewId)
        filterTableData()
      })
    })
    .catch(() => {})
}
const editdrawer = ref(false)
let editdata = ref({})

const addView = () => {
  editdata.value = {}
  editdrawer.value = true
}
const cancle = () => {
  editdrawer.value = false
}
const submit = () => {
  editdrawer.value = false
  getViewsList()
}

let maxHeight = ref()
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 230
}
onMounted(() => {
  getViewsList()
  getMaxHeight()
  getProjectsList()
})
window.onresize = function () {
  getMaxHeight()
}
</script>

<style lang="scss" scoped>
.caozuo {
  display: flex;
}
.icon_i {
  color: #5f99ff;
  cursor: pointer;
  margin-right: 10px;
}
.pageitem {
  .pagebox {
    background: #fff;
    border: 1px solid rgba(232, 236, 246, 1);
    border-radius: 10px;
    padding-bottom: 10px;
    height: 100%;
  }
  .page-main {
    height: 100%;
    padding: 15px;
    .page-search {
      width: 100%;
      .el-select {
        margin-right: 15px;
      }
    }
    .page-content {
      height: calc(100% - 55px);
    }
  }
}
.partprojectpopper {
  ul {
    margin-top: 5px;
    margin-bottom: 10px;
    display: flex;
    flex-wrap: wrap;
    li {
      border-radius: 20px;
      padding: 0 8px;
      background: #ededed;
      border: 1px solid #ccc;
      margin-right: 5px;
      margin-bottom: 5px;
      position: relative;
      color: #7b829e;
      span {
        display: none;
        width: 100%;
        height: 100%;
        border-radius: 20px;
        background: #ccc;
        position: absolute;
        left: 0;
        top: 0;
        text-align: center;
        b {
          font-weight: normal;
          color: #fff;
          cursor: pointer;
          &:hover {
            color: #5f99ff;
          }
        }
      }
      &:hover {
        span {
          display: block;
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

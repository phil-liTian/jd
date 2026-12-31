<template>
  <div class="list" id="layoutid" style="display: none">
    <div class="list-table">
      <div class="table-box" ref="tableref">
        <div class="table-top">
          <el-input
            class="filter"
            v-model="keywords"
            prefix-icon="el-icon-search"
            clearable
            @input="onInput"
            placeholder="请输入关键字"
          ></el-input>
        </div>
        <el-table :data="projectList" :max-height="maxHeight" border>
          <el-table-column prop="projectID" sortable label="项目ID" width="150"></el-table-column>
          <el-table-column sortable prop="name" label="项目名称">
            <template #default="scope">
              <a
                :href="`/a/console/dashboard/index/${scope.row.projectID}?projectID=${scope.row.projectID}`"
                target="_blank"
              >
                <el-link type="primary" :underline="false">{{ scope.row.name }}</el-link>
              </a>
            </template>
          </el-table-column>
          <el-table-column label="绑定业务ID">
            <template #default="scope">
              <span v-for="(item, idx) in scope.row.malls"
                >{{ item }}<span v-if="idx < scope.row.malls.length - 1">，</span></span
              >
            </template>
          </el-table-column>
          <el-table-column prop="projectTypeDesc" sortable label="项目类型" />
          <el-table-column label="操作" width="120">
            <template #default="scope">
              <a
                :href="`/a/console/dashboard/index/${scope.row.projectID}?projectID=${scope.row.projectID}`"
                target="_blank"
              >
                <el-link type="primary" :underline="false">访问</el-link>
              </a>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          :current-page="paging.index"
          :page-sizes="paging.sizes"
          :page-size="paging.size"
          layout="total, prev, pager, next, jumper"
          :total="paging.total"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>
  </div>
</template>
<script setup>
import { ref, reactive, watch, computed, onMounted } from 'vue'
import { useStore } from 'vuex'
import { getProjectList } from '@/api/base.ts'

const store = useStore()

const projectList = ref([])
const keywords = ref('')
const paging = reactive({
  sizes: [20, 40, 60],
  size: 20,
  index: 1,
  total: 0,
})

const maxHeight = ref(0)
const tableref = ref()
const getMaxHeight = () => {
  maxHeight.value = document.documentElement.clientHeight - 220
}
const getList = async () => {
  let param = {
    keyword: keywords.value && keywords.value.trim(),
    projectStatus: null,
    paging: {
      index: paging.index - 1,
      size: paging.size,
    },
  }
  try {
    let res = await getProjectList(param)
    let resList = res.data.list

    projectList.value = resList
    paging.total = res.data.paging.availCnt

    // 自动跳转逻辑
    if (resList.length > 0) {
      const groupProject = resList.find((project) => project.projectType === 'Group')
      const targetProject = groupProject || resList[0]
      if (targetProject) {
        window.location.href = `${window.location.origin}/a/console/dashboard/index/${targetProject.projectID}?projectID=${targetProject.projectID}`
      }
    } else {
      window.location.href = `${window.location.origin}/a/console/workbench`
    }
  } catch (error) {
    console.error('获取项目列表失败:', error)
  }
}
const handleSizeChange = (size) => {
  paging.size = size
  paging.index = 1
  getList()
}
const handleCurrentChange = (index) => {
  paging.index = index
  getList()
}

let timer = null
const onInput = () => {
  if (timer != null) clearTimeout(timer)
  timer = setTimeout(() => {
    getList()
  }, 500)
}

onMounted(() => {
  getMaxHeight()
  getList()
  window.onresize = function () {
    getMaxHeight()
  }
})
</script>

<style lang="scss" scoped>
.list {
  min-height: 100%;
  background: #f1f4fa;
  padding-top: 20px;

  .list-table {
    width: calc(100% - 24px);
    top: 20px;
    position: absolute;
    height: calc(100% - 20px);
    overflow-y: auto;
    background: #ffff;
    margin: 0 15px;
    padding: 15px;
    .table-top {
      text-align: right;
      .el-select {
        margin-right: 15px;
      }
      .filter {
        width: 200px;
        margin-bottom: 10px;
      }
    }

    .table-box {
      overflow-y: auto;
      .el-table {
        color: #333;
        .el-button {
          padding: 0;
        }
        .el-table__header {
          tr {
            th {
              color: #333;
            }
          }
        }
        .allmallIds {
          span {
            white-space: nowrap;
          }
        }
      }
      .el-pagination {
        margin-top: 10px;
      }
    }
  }
}
.ec-table,
.ec-table--fit {
  border: none;
}
</style>

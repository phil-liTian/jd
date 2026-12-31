<template>
  <template v-for="(customitem, idx) in tablesList" :key="idx">
    <div class="customitem" v-if="source != 'ob'">
      <span class="delcustombtn">
        <el-icon>
          <Delete @click="delcustom(idx)" />
        </el-icon>
      </span>
      <el-form-item label="指定项目">
        <div class="partProject" v-if="source == 'bi'">
          <ul v-if="customitem.projects && customitem.projects.length > 0">
            <li v-for="(item, index) in customitem.projects" :key="index">
              {{ projectJson[item] }}({{ item }})
              <span><b @click="delproject(idx, index)">删除</b></span>
            </li>
          </ul>
          <div class="addproject" v-if="customitem.projects.length < 5">
            <el-autocomplete
              v-if="customitem.showProjectInput"
              :key="projectkey"
              v-model="customitem.projectValue"
              :fetch-suggestions="(q, cb) => inputProject(q, cb, idx)"
              class="inline-input w-50"
              placeholder="请输入项目名称或ID"
              @select="(node) => projectSelect(node, idx)" />
            <el-button type="text" @click="addProject(idx)">+添加项目</el-button>
          </div>
        </div>
        <div v-else class="partProject">
          <ul v-if="customitem.projects && customitem.projects.length > 0">
            <li v-for="(item, index) in customitem.projects" :key="index">
              {{ item }}
              <span><b @click="delproject(idx, index)">删除</b></span>
            </li>
          </ul>
          <div class="addproject" v-if="customitem.projects.length < 5">
            <el-input
              v-model="customitem.projectValue"
              v-if="customitem.showProjectInput"
              maxlength="50"
              clearable
              @input="correctProjectID(idx)"
              @keyup.enter="projectSelect(null, idx)"
              placeholder="请输入项目ID"
              autocomplete="off" />
            <el-button type="text" @click="addProject(idx)">+添加项目</el-button>
          </div>
        </div>
      </el-form-item>
      <el-form-item label="事件表" prop="table">
        <el-input v-model.trim="customitem.table" maxlength="50" clearable autocomplete="off" />
      </el-form-item>
      <el-form-item label="污点表" prop="invalidEventTable">
        <el-input v-model.trim="customitem.invalidEventTable" maxlength="50" clearable autocomplete="off" />
      </el-form-item>
      <el-form-item label="实时表" prop="realtimeTable">
        <el-input v-model.trim="customitem.realtimeTable" maxlength="50" clearable autocomplete="off" />
      </el-form-item>
    </div>
  </template>
  <el-form-item label="" v-if="source != 'ob'">
    <el-button class="addcustombtn" type="text" v-if="tables.length < 5" round @click="addCustomTable">+ 指定项目存储表</el-button>
  </el-form-item>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import _ from 'lodash'
import { insertDbEvent, updateDbEvent, getBaseEvents, getProjects } from '@/api/eventfield'
const route = useRoute()

const props = defineProps<{
  tables: []
}>()
const emit = defineEmits(['cancle', 'submit'])

let tablesList: any = ref(props.tables)
let source = route.params.source || 'bi'
// 指定项目存储表
const addCustomTable = () => {
  const item = {
    id: 0,
    scope: 'CUSTOM',
    table: '',
    invalidEventTable: '',
    realtimeTable: '',
    projects: [],
    projectValue: '',
  }
  tablesList.value.push(item)
}
let correctProjectID = (idx: any) => {
  if (tablesList.value[idx].projectValue) {
    tablesList.value[idx].projectValue = tablesList.value[idx].projectValue.toString().replace(/[^\d]/g, '')
  }
}

// 是否有项目列表
let projectsList: any = ref([])
let projectJson: any = ref({})
let showProjectList = ref([])
const addProject = (idx: any) => {
  tablesList.value[idx].showProjectInput = true
}
const initprojects = async () => {
  if (source != 'bi') return
  let v = await getProjects()
  projectsList.value = v
  projectsList.value.forEach((x: any) => {
    projectJson.value[x.projectID] = `${x.name}(${x.projectID})`
  })
  showProjectList.value = projectsList.value.map((x: any) => {
    projectJson.value[x.projectID] = x.name
    return {
      value: `${x.name}(${x.projectID})`,
      link: x.projectID,
    }
  })
}
const inputProject = (queryString: string, cb: any, idx: number) => {
  const results = showProjectList.value.filter(createFilter(queryString, idx))
  cb(results)
}
const createFilter = (queryString: string, idx: number) => {
  let projects = tablesList.value.flatMap((x: any) => x.projects)
  return (restaurant: any) => {
    return (restaurant.value.includes(queryString) || String(restaurant.link).includes(queryString)) && !projects.includes(restaurant.link)
  }
}
const projectkey = ref(1)
const projectSelect = (item: any, idx: any) => {
  if (source == 'bi') {
    tablesList.value[idx].projects.push(item.link)
  } else {
    if (tablesList.value[idx].projectValue) {
      let projectID = Number(tablesList.value[idx].projectValue)
      let projects = tablesList.value.flatMap((x: any) => x.projects)
      if (!projects.includes(projectID)) tablesList.value[idx].projects.push(projectID)
    }
  }
  tablesList.value[idx].projectValue = ''
  projectkey.value += 1
  tablesList.value[idx].showProjectInput = false
}

const delproject = (idx: any, cusidx: any) => {
  tablesList.value[idx].projects.splice(cusidx, 1)
}
const delcustom = (idx: any) => {
  tablesList.value.splice(idx, 1)
}
const exportParam = () => {
  return tablesList.value
}

onMounted(async () => {
  await initprojects()
})
defineExpose({ exportParam })
</script>
<style lang="scss" scoped>
.addproject {
  display: flex;
  .el-button {
    margin-left: 8px;
  }
}
.customitem {
  position: relative;
  margin-top: 30px;
  margin-bottom: 10px;
  &::before {
    display: block;
    content: '';
    height: 1px;
    width: 100%;
    background: #e8ecf6;
    margin-bottom: 15px;
  }
  .delcustombtn {
    display: none;
    position: absolute;
    right: -5px;
    top: 30px;
    z-index: 2;
    cursor: pointer;
    .el-icon {
      color: #5f99ff;
      cursor: pointer;
    }
  }
  &:hover {
    .delcustombtn {
      display: block;
    }
  }
}
.partProject {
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
</style>

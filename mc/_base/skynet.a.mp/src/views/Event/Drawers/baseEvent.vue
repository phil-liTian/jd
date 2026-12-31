<template>
  <div class="pageitem" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <el-drawer :title="title" v-model="drawer" direction="rtl" @close="cancel" :append-to-body="true" :destroy-on-close="true">
      <template #header>
        <el-text class="drawer-title">{{ title }}</el-text>
      </template>
      <div ref="drawerref" class="drawer-main">
        <el-form ref="myRef" :model="frommodel" :rules="fromrules" label-width="100px" status-icon>
          <el-form-item label=" 事件ID" prop="baseEvent">
            <el-input :disabled="onlyShow" v-model.trim="frommodel.baseEvent" clearable @input="correctNum" autocomplete="off" maxlength="9" />
          </el-form-item>
          <el-form-item label="事件名称" prop="name">
            <el-input :disabled="onlyShow" v-model.trim="frommodel.name" maxlength="50" @input="correctName" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="中文描述" prop="nameZh">
            <el-input :disabled="onlyShow" v-model.trim="frommodel.nameZh" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="英文描述" prop="nameEn">
            <el-input :disabled="onlyShow" v-model.trim="frommodel.nameEn" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="事件来源" prop="dataSource">
            <el-radio v-model="frommodel.dataSource" :label="0">项目</el-radio>
            <el-radio v-model="frommodel.dataSource" :label="1">BI项目组</el-radio>
          </el-form-item>
          <el-form-item label="业务库/表" prop="tableSource">
            <el-input type="textarea" :disabled="onlyShow" v-model="frommodel.tableSource" :rows="4" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="事件表" prop="table">
            <el-input :disabled="onlyShow" v-model.trim="frommodel.table" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="污点表" prop="invalidEventTable">
            <el-input :disabled="onlyShow" v-model.trim="frommodel.invalidEventTable" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="实时表" prop="realtimeTable">
            <el-input :disabled="onlyShow" v-model.trim="frommodel.realtimeTable" maxlength="50" clearable autocomplete="off" />
          </el-form-item>

          <template v-for="(customitem, idx) in frommodel.tables" :key="idx">
            <div class="customitem" v-if="source != 'ob'">
              <span class="delcustombtn">
                <el-icon v-if="!onlyShow">
                  <Delete @click="delcustom(idx)" />
                </el-icon>
              </span>
              <el-form-item label="指定项目">
                <div class="partProject" v-if="source == 'bi'">
                  <ul v-if="customitem.projects && customitem.projects.length > 0">
                    <li v-for="(item, index) in customitem.projects" :key="index">
                      {{ projectJson[item] }}({{ item }})
                      <span v-if="!onlyShow"><b @click="delproject(idx, index)">删除</b></span>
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
                      popper-append-to-body
                      @select="(node) => projectSelect(node, idx)" />
                    <el-button :disabled="onlyShow" type="text" @click="addProject(idx)">+添加项目</el-button>
                  </div>
                </div>
                <div v-else class="partProject">
                  <ul v-if="customitem.projects && customitem.projects.length > 0">
                    <li v-for="(item, index) in customitem.projects" :key="index">
                      {{ item }}
                      <span v-if="!onlyShow"><b @click="delproject(idx, index)">删除</b></span>
                    </li>
                  </ul>
                  <div class="addproject" v-if="customitem.projects.length < 5">
                    <el-input
                      v-model="customitem.projectValue"
                      v-if="customitem.showProjectInput"
                      maxlength="50"
                      clearable
                      :disabled="onlyShow"
                      @input="correctProjectID(idx)"
                      @keyup.enter="projectSelect(null, idx)"
                      placeholder="请输入项目ID"
                      autocomplete="off" />
                    <el-button :disabled="onlyShow" type="text" @click="addProject(idx)">+添加项目</el-button>
                  </div>
                </div>
              </el-form-item>
              <el-form-item label="业务库/表" prop="tableSource">
                <el-input type="textarea" :disabled="onlyShow" v-model="customitem.tableSource" :rows="4" clearable autocomplete="off" />
              </el-form-item>
              <el-form-item label="事件表" prop="table">
                <el-input :disabled="onlyShow" v-model.trim="customitem.table" maxlength="50" clearable autocomplete="off" />
              </el-form-item>
              <el-form-item label="污点表" prop="invalidEventTable">
                <el-input :disabled="onlyShow" v-model.trim="customitem.invalidEventTable" maxlength="50" clearable autocomplete="off" />
              </el-form-item>
              <el-form-item label="实时表" prop="realtimeTable">
                <el-input :disabled="onlyShow" v-model.trim="customitem.realtimeTable" maxlength="50" clearable autocomplete="off" />
              </el-form-item>
            </div>
          </template>
          <el-form-item label="" v-if="source != 'ob'">
            <el-button class="addcustombtn" type="text" v-if="frommodel.tables.length < 5" :disabled="onlyShow" round @click="addCustomTable">
              + 指定项目存储表
            </el-button>
          </el-form-item>

          <el-form-item label="是否实时更新" prop="isRealtime">
            <el-radio :disabled="onlyShow" v-model="frommodel.isRealtime" :label="true">是</el-radio>
            <el-radio :disabled="onlyShow" v-model="frommodel.isRealtime" :label="false">否</el-radio>
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns" v-if="onlyShow">
        <el-button type="primary" round @click="cancel">关闭</el-button>
      </div>
      <div class="footbtns" v-else>
        <el-button class="cancel" round @click="cancel">取消</el-button>
        <el-button type="primary" round @click="submit()">保存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts">
import { BaseEvent } from '../class'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import { defineComponent, reactive, ref, onMounted } from 'vue'
import { insertDbEvent, updateDbEvent, getBaseEvents, getProjects } from '@/api/eventfield'
export default defineComponent({
  name: 'BaseEvent',
  props: {
    baseEvent: {
      type: Number,
    },
    condEvent: {
      type: Number,
      required: true,
    },
    index: {
      type: Number,
      required: true,
    },
    onlyShow: {
      type: Boolean,
      required: true,
    },
  },
  setup(props, context) {
    const route = useRoute()
    let source = route.params.source || 'bi'
    let frommodel = reactive<BaseEvent>({
      name: '',
      nameZh: '',
      nameEn: '',
      table: '',
      invalidEventTable: '',
      realtimeTable: '',
      tables: [] as any[],
      isRealtime: false,
      filter: { a: '', b: '', c: 0 },
      tableSource: '',
      dataSource: 0,
    })
    interface RestaurantItem {
      value: string
      link: number
    }

    let loading = ref(false)
    let loadingText = ref('')
    let list: BaseEvent[] = reactive([])
    let drawer = ref<boolean>(true)
    let title = props.onlyShow ? '查看基础事件_DB' : ref(props.baseEvent && props.baseEvent > 0 ? '编辑基础事件_DB' : '新增基础事件_DB')
    let myRef = ref(null)
    let fromrules = reactive({
      baseEvent: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value) {
              callback('请输入事件ID')
              return
            }
            if (frommodel.originId && frommodel.originId > 0) {
              if (frommodel.originId == value) {
                callback()
                return
              }
            }
            if (list.some((x) => x.baseEvent == value)) {
              callback('事件ID已存在')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      name: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入基础事件')
              return
            }
            if (list.some((x) => x.baseEvent != frommodel.originId && x.name == value)) {
              callback('基础事件已存在')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      nameZh: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            if (list.some((x) => x.baseEvent != frommodel.originId && x.nameZh == value)) {
              callback('中文描述已存在')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      table: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入表名称')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
    })

    const getList = async () => {
      if (props.baseEvent && props.baseEvent > 0) {
        loading.value = true
      }
      let res = (await getBaseEvents(props.condEvent)) as BaseEvent[]
      list.push(...res)
      if (props.baseEvent && props.baseEvent > 0) {
        let baseEvent = list.find((x) => x.baseEvent == props.baseEvent)
        baseEvent = JSON.parse(JSON.stringify(baseEvent))
        if (baseEvent && baseEvent.tables) {
          let matched: any = baseEvent.tables.find((x: any) => x.scope == 'COMMON')
          if (matched) {
            frommodel.table = matched.table
            frommodel.invalidEventTable = matched.invalidEventTable
            frommodel.realtimeTable = matched.realtimeTable
            frommodel.tableId = matched.id
            frommodel.tableSource = matched.tableSource
            frommodel.dataSource = matched.dataSource || 0
            baseEvent.tables = baseEvent.tables.filter((x: any) => x.scope == 'CUSTOM')
          }
        }
        Object.assign(frommodel, baseEvent)
      }
    }

    // 是否有项目列表
    let projectsList: any = ref([])
    let projectJson: any = ref({})
    let showProjectList = ref([])
    const addProject = (idx: any) => {
      frommodel.tables[idx].showProjectInput = true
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
      let projects = frommodel.tables.flatMap((x: any) => x.projects)
      return (restaurant: RestaurantItem) => {
        return (restaurant.value.includes(queryString) || String(restaurant.link).includes(queryString)) && !projects.includes(restaurant.link)
      }
    }
    const projectkey = ref(1)
    const projectSelect = (item: any, idx: any) => {
      if (source == 'bi') {
        frommodel.tables[idx].projects.push(item.link)
      } else {
        if (frommodel.tables[idx].projectValue) {
          let projectID = Number(frommodel.tables[idx].projectValue)
          let projects = frommodel.tables.flatMap((x: any) => x.projects)
          if (!projects.includes(projectID)) frommodel.tables[idx].projects.push(projectID)
        }
      }
      frommodel.tables[idx].projectValue = ''
      projectkey.value += 1
      frommodel.tables[idx].showProjectInput = false
    }
    const delproject = (idx: any, cusidx: any) => {
      frommodel.tables[idx].projects.splice(cusidx, 1)
    }
    const delcustom = (idx: any) => {
      frommodel.tables.splice(idx, 1)
    }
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
        tableSource: '',
      }
      frommodel.tables.push(item)
    }
    let correctProjectID = (idx: any) => {
      if (frommodel.tables[idx].projectValue) {
        frommodel.tables[idx].projectValue = frommodel.tables[idx].projectValue.toString().replace(/[^\d]/g, '')
      }
    }

    let cancel = () => {
      context.emit('close')
    }

    let submit = () => {
      let from = myRef.value as any
      from.validate(async (valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        const tables = [
          {
            id: frommodel.tableId,
            scope: 'COMMON',
            table: frommodel.table,
            invalidEventTable: frommodel.invalidEventTable,
            realtimeTable: frommodel.realtimeTable,
            projects: [],
            tableSource: frommodel.tableSource,
          },
        ]
        frommodel.tables.forEach((x: any) => {
          tables.push({
            id: x.id,
            scope: 'CUSTOM',
            table: x.table,
            invalidEventTable: x.invalidEventTable,
            realtimeTable: x.realtimeTable,
            projects: x.projects,
            tableSource: x.tableSource,
          })
        })
        if (tables.some((x: any) => !x.table || x.table.length == 0)) {
          ElMessage.warning('事件表必填')
          return
        }
        if (tables.filter((x) => x.scope == 'CUSTOM').some((x: any) => !x.projects || x.projects.length == 0)) {
          ElMessage.warning('指定项目必填')
          return
        }
        let param = {
          baseEvent: frommodel.baseEvent,
          condEvent: frommodel.condEvent,
          originId: frommodel.originId,
          name: frommodel.name,
          nameZh: frommodel.nameZh,
          nameEn: frommodel.nameEn,
          tables,
          isRealtime: frommodel.isRealtime,
          dataSource: frommodel.dataSource,
        }
        if (frommodel.originId) {
          await updateDbEvent(param)
          context.emit('refreshTitleWhenbaseeventChange', props.index)
        } else {
          await insertDbEvent(param)
          context.emit('bindingBaseeventCallback', props.index)
        }
        ElMessage.success('保存成功')
      })
    }

    let correctNum = () => {
      if (frommodel.baseEvent) {
        frommodel.baseEvent = frommodel.baseEvent.toString().replace(/[^\d]/g, '')
      }
    }

    let correctName = () => {
      if (frommodel.name) {
        frommodel.name = frommodel.name.replace(/[\u4e00-\u9fa5]/g, '')
      }
    }

    onMounted(async () => {
      if (props.baseEvent) {
        frommodel.originId = props.baseEvent
      }
      frommodel.condEvent = props.condEvent
      await getList()
      await initprojects()
      setTimeout(() => {
        loading.value = false
      }, 300)
    })

    return {
      source,
      loading,
      loadingText,
      frommodel,
      drawer,
      list,
      myRef,
      title,
      correctProjectID,
      fromrules,
      addProject,
      addCustomTable,
      inputProject,
      projectSelect,
      projectJson,
      delproject,
      delcustom,
      cancel,
      submit,
      correctNum,
      correctName,
      projectkey,
    }
  },
})
</script>

<style lang="scss" scoped>
.drawer-main {
  margin-right: 10px;
}
.addcustombtn {
  margin-left: 0;
  padding-left: 0;
}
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
    background: #E8ECF6;
    margin-bottom: 15px;
  }
  .delcustombtn {
    display: none;
    position: absolute;
    right: 0;
    top: 25px;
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

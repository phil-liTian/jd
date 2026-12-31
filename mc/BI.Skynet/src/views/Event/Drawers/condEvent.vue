<template>
  <div class="pageitem" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <el-drawer :title="title" v-model="drawer" direction="rtl" @close="cancel" :append-to-body="true" :destroy-on-close="true">
      <template #header>
        <el-text class="drawer-title">{{ title }}</el-text>
      </template>
      <div class="drawer-main">
        <el-form ref="myRef" class="eventform" :model="frommodel" :rules="fromrules" label-width="99px" status-icon>
          <el-form-item label="事件ID" prop="condEvent">
            <el-input v-model.trim="frommodel.condEvent" @input="correctCondEvent" clearable autocomplete="off" maxlength="9" />
          </el-form-item>
          <el-form-item label="事件名称" prop="name">
            <el-input v-model.trim="frommodel.name" maxlength="50" @input="correctName" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="中文描述" prop="nameZh">
            <el-input v-model.trim="frommodel.nameZh" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="英文描述" prop="nameEn">
            <el-input v-model.trim="frommodel.nameEn" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="事件分类" v-if="frommodel.condEvent != 1" prop="category">
            <el-select clearable v-model="frommodel.category" placeholder="请选择事件分类">
              <el-option v-for="item in categories" :label="item.name" :value="item.id" :key="item.id"> </el-option>
            </el-select>
            <el-icon @click="redirectToCategory">
              <Plus />
            </el-icon>
            <el-icon @click="getCategories">
              <RefreshRight />
            </el-icon>
          </el-form-item>
          <el-form-item label="是否明细事件" v-if="frommodel.condEvent != 1" prop="isDetail">
            <el-radio v-model="frommodel.isDetail" :label="true">是</el-radio>
            <el-radio v-model="frommodel.isDetail" :label="false">否</el-radio>
          </el-form-item>
          <el-form-item label="是否可见" v-if="frommodel.condEvent != 1" prop="visible">
            <el-radio v-model="frommodel.visible" :label="true">是</el-radio>
            <el-radio v-model="frommodel.visible" :label="false">否</el-radio>
          </el-form-item>
          <el-form-item label="显示顺序" v-if="!frommodel.isDetail" prop="position">
            <el-input v-model.trim="frommodel.position" maxlength="5" clearable @input="correctPosition" autocomplete="off" />
          </el-form-item>
          <el-form-item label="事件类型" v-if="source == 'ob'" prop="eventDataType">
            <el-radio v-model="frommodel.eventDataType" :label="0">统计</el-radio>
            <el-radio v-model="frommodel.eventDataType" :label="1">明细</el-radio>
          </el-form-item>
          <el-form-item label="适用项目" v-if="frommodel.condEvent != 1 && source != 'ob' && !frommodel.isDetail" prop="usage">
            <div class="flexradio">
              <el-radio-group v-model="frommodel.usage">
                <el-radio :label="'ALL_PROJECTS'">所有项目</el-radio>
                <el-radio label="SPECIFIC_GROUP">指定BI集团</el-radio>
                <el-radio label="SPECIFIC_PROJECT">指定BI项目</el-radio>
              </el-radio-group>
            </div>
            <div v-show="frommodel.usage == 'SPECIFIC_PROJECT'">
              <div v-if="source == 'bi'">
                <ul class="project_ul">
                  <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.projectIDs">
                    <i>{{ projectJson[item] }}</i>
                    <span @click="onRemoveProject(index)" class="del">删除</span>
                  </li>
                </ul>
                <el-select filterable @change="onAddProject" clearable v-model="selectedProjectId" placeholder="请输入关键字">
                  <el-option v-for="item in projectList.filter((x) => !x.disabled)" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </div>
              <div v-else>
                <ul class="project_ul">
                  <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.projectIDs">
                    <i>{{ item }}</i>
                    <span @click="onRemoveProject(index)" class="del">删除</span>
                  </li>
                </ul>
                <el-input
                  v-model="selectedProjectId"
                  maxlength="50"
                  clearable
                  @input="correctProjectId"
                  @keyup.enter="onAddProject"
                  placeholder="请输入BI项目ID"
                  autocomplete="off" />
              </div>
            </div>
            <div v-show="frommodel.usage == 'SPECIFIC_GROUP'">
              <div v-if="source == 'bi'">
                <ul class="project_ul">
                  <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.groupIDs">
                    <i>{{ groupJson[item] }}</i>
                    <span @click="onRemoveGroup(index)" class="del">删除</span>
                  </li>
                </ul>
                <el-select filterable @change="onAddGroup" clearable v-model="selectedProjectId" placeholder="请输入关键字">
                  <el-option v-for="item in groupList.filter((x) => !x.disabled)" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </div>
              <div v-else>
                <ul class="project_ul">
                  <li class="wordellipsis" :key="item" v-for="(item, index) in frommodel.groupIDs">
                    <i>{{ item }}</i>
                    <span @click="onRemoveGroup(index)" class="del">删除</span>
                  </li>
                </ul>
                <el-input
                  v-model="selectedProjectId"
                  maxlength="50"
                  clearable
                  @input="correctProjectId"
                  @keyup.enter="onAddGroup"
                  placeholder="请输入BI集团ID"
                  autocomplete="off" />
              </div>
            </div>
          </el-form-item>
          <el-form-item label="备注" v-if="!frommodel.isDetail" prop="description">
            <el-input type="textarea" :rows="3" placeholder="100字以内" maxlength="100" clearable v-model.trim="frommodel.description"> </el-input>
          </el-form-item>
          <el-form-item label="AI事件描述" prop="description">
            <el-input type="textarea" :rows="3" placeholder="100字以内" maxlength="100" clearable v-model.trim="frommodel.aiDescription"> </el-input>
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button class="cancel" round @click="cancel">取消</el-button>
        <el-button type="primary" round @click="submit">保存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, PropType, watch, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { CondEvent, SelectItem } from '../class'
import { ElMessage } from 'element-plus'
import { getEventCategories, getCondEvent, updateCondEvent, addCondEvent, getProjects, getProjectgroups } from '@/api/eventfield'
export default defineComponent({
  name: 'CondEvent',
  props: {
    condEvent: {
      type: Number,
    },
    validateName: {
      type: Function as PropType<(name: string, id?: number) => boolean>,
      required: true,
    },
    validateDesc: {
      type: Function as PropType<(nameZh: string, id?: number) => boolean>,
      required: true,
    },
    validateDescEN: {
      type: Function as PropType<(nameEn: string, id?: number) => boolean>,
      required: true,
    },
    validateId: {
      type: Function as PropType<(id: number) => boolean>,
      required: true,
    },
  },
  setup(props, context) {
    let route = useRoute()
    let router = useRouter()
    let source = route.params.source || 'bi'
    let frommodel: CondEvent = reactive({
      name: '',
      nameZh: '',
      nameEn: '',
      visible: true,
      projectIDs: [],
      groupIDs: [],
      usage: 'ALL_PROJECTS',
      scope: '',
      description: '',
      aiDescription: '',
      eventDataType: 0,
      position: 0,
      isDetail: false,
    })
    let loading = ref(false)
    let loadingText = ref('')
    let fromrules = reactive({
      condEvent: [
        {
          validator: (rule: any, value: any, callback: any) => {
            if (!value) {
              callback('请输入事件ID')
              return
            }
            if (frommodel.originId == frommodel.condEvent) {
              callback()
              return
            }
            if (!props.validateId(value)) {
              callback('已存在相同的事件ID')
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
          validator: (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入事件名称')
              return
            }
            if (!props.validateName(value, frommodel.originId)) {
              callback('已存在相同的事件名称')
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
          validator: (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            if (!props.validateDesc(value, frommodel.originId)) {
              callback('已存在相同的中文描述')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      nameEn: [
        {
          validator: (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback()
              return
            }
            if (!props.validateDescEN(value, frommodel.originId)) {
              callback('已存在相同的英文描述')
              return
            }
            callback()
          },
          trigger: 'blur',
        },
      ],
      category: [
        {
          validator: (rule: any, value: any, callback: any) => {
            if (frommodel.condEvent == 1) {
              callback()
              return
            }
            if (!value) {
              callback('请选择事件分类')
              return
            }
            callback()
          },
          required: true,
          trigger: 'change',
        },
      ],
      position: [{ required: true, message: '请输入显示顺序', trigger: 'blur' }],
      scope: [{ required: true, message: '请选择Scope', trigger: 'change' }],
    })
    let categories: SelectItem[] = reactive([])
    let projectList = reactive<SelectItem[]>([])
    let projectJson = ref({} as any)
    let groupList = reactive<SelectItem[]>([])
    let groupJson = ref({} as any)
    let title = ref(props.condEvent && props.condEvent > 0 ? '编辑组合事件' : '新建组合事件')
    let selectedProjectId = ref('')
    let drawer = ref<boolean>(true)
    let myRef = ref(null)

    let getEvent = async () => {
      if (props.condEvent && props.condEvent > 0) {
        loading.value = true
        let res = (await getCondEvent(props.condEvent)) as CondEvent
        frommodel.originId = res.condEvent
        frommodel.condEvent = res.condEvent
        frommodel.name = res.name
        frommodel.nameZh = res.nameZh
        frommodel.nameEn = res.nameEn
        frommodel.category = res.category
        frommodel.visible = res.visible
        frommodel.scope = res.scope
        frommodel.position = res.position
        frommodel.description = res.description
        frommodel.projectIDs = res.projectIDs || []
        frommodel.groupIDs = res.groupIDs || []
        frommodel.eventDataType = res.eventDataType
        frommodel.isDetail = res.isDetail || false
        frommodel.aiDescription = res.aiDescription || ''
        frommodel.usage = 'ALL_PROJECTS'
        if (frommodel.projectIDs && frommodel.projectIDs.length > 0) {
          frommodel.usage = 'SPECIFIC_PROJECT'
        }
        if (frommodel.groupIDs && frommodel.groupIDs.length > 0) {
          frommodel.usage = 'SPECIFIC_GROUP'
        }
      }
    }

    let getCategories = async () => {
      let res = (await getEventCategories()) as SelectItem[]
      categories.push(...res)
    }

    let getProjectList = async () => {
      if (source == 'bi') {
        let res = (await getProjects()) as []
        res.forEach((x: any) => {
          let name = `${x.name}(${x.projectID})`
          let disabled = frommodel.projectIDs.includes(x.projectID)
          projectJson.value[x.projectID] = name
          projectList.push({ id: x.projectID, name: name, disabled: disabled })
        })
      }
    }

    let getGroupList = async () => {
      if (source == 'bi') {
        let res = (await getProjectgroups()) as []
        res.forEach((x: any) => {
          let name = `${x.name}(${x.id})`
          let disabled = frommodel.groupIDs.includes(x.id)
          groupJson.value[x.id] = name
          groupList.push({ id: x.id, name: name, disabled: disabled })
        })
      }
    }

    let onRemoveProject = (index: number) => {
      if (source == 'bi') {
        let id = frommodel.projectIDs[index]
        let item = projectList.find((x) => x.id == id) as SelectItem
        item.disabled = false
      }
      frommodel.projectIDs.splice(index, 1)
    }

    let onRemoveGroup = (index: number) => {
      if (source == 'bi') {
        let id = frommodel.groupIDs[index]
        let item = groupList.find((x) => x.id == id) as SelectItem
        item.disabled = false
      }
      frommodel.groupIDs.splice(index, 1)
    }

    let onAddProject = () => {
      if (frommodel.projectIDs.includes(Number(selectedProjectId.value))) {
        selectedProjectId.value = ''
        return
      }
      if (source == 'bi') {
        let index = projectList.findIndex((x: any) => x.id == selectedProjectId.value)
        projectList[index].disabled = true
        frommodel.projectIDs.push(Number(selectedProjectId.value))
      } else {
        if (selectedProjectId.value && selectedProjectId.value.toString().trim().length > 0) {
          if (!frommodel.projectIDs.includes(Number(selectedProjectId.value))) {
            frommodel.projectIDs.push(Number(selectedProjectId.value))
          }
        }
      }
      selectedProjectId.value = ''
    }

    let onAddGroup = () => {
      if (frommodel.groupIDs.includes(Number(selectedProjectId.value))) {
        selectedProjectId.value = ''
        return
      }
      if (source == 'bi') {
        let index = groupList.findIndex((x: any) => x.id == selectedProjectId.value)
        groupList[index].disabled = true
        frommodel.groupIDs.push(Number(selectedProjectId.value))
      } else {
        if (selectedProjectId.value && selectedProjectId.value.toString().trim().length > 0) {
          if (!frommodel.groupIDs.includes(Number(selectedProjectId.value))) {
            frommodel.groupIDs.push(Number(selectedProjectId.value))
          }
        }
      }
      selectedProjectId.value = ''
    }

    let correctProjectId = () => {
      if (selectedProjectId.value) {
        selectedProjectId.value = selectedProjectId.value.toString().replace(/[^\d]/g, '')
      }
    }

    let submit = () => {
      let from = myRef.value as any
      from.validate(async (valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        if (frommodel.usage == 'ALL_PROJECTS') {
          frommodel.projectIDs = []
          frommodel.groupIDs = []
        }
        if (frommodel.usage == 'SPECIFIC_GROUP') {
          frommodel.projectIDs = []
          if (!frommodel.groupIDs || frommodel.groupIDs.length == 0) {
            ElMessage.warning('请选择适用BI集团')
            return
          }
        }
        if (frommodel.usage == 'SPECIFIC_PROJECT') {
          frommodel.groupIDs = []
          if (!frommodel.projectIDs || frommodel.projectIDs.length == 0) {
            ElMessage.warning('请选择适用BI项目')
            return
          }
        }
        if (frommodel.originId) {
          await updateCondEvent(frommodel)
        } else {
          await addCondEvent(frommodel)
        }
        ElMessage.success('保存成功')
        await context.emit('reload')
      })
    }

    let cancel = () => {
      context.emit('close')
    }

    let redirectToCategory = () => {
      const { href } = router.resolve({
        path: `/${source}/Eventclass`,
        query: {},
      })
      window.open(href, '_blank')
    }

    let correctCondEvent = () => {
      if (frommodel.condEvent) {
        frommodel.condEvent = frommodel.condEvent.toString().replace(/[^\d]/g, '')
      }
    }

    let correctName = () => {
      if (frommodel.name) {
        frommodel.name = frommodel.name.replace(/[\u4e00-\u9fa5]/g, '')
      }
    }

    let correctDescEn = () => {
      if (frommodel.nameEn) {
        frommodel.nameEn = frommodel.nameEn.replace(/[\u4e00-\u9fa5]/g, '')
      }
    }

    let correctPosition = () => {
      if (frommodel.position) {
        frommodel.position = frommodel.position.toString().replace(/[^\d]/g, '')
      }
    }
    onMounted(async () => {
      await getEvent()
      await getCategories()
      await getProjectList()
      await getGroupList()
      setTimeout(() => {
        loading.value = false
      }, 300)
    })

    return {
      source,
      correctProjectId,
      loading,
      loadingText,
      frommodel,
      drawer,
      myRef,
      projectJson,
      title,
      fromrules,
      categories,
      cancel,
      submit,
      selectedProjectId,
      projectList,
      onAddProject,
      onRemoveProject,
      getCategories,
      redirectToCategory,
      correctCondEvent,
      correctPosition,
      correctName,
      correctDescEn,
      groupList,
      groupJson,
      onAddGroup,
      onRemoveGroup,
    }
  },
})
</script>
<style scoped lang="scss">
.project_ul {
  display: flex;
  flex-wrap: wrap;
  li {
    position: relative;
    max-width: max-content;
    margin-right: 10px;
    background: #eee;
    border-radius: 9px;
    line-height: 25px;
    padding: 0px 3px;
    margin-bottom: 5px;
    display: flex;
    span {
      display: none;
      position: relative;
      border-radius: 9px;
      cursor: pointer;
    }
    i {
      text-overflow: ellipsis;
      max-width: max-content;
      overflow: hidden;
    }
    &:hover {
      .del {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100%;
        height: 100%;
        background: #aaaaaa;
        color: #f2f6fc;
        border-radius: 20px;
        position: absolute;
        left: 0;
        top: 0;
      }
    }
    .del {
      display: none;
    }
  }
}
</style>

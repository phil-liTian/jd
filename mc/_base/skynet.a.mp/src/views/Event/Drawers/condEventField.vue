<template>
  <div class="pageitem" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <el-drawer
      :title="title"
      v-model="drawer"
      direction="rtl"
      @close="cancel"
      size="32%"
      :wrapperClosable="false"
      :destroy-on-close="true"
      :append-to-body="true">
      <div ref="drawerref" class="drawer-main">
        <el-form ref="myRef" :model="frommodel" :rules="fromrules" status-icon label-width="100px">
          <el-form-item label="字段ID" v-if="frommodel.id" prop="id">
            <el-input v-model.trim="frommodel.id" disabled autocomplete="off" />
          </el-form-item>
          <el-form-item label="字段名称" prop="bizField">
            <el-select v-model="frommodel.bizField" filterable style="width: 100%" clearable placeholder="请选择字段" @change="fieldChange">
              <el-option
                :disabled="item.disabled == true"
                v-for="item in commonFields"
                :key="item.id"
                :label="`${item.field} (${item.nameZh})`"
                :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="中文描述" prop="nameZh">
            <el-input v-model.trim="frommodel.nameZh" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="英文描述" prop="nameEn">
            <el-input v-model.trim="frommodel.nameEn" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="单位(中文)" v-if="[0, 2].includes(frommodel.dataType)" prop="unitZh">
            <el-input v-model.trim="frommodel.unitZh" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="单位(英文)" v-if="[0, 2].includes(frommodel.dataType)" prop="unitEn">
            <el-input v-model.trim="frommodel.unitEn" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="百分比" v-if="[0, 2].includes(frommodel.dataType)" prop="isPercent">
            <el-radio v-model="frommodel.isPercent" :label="true">开启</el-radio>
            <el-radio v-model="frommodel.isPercent" :label="false">关闭</el-radio>
          </el-form-item>
          <el-form-item label="保留小数" v-if="[0, 2].includes(frommodel.dataType)" prop="displayType">
            <el-select v-model="frommodel.displayType" style="width: 100%">
              <el-option key="0" :value="0" label="不保留" />
              <el-option key="1" :value="1" label="两位小数" />
              <el-option key="2" :value="2" label="两位小数 有则显示 无则不显示" />
            </el-select>
          </el-form-item>
          <el-form-item label="缺省值(中文)" v-if="frommodel.dataType != 15" prop="defaultZh">
            <el-input v-model.trim="frommodel.defaultZh" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="缺省值(英文)" v-if="frommodel.dataType != 15" prop="defaultEn">
            <el-input v-model.trim="frommodel.defaultEn" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="显示顺序" prop="position">
            <el-input v-model.trim="frommodel.position" maxlength="5" clearable @input="correctNum" autocomplete="off" />
          </el-form-item>
          <el-form-item label="字段用途" v-if="frommodel.dataType != 15" multiple prop="usageList">
            <el-checkbox-group v-model="frommodel.usageList">
              <el-checkbox :label="4">指标</el-checkbox>
              <el-checkbox :label="2">分组</el-checkbox>
              <el-checkbox :label="1">筛选</el-checkbox>
            </el-checkbox-group>
          </el-form-item>
          <el-form-item label="是否可见" prop="isVisible">
            <el-radio v-model="frommodel.isVisible" :label="true">是</el-radio>
            <el-radio v-model="frommodel.isVisible" :label="false">否</el-radio>
          </el-form-item>
          <el-form-item label="是否常用字段" prop="isCommon" v-if="!condEvent.isDetail && frommodel.dataType != 15">
            <el-radio v-model="frommodel.isCommon" :label="true">是</el-radio>
            <el-radio v-model="frommodel.isCommon" :label="false">否</el-radio>
          </el-form-item>
          <el-form-item
            label="适用项目"
            v-if="
              frommodel.condEvent != 1 &&
              source != 'ob' &&
              (!condEvent.projectIDs || condEvent.projectIDs.length == 0) &&
              (!condEvent.groupIDs || condEvent.groupIDs.length == 0)
            "
            prop="usage">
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
          <el-form-item label="备注" prop="description">
            <el-input type="textarea" :rows="2" maxlength="100" placeholder="100字以内" v-model="frommodel.description"> </el-input>
          </el-form-item>
          <el-form-item label="AI补充信息" v-if="[1].includes(frommodel.dataType)" prop="aiAddonType">
            <aiAddon :fieldId="frommodel.id" fieldType="event" ref="aiAddonRef" />
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button class="cancel" round @click="cancel">取消</el-button>
        <el-button type="primary" round @click="submit()">保存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts">
import { CondEventBizField, Eventbizfield, SelectItem } from '../class'
import { defineComponent, reactive, ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { postCondbizfield, updateCondbizfield, getEventbizfield, getCondbizfield, getProjects, getProjectgroups } from '@/api/eventfield'
import aiAddon from '../components/aiAddon.vue'
export default defineComponent({
  name: 'CondEventField',
  components: { aiAddon },
  props: {
    fieldId: {
      type: Number,
    },
    condEvent: {
      type: Object,
      required: true,
    },
  },
  setup(props, context) {
    let drawer = ref<boolean>(true)
    let loading = ref(false)
    let loadingText = ref('')
    let title = ref(props.fieldId && props.fieldId > 0 ? '编辑组合事件字段' : '添加组合事件字段')
    let myRef = ref(null)
    let aiAddonRef = ref(null) as any
    let commonFields = reactive<Eventbizfield[]>([])
    let frommodel = reactive<CondEventBizField>({
      condEvent: 0,
      nameZh: '',
      nameEn: '',
      unitZh: '',
      unitEn: '',
      displayType: 0,
      defaultZh: '',
      defaultEn: '',
      position: 0,
      usageList: [4, 2, 1],
      isVisible: true,
      isCommon: true,
      description: '',
      dataType: 1,
      isPercent: false,
      projectIDs: [],
      groupIDs: [],
      usage: 'ALL_PROJECTS',
    })

    let fromrules = reactive({
      bizField: [{ required: true, message: '请选择字段', trigger: 'change' }],
      nameZh: [{ required: true, message: '请输入中文描述', trigger: 'blur' }],
      position: [{ required: true, message: '请输入显示顺序', trigger: 'blur' }],
      usageList: [{ required: true, message: '请选择字段用途', trigger: 'change' }],
    })

    let cancel = () => {
      context.emit('close')
    }

    let submit = () => {
      let from = myRef.value as any
      let noError = aiAddonRef.value == null || aiAddonRef.value.validate()
      from.validate(async (valid: boolean) => {
        if (!valid) {
          return
        }
        if (!noError) return
        await post()
      })
    }

    let post = async () => {
      let temp = Array(3).fill(0)
      frommodel.usageList.forEach((x) => {
        temp[Number(x)] = 1
      })
      let sum = (frommodel.usageList || []).reduce((sum: any, x: any) => sum + x)
      frommodel.usages = sum
      if (![0, 2].includes(frommodel.dataType)) {
        frommodel.displayType = null
        frommodel.isPercent = false
      }
      if (frommodel.dataType == 15) {
        frommodel.isCommon = true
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
      let ref = aiAddonRef.value as any
      if (frommodel.id && frommodel.id > 0) {
        await updateCondbizfield(frommodel)
        await ref?.save(frommodel.id)
        await context.emit('refresh', frommodel.id)
      } else {
        let id = await postCondbizfield(frommodel)
        await ref?.save(id)
        await context.emit('refresh', id)
      }
      ElMessage.success('保存成功')
    }

    let getCommonFields = async () => {
      let res = (await getEventbizfield(props.condEvent.id)) as any
      commonFields.splice(0)
      commonFields.push(...res)
    }

    let getCondEventbizfield = async () => {
      if (props.fieldId && props.fieldId > 0) {
        loading.value = true
        let res = (await getCondbizfield(props.fieldId)) as any
        Object.assign(frommodel, res)
        frommodel.usageList = []
        //7  111 4 2 1
        //1  001 1
        //2  010 2
        //4  100 1
        //3  011 2 1
        //5  101 4 1
        //6  110 4 2
        frommodel.projectIDs = frommodel.projectIDs || []
        frommodel.groupIDs = frommodel.groupIDs || []
        frommodel.usage = 'ALL_PROJECTS'
        if ([0, 2].includes(frommodel.dataType)) {
          frommodel.displayType = frommodel.displayType == 0 ? frommodel.displayType : frommodel.displayType || 2
        } else {
          frommodel.displayType = frommodel.displayType || 0
        }
        if (frommodel.projectIDs.length > 0) {
          frommodel.usage = 'SPECIFIC_PROJECT'
        }
        if (frommodel.groupIDs.length > 0) {
          frommodel.usage = 'SPECIFIC_GROUP'
        }
        if (frommodel.usages && frommodel.usages > 0) {
          if (frommodel.usages & 1) frommodel.usageList.push(1)
          if ((frommodel.usages >> 1) & 1) frommodel.usageList.push(2)
          if ((frommodel.usages >> 2) & 1) frommodel.usageList.push(4)
        }
        let matched = commonFields.find((x) => x.id == frommodel.bizField) as Eventbizfield
        if (matched) matched.disabled = false
      }
    }

    let fieldChange = (id: any) => {
      let matched = commonFields.find((x) => x.id == id) as Eventbizfield
      if (matched) {
        frommodel.nameZh = matched.nameZh
        frommodel.dataType = matched.type
        if ([0, 2].includes(frommodel.dataType)) {
          frommodel.displayType = 0
        }
      }
    }

    let correctNum = () => {
      if (frommodel.position) {
        frommodel.position = frommodel.position.toString().replace(/[^\d]/g, '')
      }
    }

    let selectedProjectId = ref('')
    let projectList = reactive<SelectItem[]>([])
    let projectJson = ref({} as any)
    let groupList = reactive<SelectItem[]>([])
    let groupJson = ref({} as any)
    let route = useRoute()
    let source = route.params.source || 'bi'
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

    onMounted(async () => {
      frommodel.condEvent = props.condEvent.id
      await getCondEventbizfield()
      await getCommonFields()
      await getProjectList()
      await getGroupList()
      setTimeout(() => {
        loading.value = false
      }, 300)
    })

    return {
      source,
      loading,
      loadingText,
      frommodel,
      commonFields,
      projectJson,
      drawer,
      myRef,
      aiAddonRef,
      title,
      fromrules,
      cancel,
      submit,
      fieldChange,
      correctNum,
      groupList,
      groupJson,
      onAddGroup,
      onRemoveGroup,
      selectedProjectId,
      projectList,
      correctProjectId,
      onAddProject,
      onRemoveProject,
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

<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancle">
    <template #header>
      <el-text class="drawer-title">{{ editdata.viewId ? '编辑基本信息' : '新建自定义数据集' }}</el-text>
    </template>
    <template #default>
      <el-form ref="formref" v-if="drawer" :rules="rules" :model="ruleForm" label-width="120px" status-icon>
        <el-form-item v-if="ruleForm.viewId" label="ID" prop="viewId">
          <el-input v-model="ruleForm.viewId" disabled />
        </el-form-item>
        <el-form-item label="数据集" prop="viewName">
          <el-input v-model="ruleForm.viewName" @input="correctValue('viewName')" />
        </el-form-item>
        <el-form-item label="中文描述" prop="desc">
          <el-input v-model="ruleForm.desc" placeholder="不超过10个字" />
        </el-form-item>
        <el-form-item label="视图名称" prop="tableName">
          <el-input v-model="ruleForm.tableName" @input="correctValue('tableName')" />
        </el-form-item>
        <el-form-item label="distinctId" prop="distinctId">
          <el-select
            clearable
            :disabled="!editdata.canPreview"
            v-model="ruleForm.distinctId"
            filterable
            style="width: 100%"
            @change="filterEvents"
            placeholder="数据集关系保存后填写">
            <el-option v-for="item in fileds" :key="item" :value="item" :label="item">
              {{ item }}
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="mallcooId" prop="mallcooId">
          <el-select
            :disabled="!editdata.canPreview"
            clearable
            style="width: 100%"
            v-model="ruleForm.mallcooId"
            filterable
            @change="filterEvents"
            placeholder="数据集关系保存后填写">
            <el-option v-for="item in fileds" :key="item" :value="item" :label="item">
              {{ item }}
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="是否可见" prop="visible">
          <el-radio-group v-model="ruleForm.visible">
            <el-radio :label="true">是</el-radio>
            <el-radio :label="false">否</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="显示顺序" prop="position">
          <el-input v-model="ruleForm.position" maxlength="6" />
        </el-form-item>
        <el-form-item label="适用项目" prop="projects">
          <el-radio-group v-model="projectRadio" @change="changeProject">
            <el-radio label="all">所有项目</el-radio>
            <el-radio label="part">指定项目</el-radio>
            <div v-if="projectRadio === 'part'" class="partProject">
              <ul>
                <li v-for="(item, index) in ruleForm.projects" :key="index">
                  {{ projectJson[item] }}({{ item }})
                  <span><b @click="delproject(index)">删除</b></span>
                </li>
              </ul>
              <div class="addproject">
                <el-autocomplete
                  :key="projectkey"
                  v-model="projectValue"
                  :fetch-suggestions="inputProject"
                  class="inline-input w-50"
                  placeholder="请输入关键字"
                  @select="projectSelect" />
              </div>
            </div>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input v-model="ruleForm.remark" type="textarea" placeholder="200字以内" />
        </el-form-item>
      </el-form>
    </template>
    <template #footer>
      <div>
        <el-button class="cancle" round @click="cancle">取 消</el-button>
        <el-button type="primary" round @click="submit(formref)">保 存</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import _ from 'lodash'
import { FormInstance, FormRules, ElTreeV2, ElLoading } from 'element-plus'
import { postDatasetView, putDatasetView, getDatasetViewDbFields } from '@/api/dataGather'

const props = defineProps<{
  editdrawer: boolean
  editdata: any
  projectsList: Array<{}>
}>()
const emit = defineEmits(['cancle', 'submit'])

let drawer = ref(false)
drawer.value = props.editdrawer
const formref = ref<FormInstance>()
const rules = reactive<FormRules>({
  viewName: [{ required: true, message: '请输入数据集名称', trigger: 'blur' }],
  desc: [{ required: true, message: '请输入中文描述', trigger: 'blur' }],
  tableName: [{ required: true, message: '请输入视图名称', trigger: 'blur' }],
})

const projectkey = ref(0)
const projectRadio = ref('all')
const projectValue = ref('')
const fileds = reactive([] as any)
let projectJson: any = ref({})
let showProjectList = props.projectsList.map((x: any) => {
  projectJson.value[x.projectID] = x.name
  return {
    value: `${x.name}(${x.projectID})`,
    link: x.projectID,
  }
})

const changeProject = (item: any) => {}
interface RestaurantItem {
  value: string
  link: number
}
let correctValue = (key: any) => {
  if (ruleForm[key]) {
    ruleForm[key] = ruleForm[key].replace(/[^A-Za-z0-9\._-]/g, '')
  }
}
let ruleForm: any = reactive({
  // name: '',
  viewName: '',
  desc: '',
  tableName: '',
  distinctId: '',
  mallcooId: '',
  visible: true,
  position: 0,
  projects: [],
  remark: '',
})
if (props.editdata && props.editdata.viewId) {
  ruleForm = props.editdata
  if (ruleForm.projects && ruleForm.projects.length > 0) {
    projectRadio.value = 'part'
  }
}
const inputProject = (queryString: string, cb: any) => {
  const results = showProjectList.filter(createFilter(queryString))
  cb(results)
}
const createFilter = (queryString: string) => {
  return (restaurant: RestaurantItem) => {
    return (restaurant.value.includes(queryString) || String(restaurant.link).includes(queryString)) && !ruleForm.projects.includes(restaurant.link)
  }
}
const projectSelect = (item: any) => {
  ruleForm.projects.push(item.link)
  projectValue.value = ''
  projectkey.value++
}
const delproject = (idx: any) => {
  ruleForm.projects.splice(idx, 1)
}
const addProject = () => {}
const cancle = () => {
  emit('cancle', false)
}
const submit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      console.log('submit!')
      let param: any = {
        // name: ruleForm.name,
        viewName: ruleForm.viewName,
        desc: ruleForm.desc,
        tableName: ruleForm.tableName,
        distinctId: ruleForm.distinctId,
        mallcooId: ruleForm.mallcooId,
        visible: ruleForm.visible,
        position: Number(ruleForm.position),
        projects: ruleForm.projects,
        remark: ruleForm.remark,
      }
      const loadingInstance = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
      try {
        if (ruleForm.viewId) {
          param.viewId = ruleForm.viewId
          await putDatasetView(param)
          emit('submit', false)
        } else {
          await postDatasetView(param)
          emit('submit', false)
        }
        loadingInstance.close()
      } catch (error) {
        loadingInstance.close()
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
const getFileds = async () => {
  if (!props.editdata.viewId) return
  const viewFields: any = await getDatasetViewDbFields({ viewId: props.editdata.viewId })
  fileds.push(...viewFields)
}
onMounted(() => {
  getFileds()
  if (props.editdata.canPreview) {
    rules['distinctId'] = [{ required: true, message: '请选择distinctId', trigger: 'blur' }]
    rules['mallcooId'] = [{ required: true, message: '请选择mallcooId', trigger: 'blur' }]
  }
})
</script>

<style lang="scss" scoped>
.addproject {
  display: flex;
  .el-button {
    margin-left: 8px;
  }
}
.el-radio-group {
  align-items: normal;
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

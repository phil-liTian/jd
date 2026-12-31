<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="标签对象：" prop="type">
                <el-select v-model="searchForm.type" class="wd-320" style="max-width: 100%" clearable placeholder="请选择标签对象">
                  <el-option v-for="(item, index) in typeList" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="标签分类：" prop="name">
                <el-input class="wd-320" v-model.trim="searchForm.name" clearable placeholder="请输入标签分类" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="标签名称：" prop="tagName">
                <el-input class="wd-320" v-model.trim="searchForm.tagName" clearable placeholder="请输入标签名称" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box">
        <el-button v-if="checkPermission(qyPermisstion.UpdateTag)" plain type="primary" @click="addNewTag">新增标签</el-button>
        <async-button type="3"></async-button>
        <el-button plain type="primary" @click="gotoBatchTagPage" style="margin-left: 10px">批量打标签</el-button>
        <el-button plain type="primary" @click="gotoAutoTagPage">自动打标签</el-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1200px; max-width: 100%">
          <el-table-column label="标签ID" width="180" prop="id"></el-table-column>
          <el-table-column label="标签类型" width="180">
            <template v-slot="scope">
              {{ getCorpTagTypeName(scope.row.corpTagType) }}
            </template>
          </el-table-column>
          <el-table-column label="标签对象" width="180">
            <template v-slot="scope">
              {{ getTypeName(scope.row.type) }}
            </template>
          </el-table-column>
          <el-table-column label="标签分类" min-width="180" prop="name"></el-table-column>
          <el-table-column label="标签名称" min-width="180">
            <template v-slot="scope">
              <div v-if="scope.row.tagNames" :title="scope.row.tagNames.join(';')">{{ scope.row.tagNames.join(';') }}</div>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="120">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.UpdateTag)">
                <el-button v-if="scope.row.corpTagType == 2" link type="primary" size="small" @click="editContent(scope)">编辑</el-button>
                <el-button v-if="scope.row.corpTagType == 2" link type="primary" size="small" @click="deleteContent(scope.row.id)">删除</el-button>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <el-dialog title="标签管理" v-model="showModel" width="500px" @close="closeForm">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="100px">
          <el-form-item label="标签类型：" prop="corpTagType">
            <el-select v-model="formData.corpTagType" class="wd-320" style="max-width: 100%" placeholder="请选择标签类型" :disabled="isEdit">
              <el-option v-for="(item, index) in corpTagTypeListFilter" :key="item.id" :value="item.id" :label="item.name"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="标签对象：" prop="type">
            <el-select v-model="formData.type" class="wd-320" style="max-width: 100%" clearable placeholder="请选择标签对象" :disabled="isEdit">
              <el-option v-for="(item, index) in typeList" :key="item.id" :value="item.id" :label="item.name"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="标签分类：" prop="name">
            <el-input class="wd-320" v-model.trim="formData.name" clearable placeholder="请输入标签分类" :disabled="isEdit" />
          </el-form-item>
          <template v-if="formData.tagList?.length">
            <el-form-item :label="index === 0 ? '标签：' : ''" v-for="(item, index) in formData.tagList" :key="index">
              <el-input class="wd-320" v-model.trim="formData.tagList[index].name" clearable placeholder="" />
              <el-button style="margin-left: 10px" link type="primary" size="small" @click="deleteTag(index)">删除</el-button>
            </el-form-item>
          </template>
          <el-form-item :label="!formData.tagList?.length ? '标签：' : ''">
            <el-button style="margin-left: 10px" link type="primary" size="small" @click="addTag">新增标签</el-button>
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit" @click="saveData(formDataRef)">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog title="标签管理" v-model="showModel2" width="500px">
        <div>确认是否删除该标签</div>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel2 = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit2" @click="corpTagDelete">提交</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import AsyncButton from '@/components/AsyncButton/index.vue'
import { addCorpTagApi, getCorpTagListApi, deleteCorpTagApi, updateCorpTagApi } from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const formDataRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)
const showModel = ref(false)
const showModel2 = ref(false)
const isEdit = ref(false)
const isSubmit = ref(false)
const isSubmit2 = ref(false)

const typeList: any = ref([
  {
    id: 1,
    name: '客户',
  },
  {
    id: 2,
    name: '客户联系人',
  },
  {
    id: 3,
    name: '客户群',
  },
])

const corpTagTypeListFilter: any = ref([
  {
    id: 2,
    name: '项目标签',
  },
])

const corpTagTypeList: any = ref([
  {
    id: 1,
    name: '集团标签',
  },
  {
    id: 2,
    name: '项目标签',
  },
  {
    id: 3,
    name: '系统标签',
  },
])

let searchForm = reactive({
  mallId: mallID.value,
  corpTagType: [1, 2, 3],
  type: '',
  name: '',
  tagName: '',
})

let formData = reactive({
  id: '',
  corpTagType: '',
  type: '',
  name: '',
  tagList: [],
})

let deleteData = reactive({
  id: '',
})

let tableData = reactive({
  data: [],
})

const formDataRules = reactive<FormRules>({
  corpTagType: [
    {
      required: true,
      message: '请选择标签类型',
      trigger: 'change',
    },
  ],
  type: [{ required: true, message: '选择标签对象', trigger: 'blur' }],
  name: [{ required: true, message: '输入标签分类', trigger: 'blur' }],
})

const getData = async () => {
  const res: any = await getCorpTagListApi({
    ...searchForm,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      let list = res.data || []
      list.forEach((item: any) => {
        item.tagNames = item.tagList?.length ? item.tagList.map((item: any) => item.name) : []
      })
      Object.assign(tableData, {
        data: list || [],
      })
    }
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

const submitForm = () => {
  getData()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const editContent = (scope: any) => {
  isEdit.value = true
  const { id, corpTagType, type, name, tagList } = scope.row
  Object.assign(formData, {
    id,
    corpTagType,
    type,
    name,
    tagList,
  })
  showModel.value = true
}

const deleteContent = (id: any) => {
  deleteData.id = id
  showModel2.value = true
}

const corpTagUpdate = async () => {
  const res: any = await updateCorpTagApi({
    ...formData,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      submitForm()
    }
  }
  isSubmit.value = false
}

const corpTagAdd = async () => {
  const res: any = await addCorpTagApi({
    mallId: mallID.value,
    corpTagType: formData.corpTagType,
    type: formData.type,
    name: formData.name,
    tagList: formData.tagList,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      submitForm()
    }
  }

  isSubmit.value = false
}

const corpTagDelete = async () => {
  if (isSubmit2.value) return
  isSubmit2.value = true

  const res: any = await deleteCorpTagApi({
    id: deleteData.id,
    status: -1,
  })
  if (res.bizCode === 1) {
    submitForm()
    deleteData.id = ''
    showModel2.value = false
  }

  isSubmit2.value = false
}

const saveData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      if (!formData.tagList.length) {
        ElMessage({
          message: '标签不能为空',
          type: 'error',
        })
        return
      }
      const isTagNull = formData.tagList.some((item: any) => item.name == '')
      if (isTagNull) {
        ElMessage({
          message: '请填写标签',
          type: 'error',
        })
        return
      }

      if (isSubmit.value) return
      isSubmit.value = true

      if (formData.id) {
        corpTagUpdate()
      } else {
        corpTagAdd()
      }
      showModel.value = false
    } else {
      console.log('error submit!', fields)
    }
  })
}

const addNewTag = () => {
  isEdit.value = false
  formData.tagList.push({ name: '' })
  showModel.value = true
}

const closeForm = () => {
  Object.assign(formData, {
    id: '',
    corpTagType: '',
    type: '',
    name: '',
    tagList: [],
  })
}

const getTypeName = (value: number) => {
  return typeList.value.find((item: any) => item.id === value)?.name
}

const getCorpTagTypeName = (value: number) => {
  return corpTagTypeList.value.find((item: any) => item.id === value)?.name
}

const deleteTag = (index: number) => {
  formData.tagList.splice(index, 1)
}

const addTag = () => {
  formData.tagList.push({ name: '' })
}

const gotoBatchTagPage = () => {
  use_Router.push({
    path: '/a/wecom/community/tag/batchTag/list',
    query: {
      mallID: mallID.value,
    },
  })
}
const gotoAutoTagPage = () => {
  use_Router.push({
    path: '/a/wecom/community/tag/autoTag/list',
    query: {
      mallID: mallID.value,
    },
  })
}

onMounted(() => {
  getData()
})
</script>

<style></style>

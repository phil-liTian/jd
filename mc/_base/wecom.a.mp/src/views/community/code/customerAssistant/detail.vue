<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <h3>基础配置：</h3>

          <el-form-item label="链接名称：" prop="linkName">
            <el-input
              class="wd-515"
              maxlength="15"
              show-word-limit
              v-model.trim="formData.linkName"
              clearable
              placeholder="参数不对外展示，仅用于内部区分链接名称"
            />
          </el-form-item>

          <el-form-item class="el-form-item--custom" label="客户联系人：" prop="corpUserIds">
            <el-select class="wd-515" v-model="formData.corpUserIds" clearable multiple filterable placeholder="请选择">
              <el-option v-for="item in optionsUser" :key="item.qywxUserId" :label="item.name" :value="item.qywxUserId" />
            </el-select>
          </el-form-item>

          <el-form-item label="企微联系人标签：" prop="contactTagIds">
            <el-cascader v-model="contactTagsValue" class="wd-515" :options="optionsContactTags" :props="props" filterable clearable :show-all-levels="false" />
          </el-form-item>

          <el-form-item class="el-form-item--custom" label="客户自动添加标签：" prop="customerTagIds">
            <el-cascader
              v-model="customerTagsValue"
              class="wd-515"
              :options="optionsCustomerTags"
              :props="props"
              filterable
              clearable
              :show-all-levels="false"
            />
            <div class="el-form-item--help">注：用户添加后将自动打上标签</div>
          </el-form-item>

          <el-form-item class="el-form-item--custom" label="欢迎语选择：" prop="welComeId">
            <div>
              <el-button type="primary" plain @click="selectWelComeId" :icon="Plus">配置欢迎语</el-button>
            </div>
            <el-table v-if="tableData.data?.length" :data="tableData.data" ref="multipleTable" stripe style="width: 80%; margin-top: 20px">
              <el-table-column label="欢迎语ID" width="100" prop="id"></el-table-column>
              <el-table-column label="欢迎语名称" min-width="180" prop="name"></el-table-column>
              <el-table-column label="附件类型" min-width="180" prop="msgTypeText"></el-table-column>
              <el-table-column label="欢迎语分类" width="180">
                <template v-slot="scope">
                  <span v-if="scope.row.welcomeClassifyName">
                    {{ scope.row.welcomeClassifyName }}
                  </span>
                  <span v-else>
                    {{ getWelcomeClassifyName(scope.row.welcomeClassifyId) }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column fixed="right" label="操作" width="120">
                <template v-slot="scope">
                  <el-button link type="primary" size="small" @click="deleteData(scope.row.id)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
            <div class="el-form-item--help">注：用户添加后将自动发送欢迎语</div>
          </el-form-item>

          <h3>添加规则：</h3>

          <el-form-item class="el-form-item--custom" label="好友验证：" prop="">
            <div>
              <el-switch v-model="formData.needVerify"></el-switch>
              <div class="el-form-item--help">注：开启后用户添加联系人需提交验证信息，未开启状态添加好友自动通过</div>
            </div>
          </el-form-item>

          <el-form-item label="添加渠道：" prop="joinChannels">
            <el-checkbox-group v-model="formData.joinChannels">
              <el-checkbox :label="item.id" v-for="(item, index) in optionsChannels" :key="index">{{ item.name }}</el-checkbox>
            </el-checkbox-group>
          </el-form-item>

          <el-form-item>
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">完成</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>

  <el-dialog v-model="showModel" title="欢迎语选择" width="1200px">
    <welcome-select ref="welcomeSelectRef"></welcome-select>
    <template #footer>
      <span class="dialog-footer">
        <el-button size="default" type="default" @click="showModel = false">取消</el-button>
        <el-button type="primary" @click="saveWelcomeIdData">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, nextTick, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import WelcomeSelect from '@/components/WelcomeSelect/index.vue'
import type { FormInstance, FormRules } from 'element-plus'
import { getBasicDataApi } from '@/api/wecom/service'
import { getCorpTagListApi, getConcatDownListApi, addCustomerAcquisitionApi, getCustomerAcquisitionDetailApi } from '@/api/wecom/community'
import { getWelcomeConfigApi, getDownLoadWelcomeClassifyListApi } from '@/api/wecom/welcome'

const props: any = {
  expandTrigger: 'hover',
  multiple: true,
}

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const id = ref(route.query.id || 0)
const formDataRef = ref<FormInstance>()
const welcomeSelectRef = ref<InstanceType<typeof WelcomeSelect> | null>(null)
const isSubmit = ref(false)

// 加群渠道
const optionsChannels: any = reactive([])
// 客户联系人
const optionsUser: any = reactive([])
// 客户自动添加标签1
const optionsCustomerTags: any = reactive([])
// 企微联系人标签2
const optionsContactTags: any = reactive([])
const optionsWelcomeClassify: any = reactive([])
const msgTypeList = [
  {
    id: 1,
    name: '图片',
  },
  {
    id: 2,
    name: '视频',
  },
  {
    id: 3,
    name: '文件',
  },
  {
    id: 4,
    name: '图文消息',
  },
  {
    id: 5,
    name: '小程序消息',
  },
]

const showModel = ref(false)

const formData = reactive({
  mallId: mallID.value,
  linkName: '',
  corpUserIds: [],
  contactTagIds: [],
  customerTagIds: [],
  needVerify: false,
  joinChannels: [],
  welComeId: '',
})

const tableData = reactive({
  data: [],
})

const formDataRules = reactive<FormRules>({
  linkName: [{ required: true, message: '请输入链接名称', trigger: 'blur' }],
  corpUserIds: [{ type: 'array', required: true, message: '请选择客户联系人', trigger: 'change' }],
  joinChannels: [{ type: 'array', required: true, message: '请选择添加渠道', trigger: 'change' }],
})

const customerTagsValue = computed({
  get() {
    let value: any = []
    if (formData.customerTagIds) {
      formData.customerTagIds.forEach((item: any) => {
        optionsCustomerTags.forEach((item2: any) => {
          if (item2.children.some((item3: any) => item3.value === item)) {
            value.push([item2.value, item])
          }
        })
      })
    }
    return value
  },
  set(value: any) {
    if (value?.length) {
      formData.customerTagIds = value.map((item: any) => item[1])
    } else {
      formData.customerTagIds = []
    }
  },
})

const contactTagsValue = computed({
  get() {
    let value: any = []
    if (formData.contactTagIds) {
      formData.contactTagIds.forEach((item: any) => {
        optionsContactTags.forEach((item2: any) => {
          if (item2.children.some((item3: any) => item3.value === item)) {
            value.push([item2.value, item])
          }
        })
      })
    }
    return value
  },
  set(value: any) {
    if (value?.length) {
      formData.contactTagIds = value.map((item: any) => item[1])
    } else {
      formData.contactTagIds = []
    }
  },
})

// 获取标签下拉列表
const getCorpTagListData = async (type: number) => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type,
    corpTagType: [1, 2, 3],
  })
  if (res.bizCode === 1) {
    const tagList = res.data || []

    if (type == 1) {
      const result = tagList
        .filter((item: any) => item.tagList?.length)
        .map((item: any) => {
          return {
            value: item.weiXinGroupId,
            label: item.name,
            children: item.tagList.map((item: any) => {
              return {
                value: item.weiXinId,
                label: item.name,
              }
            }),
          }
        })
      // 标记用户标签
      Object.assign(optionsCustomerTags, result)
    } else if (type === 2) {
      const result = tagList
        .filter((item: any) => item.tagList?.length)
        .map((item: any) => {
          return {
            value: item.id,
            label: item.name,
            children: item.tagList.map((item: any) => {
              return {
                value: item.id,
                label: item.name,
              }
            }),
          }
        })
      // 标记联系人标签
      Object.assign(optionsContactTags, result)
    }
  }
}

const getChannelsData = async () => {
  const res: any = await getBasicDataApi({
    code: 33,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: +item.code,
        name: item.desc,
      }
    })
    Object.assign(optionsChannels, result)
  }
}

const goBack = () => {
  use_Router.go(-1)
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  const res: any = await addCustomerAcquisitionApi({
    ...formData,
  })

  if (res.bizCode === 1) {
    ElMessage({
      message: '提交成功',
      type: 'success',
    })

    // 返回列表
    use_Router.go(-1)
  }

  isSubmit.value = false
}

const getWelcomeClassifyData = async () => {
  const res: any = await getDownLoadWelcomeClassifyListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsWelcomeClassify, data)
  }
}

const getWelcomeClassifyName = (id: any) => {
  const target = optionsWelcomeClassify.find((item: any) => item.id == id)
  return target ? target.name : ''
}

const deleteData = (id: any) => {
  const index = tableData.data.findIndex((item: any) => item.id === id)
  tableData.data.splice(index, 1)
  formData.welComeId = ''
}

const getWelcomeTableData = async (id: any) => {
  const res: any = await getWelcomeConfigApi({
    id,
  })
  if (res.bizCode === 1) {
    const result = res.data ? [res.data] : []
    result.forEach((item: any) => {
      const msgTypeTextArr: any = []
      if (item.attachments) {
        let msgTypeGroup = item.attachments.map((item: any) => item.msgType)
        msgTypeGroup.forEach((item: any) => {
          let target = msgTypeList.find((item2: any) => item2.id === item)
          if (target) {
            msgTypeTextArr.push(target.name)
          }
        })
      }
      item.msgTypeText = msgTypeTextArr.join(';')
    })
    Object.assign(tableData, {
      data: result,
    })
  }
}

const selectWelComeId = async () => {
  showModel.value = true
  await nextTick()
  welcomeSelectRef.value?.setData(formData.welComeId)
}

const saveWelcomeIdData = () => {
  const welComeId = welcomeSelectRef.value?.getData()
  if (welComeId) {
    formData.welComeId = welComeId
    showModel.value = false
    getWelcomeTableData(welComeId)
  } else {
    ElMessage({
      message: '请选择欢迎语',
      type: 'error',
    })
  }
}

// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        qywxUserId: item.qywxUserId,
      }
    })
    Object.assign(optionsUser, result)
  }
}

const getData = async () => {
  const res: any = await getCustomerAcquisitionDetailApi({ id: id.value })
  if (res.bizCode === 1) {

    // 获取欢迎语
    if (res.data.welComeId) {
      getWelcomeTableData(res.data.welComeId)
    }

    Object.assign(formData, res.data || {})
  }
}

onMounted(() => {
  if (id.value) {
    getData()
  }
  getChannelsData()
  getCorpTagListData(1)
  getCorpTagListData(2)
  getWelcomeClassifyData()
  getConcatDownListData()
})
</script>

<style lang="scss" scoped></style>

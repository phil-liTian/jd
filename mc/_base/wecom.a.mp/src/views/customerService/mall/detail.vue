<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="form.formData" :rules="formDataRules" label-width="200px" size="large">
          <h4>客服信息：</h4>
          <!-- prop="kfAttribute" -->
          <el-form-item class="el-form-item--custom" label="客服属性：">
            <el-radio-group v-model="kfAttribute" @change="handleKfAttributeChange">
              <el-radio :label="item.id" v-for="(item, index) in optionsAttribute" :key="item.id" name="kfAttribute">{{ item.name }}</el-radio>
            </el-radio-group>
            <div class="el-form-item--help" v-if="kfAttribute == 1">需授权企微客服管理帐号、分配会话和收发消息等相关权限</div>
            <div class="el-form-item--help" v-if="kfAttribute == 2">需授权客服链接获取权限</div>
          </el-form-item>

          <template v-if="form.formData.kfAttribute">
            <el-form-item label="客服名称：" prop="name">
              <el-input class="wd-515" maxlength="15" show-word-limit v-model.trim="form.formData.name" clearable placeholder="对外展示客服名称" />
            </el-form-item>

            <el-form-item v-if="form.formData.kfAttribute == 1" class="el-form-item--custom" label="客服头像：" prop="headImg">
              <Upload
                :setting="{
                  fileList: fileList,
                  size: 128 / 1024,
                  accept: '.jpg,.png,.jpeg,.JPG,.JPEG',
                  fileType: 1,
                  listType: 'picture-card',
                  tip: '仅支持上传png/jpg图片，且不可超过128kb',
                  autoUpload: true,
                  limit: 1,
                }"
                @change="handleUploadImg($event, 'fileList')"
              ></Upload>
            </el-form-item>

            <el-form-item label="客服备注：" prop="remark">
              <el-input
                class="wd-515"
                maxlength="15"
                show-word-limit
                v-model.trim="form.formData.remark"
                clearable
                placeholder="不对外展示，仅用于内部区分客服"
              />
            </el-form-item>

            <el-form-item v-if="form.formData.kfAttribute == 3" label="企业微信企业id：" prop="corpId">
              <el-input class="wd-515" v-model.trim="form.formData.corpId" clearable placeholder="用于获取客服所在企业微信企业ID" />
            </el-form-item>

            <el-form-item v-if="form.formData.kfAttribute == 2 || form.formData.kfAttribute == 3" label="客服链接地址：" prop="kfUrl">
              <el-input class="wd-515" v-model.trim="form.formData.kfUrl" clearable placeholder="第三方企微的客服链接地址" />
            </el-form-item>

            <el-form-item label="客服类型：" prop="kfType">
              <el-radio-group v-model="form.formData.kfType">
                <el-radio :label="item.id" v-for="(item, index) in optionsType" :key="item.id" name="kfType">{{ item.name }}</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item v-if="form.formData.kfType == 2" label="所属商户：" prop="shopId">
              <el-select class="wd-515" v-model="form.formData.shopId" clearable filterable placeholder="请选择" @change="handleChangeShop">
                <el-option v-for="item in optionsShop" :key="item.shopId" :label="item.shopName" :value="item.shopId" />
              </el-select>
            </el-form-item>

            <el-form-item class="el-form-item--custom" label="应用场景：" prop="scene">
              <el-checkbox-group v-model="form.formData.scene">
                <el-checkbox :label="item.id" v-for="(item, index) in optionsScene" :key="item.id" name="scene">{{ item.name }}</el-checkbox>
              </el-checkbox-group>
              <div class="el-form-item--help">
                小程序环境需在小程序后台配置企微企业id，配置说明见<el-link
                  target="_blank"
                  href="https://work.weixin.qq.com/nl/act/p/a733314375294bdd"
                  type="primary"
                  >链接</el-link
                >
              </div>
            </el-form-item>

            <template v-if="form.formData.kfAttribute == 1">
              <h4>接待配置：</h4>
              <el-form-item label="接待员：" prop="receptionistIds">
                <el-select
                  class="wd-515"
                  v-model="form.formData.receptionistIds"
                  clearable
                  filterable
                  multiple
                  placeholder="请选择"
                  @change="handleChangeReception"
                >
                  <el-option v-for="item in optionsReception" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>

              <el-form-item class="el-form-item--custom" label="接待时间：" prop="receptionDateList">
                <div>
                  星期&nbsp;&nbsp;
                  <el-checkbox-group style="display: inline-block" v-model="form.formData.receptionDateList">
                    <el-checkbox label="1">一</el-checkbox>
                    <el-checkbox label="2">二</el-checkbox>
                    <el-checkbox label="3">三</el-checkbox>
                    <el-checkbox label="4">四</el-checkbox>
                    <el-checkbox label="5">五</el-checkbox>
                    <el-checkbox label="6">六</el-checkbox>
                    <el-checkbox label="7">日</el-checkbox>
                  </el-checkbox-group>
                </div>
              </el-form-item>

              <el-form-item class="el-form-item--custom" label="" prop="startTime">
                <div>
                  时段&nbsp;&nbsp;
                  <el-time-picker
                    class="wd-515"
                    v-model="startTimeAndEndTime"
                    format="HH:mm:ss"
                    value-format="HH:mm:ss"
                    range-separator="-"
                    placeholder="选择时间段"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    tyle="display: inline-block;"
                    is-range
                    clearable
                    editable
                    @change="handleTimeChange"
                  />
                </div>
              </el-form-item>

              <el-form-item class="el-form-item--custom" label="非工作状态回复：" prop="unWorkStatusReply">
                <el-input
                  type="textarea"
                  class="wd-515"
                  v-model.trim="form.formData.unWorkStatusReply"
                  maxlength="512"
                  show-word-limit
                  :rows="5"
                  clearable
                  placeholder="最多录入512汉字"
                />
                <div class="el-form-item--help">客服工作时间外消息回复</div>
              </el-form-item>
              <div style="margin-left: 200px; margin-top: -20px">
                <AddMenu name="unWorkStatusMenus" v-model="form.formData.unWorkStatusMenus"></AddMenu>
              </div>

              <el-form-item class="el-form-item--custom" label="欢迎语通知：" prop="welcomeReply">
                <el-input
                  type="textarea"
                  class="wd-515"
                  v-model.trim="form.formData.welcomeReply"
                  maxlength="512"
                  show-word-limit
                  :rows="5"
                  clearable
                  placeholder="最多录入512汉字"
                />
                <div class="el-form-item--help">客服工作时间外消息回复</div>
              </el-form-item>
              <div style="margin-left: 200px; margin-top: -20px">
                <AddMenu name="welcomeMenus" v-model="form.formData.welcomeMenus"></AddMenu>
              </div>

              <el-form-item label="自动结束聊天：" prop="autoEndMin">
                客户&nbsp;
                <el-input-number
                  style="width: 150px"
                  min="0"
                  controls-position="right"
                  v-model.number="form.formData.autoEndMin"
                  clearable
                />&nbsp;分钟未回复消息，自动结束聊天
              </el-form-item>

              <el-form-item class="el-form-item--custom" label="结束聊天提示语：" prop="endReply">
                <el-input
                  type="textarea"
                  class="wd-515"
                  v-model.trim="form.formData.endReply"
                  maxlength="512"
                  show-word-limit
                  :rows="5"
                  clearable
                  placeholder="最多录入512汉字"
                />
                <div class="el-form-item--help">客服工作时间外消息回复</div>
              </el-form-item>
              <div style="margin-left: 200px; margin-top: -20px">
                <AddMenu name="endMenus" v-model="form.formData.endMenus"></AddMenu>
              </div>

              <el-form-item class="el-form-item--custom" label="自动发送满意度评价：" prop="isAutoSendEvaluate">
                <el-switch v-model="form.formData.isAutoSendEvaluate" :active-value="1" :inactive-value="0"></el-switch>
                <el-input
                  type="textarea"
                  class="wd-515"
                  v-model.trim="form.formData.evaluateReply"
                  maxlength="512"
                  show-word-limit
                  :rows="5"
                  clearable
                  placeholder="最多录入512汉字"
                />
                <div class="el-form-item--help">客服手动结束聊天后，自动发送满意度评价</div>
              </el-form-item>
              <div style="margin-left: 200px; margin-top: -20px">
                <AddMenu name="evaluateMenus" v-model="form.formData.evaluateMenus"></AddMenu>
              </div>
            </template>
          </template>

          <el-form-item>
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">提交</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules, UploadUserFile } from 'element-plus'
import Upload from '@/components/Upload/index.vue'
import AddMenu from '../components/AddMenu/index.vue'
import { addKfApi, getKfConfigApi, updateKfConfigApi, getReceptionListApi, addKfImageApi, getShopDownListApi } from '@/api/wecom/customerService'
import { formatImgUrl } from '@/utils/index'

const route = useRoute()
const use_Router = useRouter()
const formDataRef = ref<FormInstance>()
const id = ref(route.query.id || 0)
const mallID = ref(route.query.mallID || 0)
const isSubmit = ref(false)
const optionsAttribute = reactive([
  // {
  //   id: 1,
  //   name: '猫酷企微客服',
  // },
  {
    id: 2,
    name: '项目企微客服',
  },
  {
    id: 3,
    name: '第三方企微客服',
  },
])
const optionsScene = reactive([
  {
    id: 1,
    name: '项目小程序客服',
  },
  {
    id: 2,
    name: '电商客服',
  },
])
const optionsType = reactive([
  {
    id: 1,
    name: '项目客服',
  },
  {
    id: 2,
    name: '商户客服',
  },
])

// 基础空数据
const baseData = {
  kfAttribute: '',
  name: '',
  headImg: '',
  mediaId: '',
  remark: '',
  receptionist: [],
  receptionistIds: [],
  scene: [],
  kfType: '',
  corpId: '',
  kfUrl: '',
  shopId: '',
  shopName: '',
  receptionDateList: [],
  startTime: '',
  endTime: '',
  unWorkStatusReply: '',
  unWorkStatusMenus: [],
  welcomeReply: '',
  welcomeMenus: [],
  endReply: '',
  endMenus: [],
  isAutoSendEvaluate: 0,
  evaluateReply: '',
  evaluateMenus: [],
  autoEndMin: 0,
}

const kfAttribute: any = ref('')

let data1 = {}
let data2 = {}
let data3 = {}

// 基础数据
let form: any = reactive({
  formData: _.cloneDeep(baseData),
})

let fileList = ref<UploadUserFile[]>([])
let optionsShop: any = reactive([])
let optionsReception: any = reactive([])
let startTimeAndEndTime = ref<[Date, Date]>([])

watch(
  () => form.formData,
  (value) => {
    if (value.kfAttribute === 1) {
      data1 = _.cloneDeep(value)
    } else if (value.kfAttribute === 2) {
      data2 = _.cloneDeep(value)
    } else if (value.kfAttribute === 3) {
      data3 = _.cloneDeep(value)
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

watch(
  () => form.formData.kfType,
  (value) => {
    if (value == 1) {
      form.formData.shopId = ""
      form.formData.shopName = ""
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const checkKfUrl = (rule: any, value: any, callback: any) => {
  if ((form.formData.kfAttribute == 2 || form.formData.kfAttribute == 3) && !value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const checkReceptionDateList = (rule: any, value: any, callback: any) => {
  if (form.formData.kfAttribute == 1 && !value.length) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const checkReceptionistIds = (rule: any, value: any, callback: any) => {
  if (form.formData.kfAttribute == 1 && !value.length) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const checkStartTime = (rule: any, value: any, callback: any) => {
  if (form.formData.kfAttribute == 1 && !value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const checkShop = (rule: any, value: any, callback: any) => {
  if (form.formData.kfType == 2 && !value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入客服名称', trigger: 'blur' }],
  headImg: [{ required: true, message: '请上传客服头像', trigger: 'change' }],
  remark: [{ required: true, message: '请输入客服备注', trigger: 'blur' }],
  scene: [{ type: 'array', required: true, message: '请选择应用场景', trigger: 'blur' }],
  kfType: [{ required: true, message: '请选择客服类型', trigger: 'blur' }],
  kfUrl: [{ required: true, message: '请输入客服链接地址', validator: checkKfUrl, trigger: 'blur' }],
  receptionistIds: [{ type: 'array', required: true, message: '请选择接待员', validator: checkReceptionistIds, trigger: 'change' }],
  receptionDateList: [{ type: 'array', required: true, message: '请选择接待时间', validator: checkReceptionDateList, trigger: 'change' }],
  startTime: [{ required: true, message: '请选择接待时间', validator: checkStartTime, trigger: 'change' }],
  shopId: [{ required: true, message: '请选择所属商户', validator: checkShop, trigger: 'change' }],
})

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const getReceptionList = async () => {
  const res: any = await getReceptionListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    Object.assign(optionsReception, res.data || [])
  }
}

const addKfImage = async (e: any) => {
  fileList.value = e
  form.formData.headImg = e[0].filePath
  const param = new FormData()
  param.append('mallId', mallID.value + '')
  param.append('file', e[0].file)
  const res: any = await addKfImageApi(param)
  if (res.bizCode) {
    form.formData.mediaId = res.data
  }
}

const getData = async () => {
  const res: any = await getKfConfigApi({
    id: id.value,
  })
  if (res.bizCode === 1 && res.data) {
    if (res.data.receptionist) {
      res.data.receptionistIds = res.data.receptionist.map((item: any) => item.id)
    } else {
      res.data.receptionist = []
      res.data.receptionistIds = []
    }
    fileList.value = [
      {
        name: '图片',
        url: formatImgUrl(res.data.headImg, 'undefined', 'undefined', 1, 50, '_raw'),
      },
    ]
    if (res.data.startTime && res.data.endTime) {
      startTimeAndEndTime.value = [res.data.startTime, res.data.endTime]
    }
    if (!res.data.kfAttribute) {
      // 默认选中第一个
      res.data.kfAttribute = optionsAttribute[0].id
    }
    kfAttribute.value = res.data.kfAttribute
    form.formData = res.data
  }
}

const getShopList = async () => {
  const res: any = await getShopDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    Object.assign(optionsShop, res.data || [])
  }
}

const handleUploadImg = (e: any, type: string) => {
  if (type === 'fileList') {
    if (e.length) {
      addKfImage(e)
    } else {
      fileList.value = []
      form.formData.headImg = ''
      form.formData.mediaId = ''
    }
  }
}
const goBack = () => {
  use_Router.go(-1)
}

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  let res: any = null
  if (id.value) {
    res = await updateKfConfigApi({
      mallId: mallID.value,
      ...form.formData,
    })
  } else {
    res = await addKfApi({
      mallId: mallID.value,
      ...form.formData,
    })
  }
  if (res?.bizCode === 1) {
    ElMessage({
      message: '提交成功',
      type: 'success',
    })

    // 返回列表
    use_Router.go(-1)
  }

  isSubmit.value = false
}

const handleChangeReception = (val: any) => {
  form.formData.receptionist = optionsReception.filter((item: any) => val.includes(item.id))
}

const handleChangeShop = (val: any) => {
  const item = optionsShop.find((item: any) => item.shopId === val)
  if (item) {
    form.formData.shopName = item.shopName
  }
}

const handleTimeChange = (val: any) => {
  if (startTimeAndEndTime.value.length) {
    form.formData.startTime = startTimeAndEndTime.value[0]
    form.formData.endTime = startTimeAndEndTime.value[1]
  } else {
    form.formData.startTime = ''
    form.formData.endTime = ''
  }
}

const handleKfAttributeChange = (val: any) => {
  if (val === 1) {
    form.formData = _.cloneDeep({ ...baseData, ...data1, kfAttribute: 1 })
  } else if (val === 2) {
    form.formData = _.cloneDeep({ ...baseData, ...data2, kfAttribute: 2 })
  } else if (val === 3) {
    form.formData = _.cloneDeep({ ...baseData, ...data3, kfAttribute: 3 })
  }
  formDataRef.value?.clearValidate()
}

onMounted(() => {
  getReceptionList()
  getShopList()
  if (id.value) {
    getData()
  } else {
    // 默认选中第一个
    kfAttribute.value = optionsAttribute[0].id
    form.formData.kfAttribute = optionsAttribute[0].id
  }
})
</script>

<style lang="scss" scoped></style>

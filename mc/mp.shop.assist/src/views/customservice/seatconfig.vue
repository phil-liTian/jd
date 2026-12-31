<!--坐席配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <!--基础配置-->
          <div>
            <h4 class="mgsearchtit">基础配置</h4>
            <el-form-item label="坐席名称：" prop="name">
              <el-input v-model.trim="formData.name" class="wd-515" placeholder="对外展示客服名称" maxlength="15" show-word-limit></el-input>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="坐席头像：" prop="headImg">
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
                v-model="formData.headImg"
              ></Upload>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="关联账号：" prop="receptionIds">
              <el-select class="wd-515" v-model="formData.receptionIds" style="max-width: 100%" clearable filterable placeholder="请选择">
                <el-option v-for="(item, index) in optionsReception" :key="item.id" :value="item.id" :label="item.displayName"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="坐席备注：" prop="memo">
              <el-input class="wd-515" v-model.trim="formData.memo" placeholder="不对外展示，仅用于内部区分客服" maxlength="15" show-word-limit clearable></el-input>
            </el-form-item>
            <el-form-item label="应用场景：" prop="scenetxt">
              <el-radio-group v-model="formData.scenetxt">
                <el-radio v-for="item in optionsChannels" :key="item.id" :label="item.id">{{ item.name }}</el-radio>
              </el-radio-group>
            </el-form-item>
          </div>

          <!--接待配置-->
          <div>
            <h4 class="mgsearchtit">接待配置</h4>
            <el-form-item label="接待时间：" prop="week" class="el-form-item--custom">
              <el-checkbox-group v-model="formData.week">
                <el-checkbox v-for="item in weekDates" :key="item.id" :label="item.id">{{ item.name }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item :rules="[{ required: true }]"
              >时段：<el-col :span="12"> <el-time-picker class="wd-120" format="HH:mm:ss" value-format="HH:mm:ss" v-model="timeS.time" is-range range-separator="-" start-placeholder="开始时间" end-placeholder="结束时间" /></el-col>
            </el-form-item>
            <el-form-item label="自动结束聊天：" prop="autoEndChatTime">
              <div class="linebar disflex">
                <div>客户</div>
                <el-input v-model="formData.autoEndChatTime" placeholder="多少"></el-input>
                <div>分钟未回复消息，自动结束聊天</div>
              </div>
            </el-form-item>
            <el-form-item label="单人最多同时接待：" prop="maxServiceCount">
              <div class="linebar disflex">
                <el-input v-model="formData.maxServiceCount" placeholder="多少"></el-input>
                <div>位客户</div>
              </div>
            </el-form-item>
            <el-form-item label="接待分流规则：" prop="serviceRule" >
              <el-radio-group v-model="formData.serviceRule">
                <el-radio v-for="item in serviceRules" :key="item.id" :label="item.id">{{ item.name }}</el-radio>
              </el-radio-group>
            </el-form-item>
          </div>

          <!--欢迎语配置-->
          <div>
            <h4 class="mgsearchtit">欢迎语配置</h4>
            <el-row :gutter="12">
              <el-col :span="24">
                <el-form-item label="欢迎语通知：" class="el-form-item--custom" prop="welcome">
                  <el-input type="textarea" class="wd-515" v-model.trim="formData.welcome" placeholder="用户接入客服后，发送欢迎语通知" :rows="6" maxlength="512" show-word-limit clearable :autosize="false"></el-input>
                  <div class="el-form-item--help">用户接入客服后，发送欢迎语通知</div>
                </el-form-item>
              </el-col>
            </el-row>
          </div>

          <!--结束语配置-->
          <div>
            <h4 class="mgsearchtit">结束语配置</h4>
            <el-form-item label="结束语通知：" class="el-form-item--custom" prop="conclusion">
              <el-input type="textarea" class="wd-515" v-model.trim="formData.conclusion" placeholder="客服停止通话时，发送结束语" :rows="6" maxlength="512" show-word-limit clearable :autosize="false"></el-input>
              <div class="el-form-item--help">客服停止通话时，发送结束语</div>
            </el-form-item>
          </div>

          <!--提交-->
          <el-form-item>
            <el-button type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">提交</el-button>
            <el-button type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import type { FormInstance, FormRules, UploadUserFile } from 'element-plus'
import Upload from '@/components/Upload/index.vue'
import { dayjs } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { useDebounce } from '@/utils/common'
import { formatImgUrl } from '@/utils/index'
const use_Router = useRouter()
const formDataRef = ref<FormInstance>()
const route = useRoute()
const optionsReception = ref([])
const mallID = ref(route.query.mallID || '0')
let fileList = ref<UploadUserFile[]>([])
// 设置默认日期
const d1 = dayjs(new Date()).format('YYYY-MM-DD HH:mm:ss')
const d2 = dayjs(dayjs().add(1, 'hour')).format('YYYY-MM-DD HH:mm:ss')
const t1 = dayjs(new Date()).format('HH:mm:ss')
const t2 = dayjs(dayjs().add(1, 'hour')).format('HH:mm:ss')
//开始结束日期时间
let timeS = ref({
  createTimeValue: [d1, d2],
  time: [t1, t2],
})

const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入坐席名称', trigger: 'blur' }],
  headImg: [{ required: true, message: '请上传坐席头像', trigger: ['change', 'blur'] }],
  receptionIds: [{ required: true, message: '请选择关联账号', trigger: 'change'}],
  memo: [{ required: true, message: '请输入备注说明', trigger: 'blur' }],
  scene: [{ required: true, message: '请选择应用场景', trigger: 'change' }],
  week: [{ required: true, message: '请选择接待时间', trigger: 'blur' }],
  autoEndChatTime: [{ required: true, message: '请输入自动结束聊天时间', trigger: 'blur' }],
  maxServiceCount: [{ required: true, message: '请输入单人最多同时接待人数', trigger: 'blur' }],
  serviceRule:[{ required: true, message: '请选择接待分流规则', trigger: 'change' }],
  welcome: [{ required: true, message: '请输入欢迎语通知', trigger: 'blur' }],
  conclusion: [{ required: true, message: '请输入结束语配置', trigger: 'blur' }],
})
const seatid = ref(route.query.id || '')
const formdetail = ref({})
const formData = ref({
  name: '',
  week: [],
  scene: '',
  headImg: '',
  receptionIds: '',
  memo:'',
  autoEndChatTime:'',
  maxServiceCount:'',
  serviceRule: '',
  welcome: '',
  conclusion: '',
  scenetxt:'',
})
const serviceRules = [
  { name: '轮流接待', id: 1 },
  { name: '空闲接待', id: 2 },
]
const weekDates = [
  { name: '星期一', id: 1 },
  { name: '星期二', id: 2 },
  { name: '星期三', id: 3 },
  { name: '星期四', id: 4 },
  { name: '星期五', id: 5 },
  { name: '星期六', id: 6 },
  { name: '星期日', id: 7 },
]
const optionsChannels = [
  { name: '消费助手', id: 1 },
  { name: '客服助理', id: 2 },
]
const isSubmit = ref(false)

onMounted(() => {
  if (seatid.value) {
    getKfAccount()
  }else{
    getUserListByMid()
  }
})

//获取坐席详情
const getKfAccount = async () => {
  const res: any = await getKfAccountApi({
    id: seatid.value,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data : {}
    if(result.startTime && result.endTime){
      timeS.value.time = [result.startTime,result.endTime]
    }
    formdetail.value = result
    fileList.value = [
      {
        name: '图片',
        url: formatImgUrl(result.headImg, 100, 100),
      },
    ]
    formData.value.headImgbase = result.headImg
    formData.value.scenetxt = result.scene[0]
    Object.assign(formData.value, result)
    getUserListByMid()
  }
}

//获取关联账号/接待员
const getUserListByMid = async () => {
  const res: any = await getUserListByMidApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data : []
    if(formdetail.value.mpUserId){
      formData.value.receptionIds = formdetail.value.mpUserId
    }
    optionsReception.value = result
  }
}

// 上传图片
const handleUploadImg = (e: any, type: string) => {
  if (e.length) {
    fileList.value = e
    formData.value.headImg = e[0].url
    formData.value.headImgbase = e[0].filePath
    formDataRules.headImg =  e[0].url
  } else {
    fileList.value = []
    formData.value.headImg = ''
  }
}

//提交
const submitForm = useDebounce(async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
})

const submitFormData = async () => {
  let stime = `${timeS.value.time[0].substr(0, 2)}:${timeS.value.time[0].substr(3, 2)}:${timeS.value.time[0].substr(6, 2)}`
  let etime = `${timeS.value.time[1].substr(0, 2)}:${timeS.value.time[1].substr(3, 2)}:${timeS.value.time[1].substr(6, 2)}`

  formData.value.mpUserId = formData.value.receptionIds
  let filterarr = optionsReception.value.filter((item)=>{
    return item.id == formData.value.mpUserId
  })
  formData.value.mpUserName = filterarr[0].name

  const res: any = await addOrUpdateKfAccountApi({
    ...formData.value,
    headImg : formData.value.headImgbase,
    startTime: stime,
    endTime: etime,
    scene:[formData.value.scenetxt],
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '操作成功',
      type: 'success',
    })
    // 返回列表
    goBack()
  } else {
    ElMessage({
      message: res?.msg,
      type: 'error',
    })
  }
}

const goBack = () => {
  use_Router.go(-1)
}
</script>
<style lang="scss" scoped>
.mgsearchtit {
  margin-left: 40px;
}
.marrlh {
  margin-right: 10px;
}
.disflex {
  display: flex;
  align-items: center;
}
.linebar div {
  white-space: nowrap;
  margin-right: 10px;
}
</style>

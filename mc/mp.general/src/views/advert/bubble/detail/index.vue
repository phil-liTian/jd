<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <el-form-item label="商场：" prop="mallID">
            <el-select class="wd-515" placeholder="请选择" v-model="formData.mallID" @change="handleMallChange" filterable clearable :disabled="id != 0">
              <el-option v-for="(item, index) in optionsMall" :key="item.id" :label="item.name2" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="停车场：" prop="parkID">
            <el-select class="wd-515" placeholder="请选择" v-model="formData.parkID" @change="handleParkChange" filterable clearable :disabled="id != 0">
              <el-option v-for="(item, index) in optionsPark" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="配置备注：" prop="remark">
            <div>
              <el-input class="wd-515" maxlength="30" show-word-limit v-model.trim="formData.remark" clearable placeholder="请输入" />
              <div class="el-form-item--help">配置备注,不会在用户端展示</div>
            </div>
          </el-form-item>
          <el-form-item label="图片上传：" prop="pic">
            <div>
              <div class="upload-box-item">
                <div class="cropper-bg">
                  <mc-Upload
                    :setting="{
                      fileList,
                      size: 4,
                      accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
                      fileType: 1,
                      listType: 'picture-card',
                      tip: '仅支持上传GIF/png/jpg /jpeg 格式图片， 图片像素建议' + cropperSetting.width + '*' + cropperSetting.height + '像素\n注意: 不建议图片质量过高可能在网络较差时加载加载延迟',
                      autoUpload: true,
                      limit: 1,
                      isSquare: true,
                    }"
                    @change="handleUploadImg($event, index)"
                  ></mc-Upload>
                </div>
              </div>
            </div>
          </el-form-item>
          <el-form-item label="展开文案：" prop="title">
            <div>
              <el-input class="wd-515" maxlength="12" show-word-limit v-model.trim="formData.title" clearable placeholder="请输入" />
              <div class="el-form-item--help">
                展开横幅将在图片加载完成1秒后向左展开，展开完成后持续显示4秒，过后将自动收起。 <br />
                建议不超过10个汉字，如图片部分边缘为透明可增加到12个汉字
              </div>
            </div>
          </el-form-item>
          <el-form-item label="" prop="">
            <template #label>
              <span>
                跳转
                <el-tooltip effect="dark" content="跳转渠道与配置字段按需填写">
                  <el-icon>
                    <QuestionFilled />
                  </el-icon>
                </el-tooltip>
              </span>
              ：
            </template>
            <div>
              <el-tabs v-model="activeName" @tab-click="handleClick">
                <template v-for="(item, index) in formData.adinfoItemList" :key="index">
                  <el-tab-pane v-if="item.jumpType == 0" label="非小程序" :name="0" style="padding-bottom: 20px">
                    <el-form-item label="地址：" :prop="'adinfoItemList.' + index + '.link'" label-width="80px">
                      <el-input class="wd-515" v-model="item.link" clearable placeholder="请输入https格式跳转地址"> </el-input>
                    </el-form-item>
                  </el-tab-pane>
                  <el-tab-pane v-if="item.jumpType == 1" label="第三方微信小程序" :name="1" style="padding-bottom: 20px">
                    <el-form-item label="跳转目标小程序appid：" :prop="'adinfoItemList.' + index + '.appId'" label-width="250px">
                      <el-input class="wd-515" v-model="item.appId" clearable placeholder="请输入" />
                    </el-form-item>
                    <el-form-item style="margin-top: 20px" label="跳转目标小程序path / 猫酷页面地址：" :prop="'adinfoItemList.' + index + '.path'" label-width="250px">
                      <el-input class="wd-515" v-model="item.path" clearable placeholder="请输入" />
                    </el-form-item>
                    <el-form-item style="margin-top: 20px" label="跳转目标小程序extraData：" :prop="'adinfoItemList.' + index + '.extraData'" label-width="250px">
                      <div>
                        <el-input class="wd-515" v-model="item.extraData" clearable placeholder="请输入" />
                        <!-- <div class="el-form-item--help">微信小程序版本需xxxxx及以上</div> -->
                      </div>
                    </el-form-item>
                  </el-tab-pane>
                  <el-tab-pane v-if="item.jumpType == 2" label="第三方支付宝小程序" :name="2" style="padding-bottom: 20px">
                    <el-form-item label="跳转目标小程序appid：" :prop="'adinfoItemList.' + index + '.appId'" label-width="250px">
                      <el-input class="wd-515" v-model="item.appId" clearable placeholder="请输入" />
                    </el-form-item>
                    <el-form-item style="margin-top: 20px" label="跳转目标小程序path / 猫酷页面地址：" :prop="'adinfoItemList.' + index + '.path'" label-width="250px">
                      <el-input class="wd-515" v-model="item.path" clearable placeholder="请输入" />
                    </el-form-item>
                    <el-form-item style="margin-top: 20px" label="跳转目标小程序query：" :prop="'adinfoItemList.' + index + '.query'" label-width="250px">
                      <el-input class="wd-515" v-model="item.query" clearable placeholder="请输入" />
                    </el-form-item>
                    <el-form-item style="margin-top: 20px" label="跳转目标小程序extraData：" :prop="'adinfoItemList.' + index + '.extraData'" label-width="250px">
                      <div>
                        <el-input class="wd-515" v-model="item.extraData" clearable placeholder="请输入" />
                        <!-- <div class="el-form-item--help">支付宝小程序版本需xxxxx及以上</div> -->
                      </div>
                    </el-form-item>
                  </el-tab-pane>
                </template>
              </el-tabs>
            </div>
          </el-form-item>

          <el-form-item>
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">保存</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { QuestionFilled } from '@element-plus/icons-vue'
import type { FormInstance, FormRules, TabsPaneContext } from 'element-plus'
import { getByIDApi, createOrEditApi, getMallListApi, getParkListByMallIdApi } from '@/api/advert'
import mcUpload from '@/components/mcUpload/index.vue'

const route = useRoute()
const use_Router = useRouter()
const id = ref(route.query.id || 0)
const formDataRef = ref<FormInstance>()
const isSubmit = ref(false)
const activeName = ref(0)
const fileList: any = ref([])

const formData = reactive({
  adinfoItemList: [
    {
      appId: '',
      extraData: '',
      jumpType: 0, // 非小程序
      link: '',
      path: '',
      query: '',
    },
    {
      appId: '',
      extraData: '',
      jumpType: 1, // 第三方微信小程序
      link: '',
      path: '',
      query: '',
    },
    {
      appId: '',
      extraData: '',
      jumpType: 2, // 第三方支付宝小程序
      link: '',
      path: '',
      query: '',
    },
  ],
  mallID: '',
  mallName: '',
  parkID: '',
  parkName: '',
  pic: '',
  remark: '',
  title: '',
})

const optionsMall = reactive([])
const optionsPark = ref([])

// 图片配置
const cropperSetting = reactive({
  width: 136,
  height: 136,
})

const formDataRules = reactive<FormRules>({
  mallID: [{ required: true, message: '请选择商场', trigger: 'change' }],
  parkID: [{ required: true, message: '请选择停车场', trigger: 'change' }],
  pic: [{ required: true, message: '请上传图片', trigger: 'change' }],
  remark: [{ required: true, message: '请输入配置备注', trigger: 'blur' }],
  title: [{ required: true, message: '请输入展开文案', trigger: 'blur' }],
})

const handleClick = (tab: TabsPaneContext, event: Event) => {
  console.log(tab, event)
}

const goBack = () => {
  use_Router.go(-1)
}

const handleUploadImg = (e: any) => {
  if (e?.length) {
    formData.pic = e[0].filePath
    fileList.value = [
      {
        name: '图片',
        url: formatImgUrl(e[0].filePath, 137, 137),
      },
    ]
  } else {
    formData.pic = ''
    fileList.value = []
  }

  // 校验图片
  formDataRef.value?.validateField('pic')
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
  if (formData.adinfoItemList[0].link && !formData.adinfoItemList[0].link.startsWith('https')) {
    ElMessage({
      message: '非小程序环境跳转地址，需以https开头',
      type: 'success',
    })
    return
  }
  isSubmit.value = true
  const res: any = await createOrEditApi({
    ...formData,
  })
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

const getData = async () => {
  const res: any = await getByIDApi({ id: id.value })
  if (res?.bizCode === 1 && res.data) {
    const { id, adinfoItemList, mallID, mallName, parkID, parkName, pic, remark, title } = res.data
    const result = {
      id,
      adinfoItemList,
      mallID,
      mallName,
      parkID,
      parkName,
      pic,
      remark,
      title,
    }
    fileList.value = [
      {
        name: '图片',
        url: formatImgUrl(pic, 137, 137),
      },
    ]
    Object.assign(formData, result)
    getMallData()
    getParkData()
  }
}

const getMallData = async () => {
  const res: any = await getMallListApi({})
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item) => {
      return {
        id: item.id,
        name: item.name,
        name2: `${item.name}[${item.id}]`,
      }
    })
    Object.assign(optionsMall, result)
  }
}

const getParkData = async () => {
  const res: any = await getParkListByMallIdApi({
    mallID: formData.mallID,
  })
  if (res?.bizCode === 1 && res.data) {
    const result = res.data.map((item) => {
      return {
        id: item.ID,
        name: item.ParkName,
      }
    })
    optionsPark.value = result
  } else {
    optionsPark.value = []
  }
}

const handleMallChange = (value: any) => {
  // 重置park信息
  formData.parkID = ''
  formData.parkName = ''
  if (value) {
    formData.mallName = optionsMall.find((item) => item.id === value)?.name || ''
    getParkData()
  } else {
    formData.mallName = ''
    optionsPark.value = []
  }
}

const handleParkChange = (value: any) => {
  formData.parkName = optionsPark.value.find((item) => item.id === value)?.name || ''
}

onMounted(() => {
  if (id.value) {
    getData()
  } else {
    getMallData()
  }
})
</script>

<style lang="scss" scoped></style>

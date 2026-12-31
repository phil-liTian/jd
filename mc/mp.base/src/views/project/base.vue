<template>
  <div class="mg-con-box wd-1000">
    <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules">
      <!-- <el-form-item label="使用环境：" prop="env" v-if="false">
        <el-radio-group v-model="form.env" disabled>
          <el-radio :label="1">正式</el-radio>
          <el-radio :label="2">测试</el-radio>
        </el-radio-group>
      </el-form-item> -->
      <el-form-item label="创建人姓名：" prop="applicantName">
        <el-input v-model="form.applicantName" maxlength="30" show-word-limit placeholder="请输入创建人姓名" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="项目名称：" prop="pjName">
        <el-input v-model="form.pjName" placeholder="请输入项目名称" maxlength="500" clearable class="wd-400"></el-input>
        <el-popover placement="top-start" width="500px" trigger="hover">
          <div>
            <p>命名规则：</p>
            <p>1）正式项目名称应为项目对外展示的名称，如项目公众号、小程序等平台的名称命名</p>
            <p>2）正式项目名称中不可有带有标注性质的文字内容，如“正式”、“线上项目”等</p>
            <p class="mg-b-20">3）测试项目可通过“项目名称（测试）”的方法标注</p>
            <p>示例：</p>
            <p>正式项目：XX购物中心</p>
            <p>测试项目：XX购物中心（测试）</p>
          </div>
          <template #reference>
            <el-icon class="el-icon-question mg-l-10"><QuestionFilled /></el-icon>
          </template>
        </el-popover>
      </el-form-item>
      <el-form-item label="英文姓名：">
        <el-input v-model="form.pjNameEn" placeholder="请输入英文名" maxlength="100" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="项目介绍：">
        <div class="wd-700 live-snippet2">
          <mc-editor v-model="form.pjDesc" :init="{ images_upload_url: uploadurl }"></mc-editor>
        </div>
      </el-form-item>
      <el-form-item label="第三方项目ID：">
        <div class="third-party-project-container">
          <div v-if="thirdPartyProjectTags.length > 0" class="tag-container mg-b-10">
            <el-tag v-for="(tag, index) in thirdPartyProjectTags" :key="index" closable @close="removeTag(index)" class="mg-r-10 mg-b-5">
              {{ tag }}
            </el-tag>
          </div>
          <el-input
            v-model="thirdPartyProjectInput"
            placeholder="输入第三方项目ID后按 Entel 键"
            clearable
            class="wd-400 tag-input"
            @keyup.enter="addTag"
          ></el-input>
        </div>
      </el-form-item>
      <el-form-item label="项目省份：">
        <el-select v-model="form.projectProvince" placeholder="请选择项目省份" clearable class="wd-400" @change="handleProvinceChange">
          <el-option v-for="item in region.provinceList" :key="item.id" :label="item.name" :value="item.name"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="项目城市：">
        <el-select v-model="form.projectCity" placeholder="请选择项目城市" clearable class="wd-400" :disabled="!form.projectProvince">
          <el-option v-for="item in region.cityList" :key="item.id" :label="item.name" :value="item.name"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="项目地址：">
        <el-input v-model="form.projectAddress" placeholder="请输入项目地址" maxlength="200" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="项目业态：" prop="projectBusinessType">
        <el-select v-model="form.projectBusinessType" placeholder="请选择项目业态" clearable class="wd-400">
          <el-option v-for="item in businessTypeOptions" :key="item.id" :label="item.label" :value="item.id"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="关联 Mall ID：">
        <el-input v-model="form.mallID" :disabled="form.id" placeholder="请输入 Mall ID" maxlength="25" clearable class="wd-400"></el-input>
        <p style="color: #244159">关联Mall ID仅适用于业务数据来源于客户协同平台的应用，保存后修改可能影响数据统计，请谨慎操作！</p>
      </el-form-item>
      <el-form-item class="mg-t-30">
        <el-button type="primary" @click="saveHandle">保存</el-button>
        <el-button plain @click="router.go(-1)">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, toRefs, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import { Location, QuestionFilled } from '@element-plus/icons-vue'
import { mcCropper } from 'mc_cropper_v3'
import { mcEditor } from 'mc_editor_v3'
import ClassicEditor from '@/components/InEditor/core/ckeditor'
import MyUploadAdapter from '@/components/InEditor/core/uploadadapter'

import _ from 'lodash'
import { getBaseData, getRegions, getOrganizeAll, getProject, updateProject, getInternationalMobile } from '@/api/project'
import { mSysfunction } from '@/utils/common'
import { useBusinessType } from '@/utils/businessType'
import { parseFilePath, editorconfig } from '@/utils/index'

interface RegionItem {
  id: number
  name: string
  parentId?: number
}

interface tarray {
  [index: number]: number
}
export default defineComponent({
  components: {
    QuestionFilled,
    mcCropper,
    mcEditor,
  },
  setup() {
    const store = useStore()
    const route = useRoute()
    const router = useRouter()
    const { businessTypeOptions, loadBusinessType } = useBusinessType()
    let uploadurl = process.env.VUE_APP_upload
    let activityid = route.query.id || ''
    let edit = route.query.isedit || 2
    let pageTitle = activityid ? '编辑项目' : '新增项目'
    let isEdit: boolean = edit == 1 ? true : false

    let mapsrc = computed(() => `${process.env.VUE_APP_mapsrc}`)
    let iframewindowMap = ref(null)
    const editor = ClassicEditor
    let refEditor = null

    let basedetail = reactive({
      form: {
        env: 1,
        applicantName: '',
        pjName: '',
        pjNameEn: '',
        pjDesc: '',
        mallID: '',
        thirdPartyProjectIds: [] as string[],
        projectProvince: '',
        projectCity: '',
        projectAddress: '',
        projectBusinessType: null,
      },
    })

    // 第三方项目ID标签管理
    let thirdPartyProjectTags = ref<string[]>([])
    let thirdPartyProjectInput = ref('')

    // 添加标签
    const addTag = () => {
      const inputValue = thirdPartyProjectInput.value.trim()
      if (inputValue && !thirdPartyProjectTags.value.includes(inputValue)) {
        thirdPartyProjectTags.value.push(inputValue)
        thirdPartyProjectInput.value = ''
        // 更新form中的thirdPartyProjectIds
        basedetail.form.thirdPartyProjectIds = [...thirdPartyProjectTags.value]
      }
    }

    // 移除标签
    const removeTag = (index: number) => {
      thirdPartyProjectTags.value.splice(index, 1)
      // 更新form中的thirdPartyProjectIds
      basedetail.form.thirdPartyProjectIds = [...thirdPartyProjectTags.value]
    }

    // 从thirdPartyProjectIds初始化标签
    const initTagsFromIds = () => {
      if (basedetail.form.thirdPartyProjectIds && Array.isArray(basedetail.form.thirdPartyProjectIds)) {
        thirdPartyProjectTags.value = [...basedetail.form.thirdPartyProjectIds]
      } else {
        thirdPartyProjectTags.value = []
      }
    }

    let activityImg = ref('')

    let rules = reactive({
      // env: [{ required: true, message: '请选择使用环境', trigger: 'blur' }],
      applicantName: [{ required: true, message: '请填写创建人姓名', trigger: 'blur' }],
      pjName: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
      projectBusinessType: [{ required: true, message: '请选择项目业态', trigger: 'change' }],
    })

    let zoom = ref(15)
    let isShowMapDialog = ref(false)

    let closeHandle = () => {
      isShowMapDialog.value = false
    }

    let logooptions = reactive({
      //上传图片展示的样式
      uploadType: 'topBottom',
      //是否固定图片尺寸(固定图片尺寸后就会按比例裁剪，否则就自由裁剪)
      fixed: true,
      //说明
      maxSize: 4,
      content: '请上传 500PX*500PX，大小在 4MB 以内的图片。仅支持png/jpg/jpeg/gif格式。',
      // autoCrop: true,

      canMoveBox: true,
      autoCropWidth: 500,
      autoCropHeight: 500,
      initImgUrl: '',
    })
    let uploadlogkey = ref(Date.now())
    let uploadLogoHandle = (res: any) => {
      logooptions.initImgUrl = res.fullPath
      uploadlogkey.value = Date.now()
    }

    let prooptions = reactive({
      //上传图片展示的样式
      uploadType: 'topBottom',
      fixed: true,
      //是否固定图片尺寸(固定图片尺寸后就会按比例裁剪，否则就自由裁剪)
      //说明
      maxSize: 4,
      content: '请上传 750PX*450PX，大小在 4MB 以内的图片。仅支持png/jpg/jpeg/gif格式。',
      // autoCrop: true,
      fixedNumber: [750, 450],
      canMoveBox: true,
      autoCropWidth: 750,
      autoCropHeight: 450,
      initImgUrl: '',
    })

    let uploadImgHandle = (res: any) => {
      prooptions.initImgUrl = res.fullPath
      uploadimgkey.value = Date.now()
      //options = _.cloneDeep({ ...options })
      console.log(res, 'res')
    }
    let uploadimgkey = ref(Date.now())
    let region = reactive({
      provinceList: [] as RegionItem[],
      cityList: [] as RegionItem[],
      districtList: [],
      firstOptions: [],
      secOptions: [],
      groupList: [],
      mobileoptions: [],
    })

    // 处理省份变化-获取市级列表
    const handleProvinceChange = async (provinceName: string) => {
      basedetail.form.projectCity = ''
      region.cityList = []
      if (!provinceName) {
        return
      }
      // 获取省份ID
      const province = region.provinceList.find((item: RegionItem) => item.name === provinceName)
      if (!province) {
        return
      }
      try {
        let res: any = await getRegions({ parentId: province.id })
        let redData = res?.d?.d?.data
        if (redData) {
          region.cityList = redData || []
        }
      } catch (error) {
        console.error('获取城市列表失败:', error)
      }
    }

    // 获取省份列表
    const getProvinceList = async () => {
      try {
        let res: any = await getRegions({ parentId: '' })
        let redData = res?.d?.d?.data
        if (redData) {
          region.provinceList = redData || []
        }
      } catch (error) {
        console.error('获取省份列表失败:', error)
      }
    }

    const rform = ref(null)
    const saveHandle = () => {
      ;(rform as any).value.validate(async (rvalid: boolean) => {
        if (!rvalid) {
          return
        }

        let res: any = await updateProject(basedetail.form)
        if (res.m != 1) {
          return
        }

        let { bizCode, msg } = res?.d
        if (bizCode == 1) {
          ElMessage.success({
            message: '保存成功',
            type: 'success',
            duration: 1500,
            onClose: () => {
              router.push({
                name: 'ProjectList',
              })
            },
          })
        } else {
          ElMessage({
            message: msg,
            type: 'error',
            duration: 1500,
          })
        }
      })
    }

    //获取国际手机号
    // let getInternationalMobileHandle = async () => {
    //   let res: any = await getInternationalMobile()
    //   if (res.m == 1) {
    //     let data = res?.d?.data
    //     data = data.map((item: any) => {
    //       let { code, name } = item
    //       return { code, desc: `${code}(${name})` }
    //     })
    //     region.mobileoptions = data
    //   }
    // }

    //获取项目详情
    let getProjectHandle = async () => {
      let projectid = Number(route.query.projectId)
      if (!projectid) {
        return
      }

      let submitdata = { id: projectid }
      let res: any = await getProject(submitdata)
      if (res.m == 1) {
        let result = res.d.data || {}
        let { logo, photo } = result
        if (logo) {
          logooptions.initImgUrl = parseFilePath(logo).prev
        }
        if (photo) {
          prooptions.initImgUrl = parseFilePath(photo).prev
        }
        uploadlogkey.value = Date.now()

        uploadimgkey.value = Date.now()

        basedetail.form = { ...basedetail.form, ...result }

        // 初始化第三方项目ID标签
        initTagsFromIds()
      }
    }

    onMounted(async () => {
      // await getInternationalMobileHandle()
      await loadBusinessType()
      await getProvinceList()
      await getProjectHandle()
    })

    return {
      editor,
      router,
      rform,
      saveHandle,
      region,
      uploadimgkey,
      prooptions,
      uploadImgHandle,
      uploadlogkey,
      logooptions,
      uploadLogoHandle,
      zoom,
      isShowMapDialog,
      closeHandle,
      Location,
      activityid,
      uploadurl,
      isEdit,
      pageTitle,
      ...toRefs(basedetail),
      rules,
      activityImg,
      mSysfunction,
      mapsrc,
      iframewindowMap,
      businessTypeOptions,
      handleProvinceChange,
      // 第三方项目ID标签管理
      thirdPartyProjectTags,
      thirdPartyProjectInput,
      addTag,
      removeTag,
      initTagsFromIds,
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.isDelete-row) {
  display: none;
}
.tip-text {
  color: #606266;
}
.market-title {
  padding: 20px;
  font-size: 16px;
  color: #303133;
  line-height: 18px;
}
.project-logo-item {
  display: flex;
  .mccropper {
    width: 500px;
  }
}
:deep(.activity-uploader) {
  line-height: normal;
  .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    &:hover {
      border-color: #409eff;
    }
    .el-icon.avatar-uploader-icon {
      font-size: 28px;
      color: #8c939d;
      width: 150px;
      height: 150px;
      line-height: 150px;
      text-align: center;
    }
  }
  .el-upload__tip {
    color: #c8c9cc;
  }
  .avatar {
    width: 150px;
    height: 150px;
    display: block;
  }
}

// 第三方项目ID标签样式
.third-party-project-container {
  display: flex;
  flex-direction: column;
  gap: 10px;
  width: 100%;
}

.tag-container {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 0;
}

.tag-input {
  margin-top: 5px;
}

:deep(.el-tag) {
  margin-right: 0;
  margin-bottom: 0;
}
</style>

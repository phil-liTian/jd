<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="pageTitle" />
      <div class="mg-con-box wd-1000">
        <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules">
          <!-- <el-form-item label="使用环境：" prop="env">
            <el-radio-group v-model="form.env">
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
          <el-form-item label="英文名：">
            <el-input v-model="form.pjNameEn" placeholder="请输入英文名" maxlength="100" clearable class="wd-400"></el-input>
          </el-form-item>
          <el-form-item label="项目介绍：">
            <mc-editor v-model="form.pjDesc" :init="{ images_upload_url: uploadurl }"></mc-editor>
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
            <el-input v-model="form.mallID" placeholder="请输入 Mall ID" maxlength="25" clearable class="wd-400"></el-input>
            <p style="color: #244159">关联Mall ID仅适用于业务数据来源于客户协同平台的应用，保存后修改可能影响数据统计，请谨慎操作！</p>
          </el-form-item>
          <el-form-item class="mg-t-30">
            <el-button type="primary" @click="saveHandle">保存</el-button>
            <el-button plain @click="router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
  <el-dialog title="地图" v-model="isShowMapDialog" width="60%" @close="closeHandle" :show-close="false">
    <iframe v-if="isShowMapDialog" :src="mapsrc" ref="iframewindowMap" style="width: 100%; height: 552px; border: 0 none" @load="loadMapHandle"></iframe>

    <template #footer class="dialog-footer">
      <el-button @click="closeHandle">取消</el-button>
      <el-button type="primary" @click="confirmMapHandle">确认</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, provide, toRef, onBeforeMount, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import { Location, Plus, QuestionFilled } from '@element-plus/icons-vue'
import { mcCropper } from 'mc_cropper_v3'
import { mcEditor } from 'mc_editor_v3'
const defaultMapAddress = '上海市'
const defaultPointaddress = { lng: 121.48053886, lat: 31.23592904 }
import _ from 'lodash'
import { getBaseData, getRegions, getOrganizeAll, addProject } from '@/api/project'
import { mSysfunction } from '@/utils/common'
import { useBusinessType } from '@/utils/businessType'
import CKEditor from '@ckeditor/ckeditor5-vue'
import { formatImgUrl, parseFilePath, editorconfig } from '@/utils/index'
import ClassicEditor from '@/components/InEditor/core/ckeditor'
import MyUploadAdapter from '@/components/InEditor/core/uploadadapter'
import PageHead from '@/components/PageHead/index.vue'
interface tarray {
  [index: number]: number
}
export default defineComponent({
  components: {
    ckeditor: CKEditor.component,
    QuestionFilled,
    mcCropper,
    PageHead,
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
    const editor = ClassicEditor
    let editorConfig = reactive(editorconfig)
    let refEditor = null
    let onEditorReady = (editor: any) => {
      refEditor = editor

      editor.plugins.get('FileRepository').createUploadAdapter = (loader: any) => {
        return new MyUploadAdapter(loader)
      }
    }
    let form = reactive({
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
    })

    let init = ref({ images_upload_url: process.env.VUE_APP_upload, toolbarKeys: [] })

    let mapsrc = computed(() => `${process.env.VUE_APP_mapsrc}`)

    let iframewindowMap = ref(null)

    let activityImg = ref('')

    let rules = reactive({
      // env: [{ required: true, message: '请选择使用环境', trigger: 'blur' }],
      applicantName: [{ required: true, message: '请填写创建人姓名', trigger: 'blur' }],
      pjName: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
      projectBusinessType: [{ required: true, message: '请选择项目业态', trigger: 'change' }],
    })

    let zoom = ref(15)
    let isShowMapDialog = ref(false)
    let inputmapaddress = ref('')
    let mapaddress = ref(defaultMapAddress)
    let pointaddress = ref(defaultPointaddress)

    let closeHandle = () => {
      isShowMapDialog.value = false
    }

    //确定地点，赋值经纬度
    let confirmMapHandle = () => {
      ;(iframewindowMap as any).value.contentWindow.postMessage(
        {
          type: 'mp-setbdmap',
        },
        '*'
      )
    }

    let activityoptions = ref([])

    let rowStyleHandle = (scope: any) => {
      let { isDelete } = scope.row
      if (isDelete == 1) {
        return 'isDelete-row'
      }
      return ''
    }

    let periodHandle = () => {}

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

    let region = reactive({
      provinceList: [] as any[],
      cityList: [] as any[],
      districtList: [],
      firstOptions: [],
      secOptions: [],
      groupList: [],
    })

    // let selectProvinceHandle = async (parentId: number) => {
    //   let { provinceList } = region
    //   let o: any = provinceList.find((item: any) => item.id == parentId)

    //   let res: any = await getRegions({ parentId })
    //   if (res.m == 1) {
    //     region.cityList = res.d.data || []
    //   }
    // }
    // let selectCityHandle = async (parentId: number) => {
    //   let { cityList } = region
    //   let o: any = cityList.find((item: any) => item.id == parentId)

    //   let res: any = await getRegions({ parentId })
    //   if (res.m == 1) {
    //     region.districtList = res.d.data || []
    //   }
    // }

    // let selectDistrictHadle = (parentId: number) => {
    //   let { districtList } = region
    //   let o: any = districtList.find((item: any) => item.id == parentId)
    // }

    // const getRegionsHandle = async (parentId = 0) => {
    //   let res: any = await getRegions({ parentId })
    //   if (res.m == 1) {
    //     region.provinceList = res.d.data || []
    //   }
    // }

    //获取一级类型
    // const getBaseDataHandle = async () => {
    //   let res: any = await getBaseData({ code: 1 })
    //   if (res.m == 1) {
    //     region.firstOptions = res.d.data || []
    //   }
    // }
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
        form.thirdPartyProjectIds = [...thirdPartyProjectTags.value]
      }
    }

    // 移除标签
    const removeTag = (index: number) => {
      thirdPartyProjectTags.value.splice(index, 1)
      // 更新form中的thirdPartyProjectIds
      form.thirdPartyProjectIds = [...thirdPartyProjectTags.value]
    }

    // 从thirdPartyProjectIds初始化标签
    const initTagsFromIds = () => {
      if (form.thirdPartyProjectIds && Array.isArray(form.thirdPartyProjectIds)) {
        thirdPartyProjectTags.value = [...form.thirdPartyProjectIds]
      } else {
        thirdPartyProjectTags.value = []
      }
    }

    // 项目业态选项（来自 useBusinessType，见 setup 顶部解构）

    // 处理省份变化-获取市级列表
    const handleProvinceChange = async (provinceName: string) => {
      form.projectCity = ''
      region.cityList = []
      if (!provinceName) {
        return
      }
      // 获取省份ID
      const province = region.provinceList.find((item: any) => item.name === provinceName)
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

    //监听一级类型事件
    const selectFirstHandle = async (val: number) => {
      if (val != 1) {
        return
      }
      let res: any = await getBaseData({ code: 2 })
      if (res.m == 1) {
        region.secOptions = res.d.data || []
      }
    }

    // let getOrganizeAllHandle = async () => {
    //   let res: any = await getOrganizeAll()
    //   if (res.m == 1) {
    //     region.groupList = res.d.data || []
    //   }
    // }

    const rform = ref(null)
    const saveHandle = () => {
      ;(rform as any).value.validate(async (rvalid: boolean) => {
        if (!rvalid) {
          return
        }
        let res: any = await addProject(form)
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

    onMounted(async () => {
      // await getBaseDataHandle()
      // await getOrganizeAllHandle()
      // await getRegionsHandle()
      await loadBusinessType()
      await getProvinceList()
    })

    return {
      router,
      uploadlogkey,
      rform,
      saveHandle,
      region,
      selectFirstHandle,
      // selectProvinceHandle,
      // selectDistrictHadle,
      // selectCityHandle,
      logooptions,
      onEditorReady,
      editorConfig,
      uploadurl,
      zoom,
      mapaddress,
      isShowMapDialog,
      inputmapaddress,
      closeHandle,
      // setMapHandle,
      Location,
      activityid,
      isEdit,
      pageTitle,
      form,
      activityoptions,
      rules,
      activityImg,
      rowStyleHandle,
      periodHandle,
      mSysfunction,
      mapsrc,
      iframewindowMap,
      // loadMapHandle,
      confirmMapHandle,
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

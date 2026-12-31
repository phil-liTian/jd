<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="rform" label-width="170px" size="large" :model="formData" :rules="rules">
          <el-form-item label="父业态" prop="parentId">
            <el-select v-model="formData.parentId" clearable placeholder="请选择父业态" class="wd-400">
              <el-option v-for="item in categoryList" :value="item.code" :label="item.name" :key="item.id"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="业态名称" prop="name">
            <el-input v-model="formData.name" placeholder="请输入业态名称" :disabled="isEdit" clearable class="wd-400" maxlength="5"></el-input>
          </el-form-item>
          <el-form-item label="图标" :prop="icon">
            <mcCropper :options="options" @submit="submit" ref="cropperRef" />
          </el-form-item>
          <el-form-item label="地图显示颜色" prop="mapColor">
            <el-input v-model="formData.mapColor" style="width: 100px; margin-right: 5px" maxlength="7"></el-input>
            <el-color-picker v-model="formData.mapColor" />
          </el-form-item>
          <el-form-item label="排序权重" :prop="sort">
            <el-input v-model="formData.sort" placeholder="请输入权重" :disabled="isEdit" clearable class="wd-400" maxlength="5"></el-input>
          </el-form-item>
          <el-form-item label="">
            <el-button type="primary" @click="handleInsert">保存</el-button>
            <el-button plain type="primary" @click="addActivityHandle">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, provide, onBeforeMount, onUpdated } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage } from 'element-plus'
import { select, insert, update, getCategoryList } from '@/api/configure'
import { mcCropper } from 'mc_cropper_v3'

export default defineComponent({
  name: 'mallCategoryAdd',
  components: {
    mcCropper,
  },
  setup() {
    const options = reactive({
      //上传图片展示的样式
      uploadType: 'leftRight',
      //说明
      content: '请上传 60PX*60PX，大小在 4MB 以内的图片。仅支持png/jpg/jpeg/gif格式。',
      // autoCrop: true,
      fixed: true,
      autoCropWidth: 60,
      autoCropHeight: 60,
    })
    let cropperRef = ref()
    let rform = ref(null)
    const store = useStore()
    const route = useRoute()
    const router = useRouter()
    let activityid = route.query.id || ''
    let edit = route.query.isedit || 2
    let pageTitle = activityid ? '编辑活动' : '新增活动'
    let isEdit: boolean = edit == 1 ? true : false
    console.log('setup-页面')
    let categoryList = ref([])
    let formData = reactive({
      parentId: '',
      name: '',
      icon: '',
      mapColor: '',
      weight: '',
      projectId: store.getters.projectId,
    })
    let rules = reactive({
      parentId: [{ required: true, message: '请选择父业态', trigger: 'blur' }],
      name: [{ required: true, message: '请输入业态名称', trigger: 'blur' }],
    })

    let activityoptions = ref([])
    let getCategoryListData = async () => {
      let res: any = await getCategoryList({ projectId: 1 })
      if (res.m == 1) {
        categoryList.value = res.d.data
        console.log(categoryList.value)
      }
    }
    const submit = (item: any) => {
      formData.icon = item.fullPath
      cropperRef.value.showImg(item.fullPath)
      console.log(formData.icon, 'imagePath')
    }

    let handlleSelect = async () => {
      let id = route.query.id
      let res: any = await select({ id })
      if (res.m == 1) {
        let { parentId, name, icon, mapColor, weight, projectId } = res.d.data
        formData.parentId = parentId
        formData.name = name
        formData.icon = icon
        formData.mapColor = mapColor
        formData.weight = weight
        formData.projectId = projectId
      }
    }
    let handleInsert = () => {
      ;(rform as any).value.validate(async (valid: boolean) => {
        if (valid) {
          if (route.query.id) {
            let res: any = await update(formData)
            if (res.m == 1) {
              ElMessage({
                message: '更新成功',
                type: 'success',
                offset: 70,
                duration: 1300,
                onClose: () => {
                  router.push({
                    name: 'mallCategory',
                  })
                },
              })
            }
          } else {
            let res: any = await insert(formData)
            if (res.m == 1) {
              ElMessage({
                message: '成功',
                type: 'success',
                offset: 70,
                duration: 1300,
                onClose: () => {
                  router.push({
                    name: 'mallCategory',
                  })
                },
              })
            }
          }
        }
      })
    }
    provide('rform', rform)
    provide('formData', formData)

    onBeforeMount(async () => {})

    onUpdated(() => {
      console.log('onUpdated-页面')
    })
    onMounted(async () => {
      getCategoryListData()
      if (route.query.id) {
        handlleSelect()
      }
      console.log('onMounted-页面')
    })

    return {
      options,
      categoryList,
      cropperRef,
      submit,
      handlleSelect,
      handleInsert,
      isEdit,
      pageTitle,
      formData,
      activityoptions,
      rules,
      rform,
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
    .activity-uploader-icon {
      font-size: 28px;
      color: #8c939d;
      width: 282px;
      height: 120px;
      line-height: 120px;
      text-align: center;
    }
  }
  .avatar {
    width: 282px;
    height: 120px;
    display: block;
  }
}
</style>

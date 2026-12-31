<template>
  <el-card  >
    <template #header>
      <div class="card-header">
        <h3>{{ pageTitle }}</h3>
        <el-tooltip content="APP首页顶部滚动屏，可放置近期重要活动，没有放置任何内容的时候会显示APP功能简介" placement="bottom">
          <el-icon><QuestionFilled /></el-icon>
        </el-tooltip>
      </div>
    </template>

    <div class="focus-photos-container">
      <!-- 左侧图片列表    -->
      <div class="photos-list">
        <div
          v-for="(photo, index) in photoList"
          :key="index"
          class="photo-item"
          :class="{ active: currentIndex === index }"
          @mouseout="photo.showMask = false"  
          @mouseover="photo.showMask = true"      
          @click="handleEdit(index)"
        >
          <div class="photo-wrapper">
            <el-image :src="getPhotoUrl(photo.Photo)" :alt="photo.ActivityName" />
          </div>
          <h4 class="photo-title">{{ photo.ActivityName || '活动名称' }}</h4>
          <div class="item-mask" v-show="photo.showMask">
            <el-button type="primary" plain size="small" @click.stop="handleEdit(index)">编辑</el-button>
            <el-button type="danger" plain size="small" @click.stop="handleDelete(index)">删除</el-button>
          </div>
          <input type="hidden" :value="photo.PhotoForWeb" />
        </div>
      </div>

      <!-- 右侧编辑面板 -->
      <div class="edit-panel">
        <el-form label-width="100px" :model="currentPhoto">
          <el-form-item label="标题">
            <el-input v-model="currentPhoto.ActivityName" style="width: 400px" placeholder="请输入标题" />
          </el-form-item>

          <el-form-item label="类别">
            <el-select v-model="currentPhoto.TargetPageType" placeholder="请选择" style="width: 150px" @change="handleCategoryChange">
              <el-option v-for="item in targetPageTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <el-select
              v-show="currentPhoto.TargetPageType === 1"
              v-model="currentPhoto.Type"
              placeholder="请选择"
              style="width: 150px"
            >
              <el-option v-for="item in activityTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <el-select
              filterable
              v-show="currentPhoto.TargetPageType === 1"
              v-model="currentPhoto.CategoryID"
              placeholder="请选择分类"
              style="width: 150px"
            >
              <el-option v-for="item in categoryList" :key="item.ID" :label="item.Name" :value="item.ID" />
            </el-select>
            <el-button
              v-show="currentPhoto.TargetPageType === 2 || currentPhoto.TargetPageType === 3"
              type="primary"
              @click="handleOpenDialog"
            >
              选择
            </el-button>
          </el-form-item>

          <el-form-item label="下线时间">
            <el-date-picker
              v-model="currentPhoto.OfflineTime"
              type="datetime"
              placeholder="选择下线时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              style="width: 400px"
              :clearable="true"
            />
          </el-form-item>

          <el-form-item label="排序权重">
            <el-input-number v-model="currentPhoto.Rank" :min="0" :max="9999" style="width: 200px" controls-position="right" />
          </el-form-item>

          <el-form-item label="图片">
            <mcCropper :options="cropperOptions" @submit="handleCropSubmit" :key="cropperKey" />
            <!-- <div class="image-tip">
              <el-tag type="danger">注意!</el-tag>
              <span v-if="focusPhotosType === 3">图片尺寸限制：686*220；最大支持4M</span>
              <span v-else>图片尺寸限制：1280*570；最大支持4M</span>
            </div> -->
          </el-form-item>
        </el-form>
      </div>
    </div>

    <div class="form-actions">
      <el-button v-if="hasEditPermission" type="primary" icon="Check" @click="handleSave">保存</el-button>
    </div>
  </el-card>

  <!-- 活动选择弹窗 -->
  <ActivityListDialog
    v-model="showActivityDialog"
    :mall-id="mallId"
    @choose="handleActivityChoose"
  />

  <!-- HTML页面绑定弹窗 -->
  <HtmlBindDialog
    v-model="showHtmlDialog"
    :focus-photos-type="focusPhotosType"
    :initial-data="htmlDialogInitialData"
    @confirm="handleHtmlConfirm"
  />
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { QuestionFilled } from '@element-plus/icons-vue'
import { mcCropper } from 'mc_cropper_v3'
import store from '@/store'
import { formatImgUrl } from '@/utils/img'
import {
  getFocusPhotosSearchAPI,
  addFocusPhotosAPI,
  updateFocusPhotosAPI,
} from '../FocusPhotosEdit/api'
import {
  targetPageTypeOptions,
  activityTypeOptions,
  type PhotoInfo,
  type CustomerCategory,
  FocusPhotosType,
} from '../FocusPhotosEdit/etypes'
import ActivityListDialog from '../FocusPhotosEdit/components/ActivityListDialog.vue'
import HtmlBindDialog from '../FocusPhotosEdit/components/HtmlBindDialog.vue'
import checkPermission from '@/utils/permission'
// Props
interface Props {
  focusPhotosType: number
}

const props = withDefaults(defineProps<Props>(), {
  focusPhotosType: 1
})

const pageTitle = computed(() => {
  return props.focusPhotosType === FocusPhotosType.Search ? '搜索页推荐位' : '首页滚动屏'
})

const mallId = computed(() => store.getters.mallId)
const hasEditPermission = computed(() => checkPermission('FocusPhotosEdit'))

// 图片列表
const photoList = ref<(PhotoInfo & { showMask?: boolean })[]>([])
const currentIndex = ref(0)
const categoryList = ref<CustomerCategory[]>([])
const focusPhotosId = ref(0)

// 当前编辑的图片
const currentPhoto = reactive<PhotoInfo>({
  ActivityName: '',
  ActivityID: 0,
  Type: 92,
  Photo: '',
  Url: '',
  StartTime: '',
  EndTime: '',
  Content: '',
  PhotoForWeb: '',
  TargetPageType: 1,
  NeedLogin: false,
  Rank: 0,
  OfflineTime: '',
  CategoryID: 0,
})

// 弹窗控制
const showActivityDialog = ref(false)
const showHtmlDialog = ref(false)
const htmlDialogInitialData = ref<{
  title: string
  photo: string
  url: string
  startTime: string
  endTime: string
  content: string
} | undefined>(undefined)

// 图片裁剪配置
const cropperKey = ref(0)
const cropperOptions = computed(() => ({
  uploadType: 'topBottom',
  content: props.focusPhotosType === FocusPhotosType.Search
    ? '建议尺寸：686*220px，最大支持4M，支持PNG、JPG、GIF、JPEG、BMP格式'
    : '建议尺寸：1280*570px，最大支持4M，支持PNG、JPG、GIF、JPEG、BMP格式',
  maxSize: 4,
  autoCrop: true,
  autoCropWidth: props.focusPhotosType === FocusPhotosType.Search ? 686 : 1280,
  autoCropHeight: props.focusPhotosType === FocusPhotosType.Search ? 220 : 570,
  fixedNumber: props.focusPhotosType === FocusPhotosType.Search ? [686, 220] : [1280, 570],
  initImgUrl: currentPhoto.Photo ? getPhotoUrl(currentPhoto.Photo) : '',
   uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`

}))

// 获取图片URL - 使用统一的formatImgUrl方法处理
const getPhotoUrl = (photo: string) => {
  return formatImgUrl(photo, 300, 200, 3)
}

// 初始化数据
const initData = async () => {
  try {
    const res = await getFocusPhotosSearchAPI({
      MallID: mallId.value,
      FocusPhotosType: props.focusPhotosType,
    })
    if (res?.Code === 1) {
      const data = res.Data as any
      if (data?.FocusPhotoEntity) {
        focusPhotosId.value = data.FocusPhotoEntity.ID || 0
        const photos = data.FocusPhotoEntity.PhotoInfoList || []
        photos.sort((a: PhotoInfo, b: PhotoInfo) => (b.Rank || 0) - (a.Rank || 0))
        photoList.value = photos.map((p: PhotoInfo) => ({ ...p, showMask: false }))
      }
      if (data?.CustomerCategoryList) {
        categoryList.value = data.CustomerCategoryList
      }
    }
  } catch (error) {
    console.error('获取数据失败:', error)
  }

  // 补齐10个位置
  while (photoList.value.length < 10) {
    photoList.value.push({
      ActivityName: '活动名称',
      ActivityID: 0,
      Type: 92,
      Photo: '',
      Url: '',
      StartTime: '',
      EndTime: '',
      Content: '',
      PhotoForWeb: '',
      TargetPageType: 1,
      NeedLogin: false,
      Rank: 0,
      OfflineTime: '',
      CategoryID: 0,
      showMask: false,
    })
  }
}

// 同步当前编辑数据到列表
const syncCurrentPhotoToList = () => {
  const photo = photoList.value[currentIndex.value]
  if (photo) {
    photo.ActivityName = currentPhoto.ActivityName
    photo.ActivityID = currentPhoto.ActivityID
    photo.Type = currentPhoto.Type
    photo.Photo = currentPhoto.Photo
    photo.Url = currentPhoto.Url
    photo.StartTime = currentPhoto.StartTime
    photo.EndTime = currentPhoto.EndTime
    photo.Content = currentPhoto.Content
    photo.PhotoForWeb = currentPhoto.PhotoForWeb
    photo.TargetPageType = currentPhoto.TargetPageType
    photo.NeedLogin = currentPhoto.NeedLogin
    photo.Rank = currentPhoto.Rank
    photo.OfflineTime = currentPhoto.OfflineTime
    photo.CategoryID = currentPhoto.CategoryID
  }
}

// 编辑图片
const handleEdit = (index: number) => {
  // 先同步之前编辑的数据
  // syncCurrentPhotoToList()
  
  currentIndex.value = index
  const photo = photoList.value[index]
  Object.assign(currentPhoto, {
    ActivityName: photo.ActivityName || '',
    ActivityID: photo.ActivityID || 0,
    Type: photo.Type || 92,
    Photo: photo.Photo || '',
    Url: photo.Url || '',
    StartTime: photo.StartTime || '',
    EndTime: photo.EndTime || '',
    Content: photo.Content || '',
    PhotoForWeb: photo.PhotoForWeb || '',
    TargetPageType: photo.TargetPageType || 1,
    NeedLogin: photo.NeedLogin || false,
    Rank: photo.Rank || 0,
    OfflineTime: photo.OfflineTime || '',
    CategoryID: photo.CategoryID || 0,
  })
  cropperKey.value++
}

// 删除图片
const handleDelete = (index: number) => {
  // photoList.value.splice(index, 1)
  photoList.value[index] = {
    ActivityName: '活动名称',
    ActivityID: 0,
    Type: 92,
    Photo: '',
    Url: '',
    StartTime: '',
    EndTime: '',
    Content: '',
    PhotoForWeb: '',
    TargetPageType: 1,
    NeedLogin: false,
    Rank: 0,
    OfflineTime: '',
    CategoryID: 0,
    showMask: false,
  }
  // if (currentIndex.value === index) {
  //   handleEdit(index)
  // }
}

// 类别变化
const handleCategoryChange = () => {
  // 根据 cshtml 的逻辑，当 TargetPageType 改变时，需要重置相关字段
  if (currentPhoto.TargetPageType === 1) {
    // 列表类型：需要选择 Type 和 CategoryID
    // 不需要清空，保持原值
  } else if (currentPhoto.TargetPageType === 2) {
    // 详情类型：需要选择活动
    currentPhoto.Type = 92
    currentPhoto.CategoryID = 0
    currentPhoto.ActivityID = 0
    currentPhoto.ActivityName = ''
    currentPhoto.Photo = ''
    currentPhoto.Url = ''
    currentPhoto.StartTime = ''
    currentPhoto.EndTime = ''
    currentPhoto.Content = ''
  } else if (currentPhoto.TargetPageType === 3) {
    // HTML页面类型：需要绑定HTML页面
    currentPhoto.Type = 90
    currentPhoto.CategoryID = 0
    currentPhoto.ActivityID = 0
    currentPhoto.ActivityName = ''
    currentPhoto.Photo = ''
    currentPhoto.Url = ''
    currentPhoto.StartTime = ''
    currentPhoto.EndTime = ''
    currentPhoto.Content = ''
  }
  syncCurrentPhotoToList()
}

// 打开选择弹窗
const handleOpenDialog = () => {
  syncCurrentPhotoToList()
  if (currentPhoto.TargetPageType === 2) {
    // 打开活动选择弹窗
    showActivityDialog.value = true
  } else if (currentPhoto.TargetPageType === 3) {
    // 打开HTML页面绑定弹窗
    htmlDialogInitialData.value = {
      title: currentPhoto.ActivityName || '',
      photo: currentPhoto.Photo || '',
      url: currentPhoto.Url || '',
      startTime: currentPhoto.StartTime || '',
      endTime: currentPhoto.EndTime || '',
      content: currentPhoto.Content || '',
    }
    showHtmlDialog.value = true
  }
}

// 选择活动回调
const handleActivityChoose = (activity: {
  id: number;
  title: string;
  pic: string;
  url?: string;
  startTime?: string;
  endTime?: string;
  content?: string;
}) => {
  currentPhoto.ActivityName = activity.title
  currentPhoto.ActivityID = activity.id
  currentPhoto.Photo = activity.pic
  currentPhoto.Url = activity.url || ''
  currentPhoto.StartTime = activity.startTime || ''
  currentPhoto.EndTime = activity.endTime || ''
  currentPhoto.Content = activity.content || ''
  
  syncCurrentPhotoToList()
  cropperKey.value++
}

// 图片裁剪回调
const handleCropSubmit = (data: any) => {
  currentPhoto.Photo = 'sp_mall/' + data.filePath
  syncCurrentPhotoToList()
}

// HTML页面绑定确认回调
const handleHtmlConfirm = (data: {
  title: string
  photo: string
  url: string
  startTime: string
  endTime: string
  content: string
}) => {
  currentPhoto.ActivityName = data.title
  currentPhoto.ActivityID = 0
  currentPhoto.Photo = data.photo
  currentPhoto.Url = data.url
  currentPhoto.StartTime = data.startTime
  currentPhoto.EndTime = data.endTime
  currentPhoto.Content = data.content
  // HTML页面类型固定Type为90
  currentPhoto.Type = 90 as any
  
  syncCurrentPhotoToList()
  cropperKey.value++
}

// 保存
const handleSave = async () => {
  // 先同步当前编辑的数据
  syncCurrentPhotoToList()
  
  const validList = photoList.value.filter((photo) => {
    if (photo.TargetPageType === 1) {
      return photo.Photo && photo.Photo !== ''
    } else if (photo.TargetPageType === 2) {
      return photo.ActivityID && photo.ActivityID !== 0
    } else {
      return photo.Photo && photo.Photo !== ''
    }
  })

  if (validList.length === 0) {
    ElMessage.warning('请填充/绑定活动数据')
    return
  }

  try {
    const data = {
      ID: focusPhotosId.value,
      MallID: mallId.value,
      PhotoInfoList: validList.map((p) => ({
        ...p,
        NeedLogin: p.NeedLogin ? 'True' : 'False',
      })),
      FocusPhotosType: props.focusPhotosType,
    }

    let res
    if (focusPhotosId.value > 0) {
      res = await updateFocusPhotosAPI(data)
    } else {
      res = await addFocusPhotosAPI(data)
    }

    if (res?.Code === 1) {
      ElMessage.success('操作成功！')
      initData()
    } else {
      ElMessage.error(res?.Message || '操作失败')
    }
  } catch (error) {
    console.error('保存失败:', error)
    ElMessage.error('操作失败，请重试！')
  }
}

onMounted(() => {
  initData()
  if (photoList.value.length > 0) {
    handleEdit(0)
  }
})
</script>

<style scoped lang="scss">
.card-header {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 16px;
  font-weight: 600;
}

.focus-photos-container {
  display: flex;
  gap: 20px;
}

.photos-list {
  width: 400px;
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.photo-item {
  width: 180px;
  border: 1px solid #e4e7ed;
  border-radius: 4px;
  padding: 10px;
  position: relative;
  cursor: pointer;

  &.active {
    border-color: var(--el-color-primary);
  }

  &:hover .item-mask {
    display: flex;
  }
}

.photo-wrapper {
  width: 100%;
  height: 100px;
  overflow: hidden;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }
}

.photo-title {
  margin: 8px 0 0;
  font-size: 12px;
  color: #606266;
  text-align: center;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.item-mask {
  display: none;
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  justify-content: center;
  align-items: center;
  gap: 8px;
  border-radius: 4px;
}

.edit-panel {
  flex: 1;
  min-width: 400px;
}

.image-tip {
  margin-top: 8px;
  display: flex;
  align-items: center;
  gap: 8px;
}

.form-actions {
  margin-top: 20px;
  padding-left: 100px;
}
</style>
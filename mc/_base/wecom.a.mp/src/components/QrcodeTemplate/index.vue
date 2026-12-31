<template>
  <el-dialog title="二维码下载" v-model="showModel" width="556px">
    <template v-if="props.codeData?.codeList?.length > 1">
      <h4 style="margin-top: 0">二维码选择：</h4>
      <el-radio-group v-model="type_radioValue" style="width: 100%">
        <el-table ref="singleTableRef" :data="props.codeData.codeList" style="width: 100%" stripe @row-click="rowClick">
          <el-table-column label="编号" width="100">
            <template v-slot="scope">
              <el-radio :label="scope.row.id">{{ '' }}</el-radio>
            </template>
          </el-table-column>
          <el-table-column label="二维码名称" prop="name"></el-table-column>
          <el-table-column label="二维码类型">
            <template v-slot="scope">
              {{ getQrCodeTypeName(scope.row.qrCodeType) }}
            </template>
          </el-table-column>
        </el-table>
      </el-radio-group>
    </template>

    <el-row :gutter="10">
      <el-col :span="5">
        <h4>二维码样式：</h4>
      </el-col>
      <el-col :span="19" style="margin-top: 12px">
        <view class="erCode-box-demo">
          <div class="erCode-box-demo-item" style="margin-right: 30px">
            <div class="erCode-box-radio">
              <el-radio class="custom-checkbox" :label="1" v-model="code_radioValue" @change="changeCodeType">样式一</el-radio>
              <div class="erCode-box-label">自带模板，导出后可直接用于制作物料</div>
            </div>
            <img src="/@pic/sp_mall/7dbfaa24-540a-4c12-9ba4-676d160c2e26.png" width="162" alt="" />
          </div>
          <div class="erCode-box-demo-item">
            <div class="erCode-box-radio">
              <el-radio class="custom-checkbox" :label="2" v-model="code_radioValue" @change="changeCodeType">样式二</el-radio>
              <div class="erCode-box-label">纯二维码，需要自行设计物料</div>
            </div>
            <img src="/@pic/sp_mall/78bfa0e3-9850-41e4-b370-8d53f1de64b3.png" width="87" alt="" />
          </div>
        </view>
      </el-col>
    </el-row>

    <el-row :gutter="10">
      <el-col :span="5">
        <h4>二维码尺寸：</h4>
      </el-col>
      <el-col :span="19" style="margin-top: 12px">
        <el-radio-group v-model="size_radioValue" v-if="code_radioValue === 1">
          <!-- 416x624 -->
          <el-radio :label="1">小型（5.2*7.8cm）</el-radio>
          <!-- 640x960 -->
          <el-radio :label="2">中型（8*12cm）</el-radio>
        </el-radio-group>
        <el-radio-group v-model="size_radioValue" v-if="code_radioValue === 2">
          <!-- 254x254 -->
          <el-radio :label="1">小型（5.2*5.2cm）</el-radio>
          <!-- 390x390 -->
          <el-radio :label="2">中型（8*8cm）</el-radio>
        </el-radio-group>
      </el-col>
    </el-row>

    <el-row :gutter="10">
      <el-col :span="24"
        ><h4 style="display: inline-block; vertical-align: middle">二维码链接地址：</h4>
        <el-button type="primary" @click="handleCopy" link>复制链接</el-button></el-col
      >
    </el-row>

    <!-- 下载模板 -->
    <div style="position: relative; overflow: hidden">
      <div class="erCode-box" style="position: absolute">
        <div id="ercode_template_1" v-if="code_radioValue === 1" class="erCode-box-item" style="width: 640px; height: 960px">
          <div class="erCode-box-con">
            <div class="erCode-box-header" :style="{ 'background-image': 'url(' + backgroundImage + ')' }">
              <div class="erCode-box-title">
                <span v-html="formData.qrCodeTitle"></span>
              </div>
              <div class="erCode-box-desc">
                <span v-html="formData.guidingScript"></span>
              </div>
            </div>
            <div class="erCode-box-body">
              <div class="erCode-box-img">
                <template v-if="props.codeData.qrCodeUrl">
                  <img :src="qrCodeUrl" width="390" height="390" />
                </template>
                <template v-else>
                  <vue-qr v-if="qrCodeUrl" :text="qrCodeUrl" :size="390" :margin="0"></vue-qr>
                </template>
              </div>
            </div>
          </div>
        </div>
        <div id="ercode_template_2" v-if="code_radioValue === 2" class="erCode-box-item" style="width: 390px; height: 390px">
          <div class="erCode-box-img">
            <template v-if="props.codeData.qrCodeUrl">
              <img :src="qrCodeUrl" width="390" height="390" />
            </template>
            <template v-else>
              <vue-qr v-if="qrCodeUrl" :text="qrCodeUrl" :size="390" :margin="0"></vue-qr>
            </template>
          </div>
        </div>
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="showModel = false">取消</el-button>
        <el-button type="primary" @click="download">提交</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch, nextTick } from 'vue'
import { useRoute } from 'vue-router'
import html2canvas from 'html2canvas'
import JSZip from 'jszip'
import FileSaver from 'file-saver'
import vueQr from 'vue-qr/src/packages/vue-qr.vue'
import { dateFormat } from '@/utils/index'
import { ElLoading, ElMessage } from 'element-plus'
import { downloadQrcodeApi } from '@/api/wecom/community'
import useClipboard from 'vue-clipboard3'

interface codeItem {
  id: number // 企微码id
  name: string // 企微码名称
  qrCodeType: number // 企微码类型
}

interface Props {
  codeData: {
    type?: number // 1：客户联系人 2：客户群
    backgroundImage?: string // 头部背景图
    qrCodeTitle?: any
    guidingScript?: any
    qrCodeUrl?: string // 自定义码地址
    codeList?: Array<codeItem>
  }
}

const props = withDefaults(defineProps<Props>(), {
  codeData: () => {
    return {
      type: 0,
      qrCodeTitle: '',
      guidingScript: '',
      backgroundImage: '',
      qrCodeUrl: '',
      codeList: [],
    }
  },
})

const route = useRoute()
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const showModel = ref(false)
const downloading = ref(false)
const qrCodeUrl = ref('')
const { toClipboard } = useClipboard()
const backgroundImage = ref('/@pic/sp_mall/7bb6b0df-1536-4e2a-8991-1e8dfc8793ee.jpg')

let type_radioValue: any = ref('')
let code_radioValue = ref(1)
let size_radioValue = ref(1)

const formData = ref({
  qrCodeTitle: '',
  guidingScript: '',
})

watch(
  () => props.codeData,
  (val) => {
    if (val.codeList?.length) {
      type_radioValue.value = val.codeList[0].id
    }
    if (val.type) {
      if (val.type === 1) {
        formData.value = {
          qrCodeTitle: `添加好友 享专属服务`,
          guidingScript: `长按保存下方二维码，识别二维码\n添加专属企微客户经理`,
        }
      } else if (val.type === 2) {
        formData.value = {
          qrCodeTitle: `添加企微群 享专属服务`,
          guidingScript: `长按保存下方二维码，识别二维码\n添加企微客户群`,
        }
      }
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

const getQrCodeTypeName = (qrCodeType: number) => {
  let qrcodeData: any = []
  if (props.codeData.type === 1) {
    qrcodeData = [
      {
        id: 1,
        name: '普通二维码',
      },
      {
        id: 2,
        name: '企微活码',
      },
      {
        id: 3,
        name: '标签引流码',
      },
    ]
  } else if (props.codeData.type === 2) {
    qrcodeData = [
      {
        id: 1,
        name: '普通群二维码',
      },
      {
        id: 2,
        name: '自动拉群码',
      },
      {
        id: 3,
        name: '群活码',
      },
      {
        id: 4,
        name: '标签引流码',
      },
    ]
  }
  return qrcodeData.find((item: any) => item.id === qrCodeType).name
}

const changeCodeType = () => {
  size_radioValue.value = 1
}

const rowClick = (row: any) => {
  type_radioValue.value = row.id
}

const drawCodePic = (scale: number) => {
  return new Promise((resolve) => {
    const element: any = document.querySelector(`#ercode_template_${code_radioValue.value}`)
    let canvas = document.createElement('canvas')
    let w = element.offsetWidth
    let h = element.offsetHeight
    canvas.width = w * scale * 2
    canvas.height = h * scale * 2
    setTimeout(() => {
      html2canvas(element, {
        canvas,
        scale: scale * 2,
        logging: true,
        useCORS: true,
        backgroundColor: null,
        scrollY: 0,
        scrollX: 0,
      })
        .then((canvas) => {
          const context: any = canvas.getContext('2d')
          context.mozImageSmoothingEnabled = false
          context.webkitImageSmoothingEnabled = false
          context.msImageSmoothingEnabled = false
          context.imageSmoothingEnabled = false
          context.imageSmoothingQuality = 'high'

          let extra_canvas = document.createElement('canvas')
          const ctx: any = extra_canvas.getContext('2d')
          extra_canvas.width = w * scale
          extra_canvas.height = h * scale
          ctx.drawImage(canvas, 0, 0, canvas.width, canvas.height, 0, 0, extra_canvas.width, extra_canvas.height)
          extra_canvas.toBlob((blob) => {
            resolve(blob)
          })
        })
        .catch((e) => {
          console.log(e)
        })
    }, 1500)
  })
}

const download = async () => {
  if (!type_radioValue.value) {
    ElMessage({
      message: '请选择码',
      type: 'warning',
    })
    return
  }
  if (downloading.value) return
  downloading.value = true
  try {
    const res: any = await downloadQrcodeApi({
      id: type_radioValue.value,
      mallId: mallID.value,
      qrCodeType: props.codeData.type,
    })
    if (res.bizCode === 1) {
      if (res.data?.url) {
        if (res.data.qrCodeEnv == 1 || !res.data.qrCodeEnv) {
          // H5环境地址（写死）
          qrCodeUrl.value = `${process.env.VUE_APP_M_DOMAIN}/v/general/wecom/code?qrCodeId=${type_radioValue.value}&qrCodeType=${props.codeData.type}&mid=${mallID.value}`
        } else if (res.data.qrCodeEnv == 2) {
          // 小程序环境
          qrCodeUrl.value = res.data.url
        }
        await nextTick()
        startDownloadZip()
      } else {
        ElMessage({
          message: '暂无数据',
          type: 'warning',
        })
      }
    }
  } catch (e) {
    ElMessage({
      message: '暂无数据',
      type: 'warning',
    })
  }
  downloading.value = false
}

const startDownloadZip = async () => {
  const zip = new JSZip()
  let count = 0
  let scale = 1

  if (code_radioValue.value === 1) {
    if (size_radioValue.value === 1) {
      scale = 416 / 640
    } else if (size_radioValue.value === 2) {
      scale = 1
    }
  } else if (code_radioValue.value === 2) {
    if (size_radioValue.value === 1) {
      scale = 254 / 390
    } else if (size_radioValue.value === 2) {
      scale = 1
    }
  }

  let loadingInstance = ElLoading.service({
    text: '下载中...',
    background: 'rgba(0,0,0,0.8)',
    target: document.querySelector('.el-dialog'),
  })

  // 获取码名称
  const item = props.codeData.codeList.find((item: any) => item.id === type_radioValue.value)
  const d = [
    {
      name: item ? item.name : '未命名码',
    },
  ]

  for (let i = 0, len = d.length; i < len; i++) {
    let blob: any = await drawCodePic(scale)
    zip.file(`${d[i].name}-样式${code_radioValue.value}.png`, blob, {
      binary: true,
    })
    count++
    loadingInstance.setText(`已下载:${count}/${len}`)
  }
  loadingInstance.setText('下载完成，正在导出...')

  //打包下载
  zip
    .generateAsync({
      type: 'blob',
    })
    .then((blobData) => {
      loadingInstance.setText('导出成功')
      setTimeout(() => {
        FileSaver.saveAs(blobData, `二维码（${count}个）${dateFormat(new Date(), 'yyyy.M.dd')}.zip`)
        loadingInstance.close()
        showModel.value = false
      }, 800)
    })
}

const showData = () => {
  code_radioValue.value = 1
  size_radioValue.value = 1
  showModel.value = true
}

const hideData = () => {
  showModel.value = false
}

const handleCopy = async () => {
  const codeUrl = `${process.env.VUE_APP_M_DOMAIN}/v/general/wecom/code?qrCodeId=${type_radioValue.value}&qrCodeType=${props.codeData.type}&mid=${mallID.value}`
  try {
    await toClipboard(codeUrl)
    ElMessage.success(`复制成功！`)
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：', e)
  }
}

// 获取图片地址
const getDownLoadData = () => {
  showData()
  return new Promise(async (resolve) => {
    // 更新图片信息
    backgroundImage.value = props.codeData.backgroundImage

    formData.value = {
      qrCodeTitle: props.codeData.qrCodeTitle,
      guidingScript: props.codeData.guidingScript,
    }

    qrCodeUrl.value = props.codeData.qrCodeUrl

    await nextTick()

    let scale = 1

    if (code_radioValue.value === 1) {
      if (size_radioValue.value === 1) {
        scale = 416 / 640
      } else if (size_radioValue.value === 2) {
        scale = 1
      }
    } else if (code_radioValue.value === 2) {
      if (size_radioValue.value === 1) {
        scale = 254 / 390
      } else if (size_radioValue.value === 2) {
        scale = 1
      }
    }

    try {
      let blob: any = await drawCodePic(scale)
      hideData()
      resolve(blob)
    } catch (e) {
      resolve('')
    }
  })
}

defineExpose({
  showData,
  getDownLoadData,
})
</script>

<style lang="scss" scoped>
.erCode-box-demo-item {
  display: inline-block;
  vertical-align: top;
  .erCode-box-label {
    font-size: 12px;
    transform: scale(0.8);
    color: #999999;
  }
  img {
    margin-top: 12px;
    margin-left: 18px;
    box-shadow: 0px 0px 10px rgba(#000, 0.04);
  }
}

.erCode-box {
  .erCode-box-item {
    display: inline-block;
    vertical-align: top;
    background: #fff;
    .erCode-box-con {
      .erCode-box-header {
        background-repeat: no-repeat;
        background-size: cover;
        font-family: PingFangSC-Medium;
        height: 344px;
        padding-left: 48px;
        padding-right: 48rp;
        padding-top: 96px;
        border-bottom: 1px solid #e7e7e7;
        .erCode-box-title {
          font-size: 40px;
          color: #3a3c40;
          white-space: pre-line;
          word-wrap: break-word;
          word-break: break-all;
        }
        .erCode-box-desc {
          font-size: 24px;
          color: #676767;
          margin-top: 32px;
          letter-spacing: 0;
          line-height: 40px;
          font-weight: 400;
          white-space: pre-line;
          word-wrap: break-word;
          word-break: break-all;
        }
      }

      .erCode-box-body {
        padding-top: 64px;
        .erCode-box-img {
          display: block;
          width: 390px;
          height: 390px;
          margin: 0 auto;
        }
      }
    }
  }
}
</style>

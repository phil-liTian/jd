<template>
  <el-dialog title="二维码下载" v-model="showModel" width="556px">
    <el-row :gutter="10">
      <el-col :span="5">
        <h4>二维码样式：</h4>
      </el-col>
      <el-col :span="19" style="margin-top: 12px">
        <view class="erCode-box-demo">
          <div class="erCode-box-demo-item" style="margin-right: 30px">
            <div class="erCode-box-radio">
              <el-radio class="custom-checkbox" :label="1" v-model="code_radioValue" @change="changeCodeType">样式一</el-radio>
            </div>
            <img src="/@pic/sp_mall/77b3a230-59e3-4796-b436-f4b3ad475473.png" width="160" alt="" />
          </div>
          <div class="erCode-box-demo-item">
            <div class="erCode-box-radio">
              <el-radio class="custom-checkbox" :label="2" v-model="code_radioValue" @change="changeCodeType">样式二</el-radio>
            </div>
            <img src="/@pic/sp_mall/7abfabba-4151-4e86-ae26-a9c968d821b7.png" width="160" alt="" />
          </div>
        </view>
      </el-col>
    </el-row>

    <el-row :gutter="10">
      <el-col :span="5">
        <h4>二维码尺寸：</h4>
      </el-col>
      <el-col :span="19" style="margin-top: 12px">
        <el-radio-group v-model="size_radioValue">
          <!-- 416x624 -->
          <el-radio :label="1">小型（5.2*7.8cm）</el-radio>
          <!-- 640x960 -->
          <el-radio :label="2">中型（8*12cm）</el-radio>
        </el-radio-group>
      </el-col>
    </el-row>

    <!-- 下载模板 -->
    <div style="position: relative; overflow: hidden">
      <div class="erCode1-box" style="position: absolute">
        <div id="card_template_1" v-if="code_radioValue === 1" class="erCode1-box-item">
          <div class="erCode1-box-inner">
            <div class="erCode1-box-con erCode1-box-con--1">
              <div class="erCode1-avatar-box">
                <img class="erCode1-avatar" :src="props.userData.avatar" alt="" width="640" height="640" />
                <span class="name">{{ props.userData.name }}</span>
              </div>
              <div class="erCode1-profile">
                <dl>
                  <!-- <dd v-if="props.userData.companyName">{{ props.userData.companyName }}</dd> -->
                  <dt v-if="props.userData.position">{{ props.userData.position }}</dt>
                  <dd v-if="props.userData.mobile">{{ props.userData.mobile }}</dd>
                  <dd v-if="props.userData.email">{{ props.userData.email }}</dd>
                  <dd v-if="props.userData.address">{{ props.userData.address }}</dd>
                </dl>
                <img class="erCode1-box-img" :src="props.userData.codeUrl" alt="" width="180" height="180" />
              </div>
            </div>
          </div>
        </div>
        <div id="card_template_2" v-if="code_radioValue === 2" class="erCode1-box-item">
          <div class="erCode1-box-inner">
            <div class="erCode1-box-con erCode1-box-con--2">
              <div class="erCode1-header" style="background: url('/@pic/sp_mall/76b4b124-3b9c-41da-ae6b-2186fc8af4f6.jpg')">
                <div class="erCode1-avatar-box">
                  <img class="erCode1-avatar" :src="props.userData.avatar" alt="" width="160" height="160" />
                  <span class="title">{{ props.userData.position }}</span>
                </div>
                <div class="erCode1-title">
                  <div class="brief-title">我是{{ props.userData.name }}</div>
                  <div class="brief-desc">您的肯定是我最大的回报！</div>
                </div>
              </div>
              <div class="erCode1-profile">
                <dl>
                  <!-- <dd v-if="props.userData.companyName">{{ props.userData.companyName }}</dd> -->
                  <dd v-if="props.userData.mobile">{{ props.userData.mobile }}</dd>
                  <dd v-if="props.userData.email">{{ props.userData.email }}</dd>
                  <dd v-if="props.userData.address">{{ props.userData.address }}</dd>
                </dl>
                <img class="erCode1-box-img" :src="props.userData.codeUrl" alt="" width="180" height="180" />
              </div>
            </div>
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
import { ref } from 'vue'
import html2canvas from 'html2canvas'
import JSZip from 'jszip'
import FileSaver from 'file-saver'
import { dateFormat } from '@/utils/index'
import { ElLoading } from 'element-plus'

interface Props {
  userData: {
    name: string
    companyName: string
    position: string
    avatar: string
    thumbAvatar: string
    mobile: string
    email: string
    address: string
    codeUrl: string
  }
}

const props = withDefaults(defineProps<Props>(), {
  userData: () => {
    return {
      name: '',
      companyName: '',
      position: '',
      avatar: '',
      thumbAvatar: '',
      mobile: '',
      email: '',
      address: '',
      codeUrl: '',
    }
  },
})

const showModel = ref(false)
let code_radioValue = ref(1)
let size_radioValue = ref(1)

const changeCodeType = () => {
  size_radioValue.value = 1
}

const drawCodePic = (scale: number) => {
  return new Promise((resolve) => {
    const element: any = document.querySelector(`#card_template_${code_radioValue.value}`)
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
  const zip = new JSZip()
  let count = 0
  let scale = 1

  if (code_radioValue.value === 1 || code_radioValue.value === 2) {
    if (size_radioValue.value === 1) {
      scale = 416 / 640
    } else if (size_radioValue.value === 2) {
      scale = 1
    }
  }

  let loadingInstance = ElLoading.service({
    text: '下载中...',
    background: 'rgba(0,0,0,0.8)',
    target: document.querySelector('.el-dialog'),
  })

  const d = [
    {
      Name: props.userData.name,
    },
  ]

  for (let i = 0, len = d.length; i < len; i++) {
    let blob: any = await drawCodePic(scale)
    zip.file(`${d[i].Name}-样式${code_radioValue.value}.png`, blob, {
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
        FileSaver.saveAs(blobData, `名片二维码（${count}个）${dateFormat(new Date(), 'yyyy.M.dd')}.zip`)
        loadingInstance.close()
        showModel.value = false
      }, 300)
    })
}

const showData = () => {
  code_radioValue.value = 1
  size_radioValue.value = 1
  showModel.value = true
}

defineExpose({
  showData,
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

.erCode1-box {
  .erCode1-box-item {
    display: inline-block;
    vertical-align: top;
    width: 640px;
    .erCode1-box-inner {
      .erCode1-box-con {
        position: relative;
        background: #fff;
        &.erCode1-box-con--1 {
          .erCode1-avatar-box {
            position: relative;
            width: 640px;
            height: 640px;
            &::after {
              content: '';
              position: absolute;
              left: 0;
              bottom: 0;
              opacity: 0.37;
              width: 100%;
              height: 220px;
              background-image: linear-gradient(180deg, rgba(0, 0, 0, 0) 0%, #000000 100%);
            }
            .name {
              position: absolute;
              left: 40px;
              bottom: 32px;
              font-size: 72px;
              color: #fff;
              z-index: 2;
            }
          }
          .erCode1-profile {
            height: 320px;
            padding: 40px 40px 0;
            display: flex;
            dl {
              flex: 1;
              min-width: 0;
              padding: 0;
              margin: 0;
              dt {
                font-size: 40px;
                color: #333333;
                padding: 0;
              }
              dd {
                list-style: none;
                font-size: 28px;
                color: #333333;
                margin-left: 0;
                margin-top: 24px;
                & + dd {
                  margin-top: 16px;
                }
              }
            }
            .erCode1-box-img {
              width: 180px;
              height: 180px;
              margin-top: 24px;
            }
          }
        }

        &.erCode1-box-con--2 {
          .erCode1-header {
            background-repeat: no-repeat;
            background-size: cover;
            width: 100%;
            height: 395px;
            padding-top: 72px;
            border-radius: 0 0 100% 100%/20%;
            .erCode1-avatar-box {
              position: relative;
              width: 160px;
              height: 160px;
              margin: 0 auto;
              .erCode1-avatar {
                width: 160px;
                height: 160px;
                border-radius: 50%;
              }
              .title {
                position: absolute;
                left: 50%;
                transform: translateX(-50%);
                bottom: -15px;
                background-image: linear-gradient(166deg, #6f6d6d 0%, #424242 100%);
                border-radius: 20px;
                font-size: 20px;
                color: #ffe2bd;
                min-width: 116px;
                height: 40px;
                line-height: 40px;
                text-align: center;
                font-weight: 600;
                border: 2px solid #efe2d1;
                white-space: nowrap;
                padding: 0 15px;
              }
            }
            .erCode1-title {
              margin-top: 40px;
              text-align: center;
              color: #fff;

              .brief-title {
                font-size: 32px;
              }
              .brief-desc {
                font-size: 24px;
                text-align: center;
                margin-top: 16px;
              }
            }
          }
          .erCode1-profile {
            height: 565px;
            padding-top: 106px;
            background: #fff;
            dl {
              flex: 1;
              min-width: 0;
              padding: 0;
              margin: 0;
              padding: 0;
              dt {
                padding: 0;
              }
              dd {
                list-style: none;
                font-size: 28px;
                color: #333333;
                text-align: center;
                margin-left: 0;
                & + dd {
                  margin-top: 16px;
                }
              }
            }
          }

          .erCode1-box-img {
            display: block;
            width: 180px;
            height: 180px;
            margin: 79px auto 0;
          }
        }
      }

      // .erCode1-box-label {
      //   font-size: 12px;
      // }
      // .erCode1-box-radio {
      //   margin-top: 10px;
      //   height: 72px;
      //   display: flex;
      //   align-items: center;
      //   justify-content: center;
      //   flex-direction: column;
      //   border: 1px solid #000;
      // }
    }
  }
}
</style>

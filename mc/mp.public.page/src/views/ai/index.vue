<template>
  <div class="ai_main">
    <div class="left">
      <div class="top"><img src="https://i1.mallcoo.cn/sp_mall/72i9n349-8001-4d71-9628-276b668a5884.png" /></div>
      <ul class="left_main_ul">
        <li class="left_main_li">
          <div class="label_name">礼品名称关键词</div>
          <div class="ipt_main">
            <div class="ipt_left">
              <el-icon :size="20" color="#409EFF">
                <Picture />
              </el-icon>
            </div>
            <div class="ipt_right">
              <input class="ipt" v-model="input" placeholder="请输入礼品名称关键词" />
              <div class="ipt_delete" @click="deleteIpt" v-if="input">
                <el-icon :size="12" color="#409EFF">
                  <EditPen />
                </el-icon>
                清空
              </div>
            </div>
          </div>
        </li>
        <li class="left_main_li">
          <div class="label_name">文案风格</div>
          <div class="btn_list">
            <template v-for="item in type1Obj" :key="item.Id">
              <div :class="['btn', 'doc_btn', type1 == item.Id ? 'active' : '']" @click="changeType1(item.Id)">
                <div>
                  <el-icon :size="15" :color="type1 == item.Id ? '#409EFF' : ''">
                    <Document />
                  </el-icon>
                </div>
                <div>{{ item.Name }}</div>
              </div>
            </template>
          </div>
        </li>
        <li class="left_main_li">
          <div class="label_name">标签</div>
          <div class="btn_list">
            <template v-for="item in type2Obj" :key="item.Id">
              <div :class="['btn', 'label_btn', type2 == item.Id ? 'active' : '']" @click="changeType2(item.Id)">
                <div>{{ item.Name }}</div>
              </div>
            </template>
          </div>
        </li>
        <li class="left_main_li last_main_li">
          <div class="last_main_li_d ml40">
            <div class="main_label">生成</div>
            <el-select v-model="WordNumber" class="m-2" placeholder="Select" size="large">
              <el-option v-for="item in options" :key="item" :label="item + '条'" :value="item" />
            </el-select>
          </div>
          <div class="last_main_li_d">
            <div class="main_label">字数</div>
            <el-input v-model="PageSize" class="m-2" disabled placeholder="请选择" size="large"></el-input>
          </div>
        </li>
        <li class="bottom_btn_li">
          <div class="bottom_btn" v-if="!loading" @click="fetchStream">
            <img class="bottom_btn_img"
              src="https://i1.mallcoo.cn/sp_mall/71i7n7a3-93c9-4995-8f43-94dd77393a2b.png" />{{
                textArr.length > 0 ? '继续生成' : '一键生成'
              }}
          </div>
          <div class="bottom_btn_abort bottom_btn" v-if="loading" @click="abortfetchStream">
            <img class="bottom_btn_img"
              src="https://i1.mallcoo.cn/sp_mall/7bien52d-610b-487f-b8eb-8dc1f5753808.png" />终止
          </div>
        </li>
      </ul>
    </div>
    <div class="right">
      <div class="close" @click="close">
        <el-icon :size="25">
          <Close />
        </el-icon>
      </div>
      <div v-show="textArr.length > 0 && !loading">
        <div class="content_li" v-for="(item, index) in textArr" :key="index">
          <div class="content_main">{{ item }}</div>
          <div class="tips" @click="select(item)">
            <el-icon :size="14" color="#409EFF">
              <CircleCheck />
            </el-icon>
            <span class="text">采用</span>
          </div>
        </div>
      </div>
      <div v-show="loading">
        <template v-for="(item, index) in [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]" :key="index">
          <div class="content_li" v-if="item <= WordNumber">
            <div class="content_main color_99">内容生成中...</div>
          </div>
        </template>
      </div>
      <div v-show="textArr.length == 0 && !loading" class="empty">
        <el-empty image="https://i1.mallcoo.cn/sp_mall/77i1nb1e-d447-4ca1-a09a-cf2b3117630c.png"
          description=" "></el-empty>
        <div class="text_d1">请输入礼品名称关键词， <br />选择文案风格和标签智能生成礼品名称</div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onBeforeUnmount, ref } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
let $route = useRoute()
let input = ref('')
let deleteIpt = () => {
  input.value = ''
}
let type1 = ref(0)
let changeType1 = (type: number) => {
  type1.value = type
}
let type2 = ref(0)
let changeType2 = (type: number) => {
  type2.value = type
}
let PageSize = ref(22),
  WordNumber = ref(6)
let options = ref([1, 2, 3, 4, 5, 6, 7, 8, 9, 10])
//监听父页面传参
let handleMessage = (e: { data: { type: string; data: any } }) => {
  let { type, data } = e.data
  if (type == 'mp-ai-input') {
    input.value = data.key
  }
}
window.addEventListener('message', handleMessage)
onBeforeUnmount(() => {
  window.removeEventListener('message', handleMessage)
})
getConfig()
//风格和标签数据对象
let type1Obj = ref([]),
  type2Obj = ref([])
//获取配置
async function getConfig () {
  const formData = new URLSearchParams()
  formData.append('MallId', $route.query.mallId)
  fetch(`${process.env.VUE_APP_GIFT}mp/gift/AIGC/GetAIGCConfig`, {
    mode: 'cors',
    credentials: 'include',
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    body: formData.toString(),
  }).then((response) => {
    response.json().then((d) => {
      if (d.m == 1) {
        type1Obj.value = d.d.CopywritingStyles
        type2Obj.value = d.d.Labels
      }
    })
  })
}
//终止
const abortfetchStream = () => {
  loading.value = false
}
//生成
let text = ref(''),
  textArr = ref<Array<string>>([]),
  loading = ref(false)
const fetchStream = async () => {
  if (loading.value) return

  if (!input.value) {
    ElMessage.error('请输入关键词')
    return false
  }
  loading.value = true
  text.value = ''
  let postData = {
    MallId: $route.query.mallId,
    Keyword: input.value,
    CopywritingStyle: type1.value,
    Label: type2.value,
    WordNumber: PageSize.value,
    PageSize: WordNumber.value,
  }
  let formData1 = new URLSearchParams()
  formData1.append('MallId', postData.MallId)
  formData1.append('Keyword', postData.Keyword)
  formData1.append('CopywritingStyle', postData.CopywritingStyle)
  formData1.append('Label', postData.Label)
  formData1.append('WordNumber', postData.WordNumber)
  formData1.append('PageSize', postData.PageSize)
  const options = {
    mode: 'cors',
    method: 'POST',
    credentials: 'include',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    body: formData1.toString(),
  }

  const response = await fetch(`${process.env.VUE_APP_GIFT}mp/gift/AIGC/GetCopywriting`, options)
  const reader = response?.body?.getReader()
  try {
    if (loading.value) {
      while (true) {
        const { value, done } = await reader?.read()
        if (done) {
          loading.value = false
          textArr.value = text.value.split(/\n/g)
          break // 读取完毕
        } else {
          console.log('开始输出数据了')
          var textRaw = decodeURIComponent(new TextDecoder().decode(value))
          var textList = JSON.parse('[' + textRaw.replaceAll('}{"m"', '},{"m"') + ']')

          for (var i = 0; i < textList.length; i++) {
            console.log('分割完成，开始循环输出单条数据')
            console.log(textList[i])
            text.value += textList[i].d.Choices[0].Text
          }
        }
      }
    }
  } catch (err) {
    loading.value = false
  }
}
let select = async (text: string) => {
  if (textArr.value.length > 1) {
    text = text.slice(2)
  }
  window.parent.postMessage(
    {
      type: 'mp-ai-ouput',
      data: text,
    },
    '*'
  )
}
let close = () => {
  window.parent.postMessage(
    {
      type: 'mp-ai-close',
      data: '',
    },
    '*'
  )
}
</script>
<style lang="scss" scoped>
.ipt {
  border: none;
  font-size: 14px;
  color: #929db3;
  background: transparent !important;
}

.ipt:focus {
  outline: none;
}

.ai_main {
  display: flex;
  height: 100vh;
  background: #f8f8f8;

  .left {
    height: 100%;
    flex: 0 0 320px;
    background: #ffffff;
    border-radius: 12px 0px 0px 12px;

    .top {
      padding: 16px;
      display: flex;
      justify-content: center;

      img {
        width: 72px;
      }
    }

    .left_main_ul {
      border-top: 0.5px solid rgba(0, 0, 0, 0.1);
      padding: 12px;

      .left_main_li {
        margin-bottom: 16px;

        .label_name {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #000000;
          letter-spacing: 0;
          font-weight: 400;
          margin-bottom: 7px;
        }

        .ipt_main {
          display: flex;
          width: 296px;
          height: 62px;
          background-image: linear-gradient(135deg, #fbfcff 0%, #f1f8ff 100%);
          border-radius: 6px;
          padding: 6px;
          align-items: center;
          position: relative;

          .ipt_left {
            width: 50px;
            height: 50px;
            background: #dcecfd;
            border-radius: 8px;
            display: flex;
            align-items: center;
            justify-content: center;
          }

          .ipt_right {
            margin-left: 8px;

            .ipt {
              font-size: 14px;
              color: #000000;
            }

            .ipt_delete {
              font-size: 11px;
              color: #409eff;
              letter-spacing: 0;
              text-align: center;
              cursor: pointer;
              font-weight: 500;
              position: absolute;
              right: 12px;
              bottom: 12px;
              display: flex;
              align-items: center;
              justify-content: center;
            }
          }
        }

        .btn_list {
          display: flex;
          align-items: center;
          // justify-content: space-between;
        }

        .doc_btn {
          width: 60px;
          height: 60px;
          margin-right: 16px;
        }

        .label_btn {
          width: 62px;
          height: 32px;
          margin-right: 14px;
        }

        .btn {
          background: #f7fbfe;
          border-radius: 6px;
          display: flex;
          font-family: PingFangSC-Medium;
          font-size: 10px;
          color: #000;
          letter-spacing: 0;
          align-items: center;
          justify-content: center;
          flex-direction: column;
          font-weight: 500;
          background: #f7fbfe;
        }

        .active {
          border: 1px solid rgba(64, 158, 255, 1);
          color: #409eff;
        }
      }

      .last_main_li {
        display: flex;

        .last_main_li_d {
          margin-top: 18px;
          display: flex;
          align-items: center;
          font-size: 12px;
          color: #666666;

          .main_label {
            padding: 12px;
            width: 80px;
            height: 40px;
            text-align: center;
            border: 0.5px solid rgba(229, 229, 229, 1);
            border-radius: 6px;
            border-right: none;
            margin-right: -6px;
          }
        }

        .ml40 {
          margin-right: 14px;
        }
      }
    }
  }

  .right {
    flex: 1;
    height: 90%;
    overflow: auto;
  }
}

.bottom_btn_li {
  margin-top: 20px;

  .bottom_btn {
    background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
    border-radius: 6px;
    width: 296px;
    height: 40px;
    text-align: center;
    display: flex;
    align-items: center;
    justify-content: center;
    color: #fff;
    font-size: 14px;
    font-weight: 500;
    cursor: pointer;

    .bottom_btn_img {
      width: 16px;
      margin-right: 5px;
    }
  }

  .bottom_btn_abort {
    background-image: linear-gradient(90deg, #ec977d 0%, #f76666 100%);
    border-radius: 6px;
  }
}

.right {
  margin: 53px 12px;

  .content_li {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 23px 13px;
    background: #ffffff;
    box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.08);
    border-radius: 8px;
    margin-bottom: 16px;

    .tips {
      display: flex;
      align-items: center;
      color: #409eff;
      cursor: pointer;

      .text {
        margin-left: 4px;
      }
    }

    .content_main {
      font-family: PingFangSC-Regular;
      font-size: 14px;
      color: #000000;
      letter-spacing: 0;
      font-weight: 400;
    }
  }
}

.empty {
  position: relative;

  .text_d1 {
    position: absolute;
    text-align: center;
    font-family: PingFangSC-Regular;
    font-size: 14px;
    color: #666666;
    letter-spacing: 0;
    text-align: center;
    font-weight: 400;
    left: 50%;
    transform: translateX(-50%);
    top: 180px;
  }
}

.color_99 {
  color: #999 !important;
}

.close {
  position: absolute;
  top: 10px;
  right: 10px;
}
</style>

<template>
  <el-drawer v-model="drawer" custom-class="service-el-draw" :direction="direction" :withHeader="false" :modal="false" destroy-on-close @closed="closeHandle">
    <div class="draw-title">
      <div>
        <span v-show="!isShowDetail">帮助及说明</span>
        <span v-show="isShowDetail" @click="backHandle" style="cursor: pointer">
          <el-icon><ArrowLeft /></el-icon>
          返回帮助
        </span>
      </div>
      <div>
        <span class="draw-close" @click="closeHandle" style="cursor: pointer">
          <el-icon :size="18"><Close /></el-icon>
        </span>
      </div>
    </div>
    <div class="publicservice-con" v-show="!isShowDetail" :style="styleobj">
      <div class="publicservice-item">
            <!-- <svg-icon icon-class="icon-service"></svg-icon> -->
        <!-- <div class="service-title mg-b-15"><span>客服咨询</span><span class="service-time mg-l-10">工作日9：00-18：00</span></div>
        <el-link :href="ServiceUrl" target="_blank" :underline="false">
          <el-button type="primary" plain round size="small">
            <i class="piconfont picon-icon-service"></i>
            <span class="mg-l-5">客服小鹿</span>
          </el-button>
        </el-link> -->
        <div class="service-ques" v-if="mdData.problemList.list.length">
          <p class="ques-title mg-t-15">常见问题：</p>
          <p class="ques-item mg-t-5" v-for="(item, index) in mdData.problemList.list" :key="index">
            <el-link type="primary" target="_blank" @click="viewDetailHandle(index, 'problemList')">{{ item.title }}</el-link>
          </p>
        </div>
      </div>
      <div class="publicservice-item" v-if="mdData.instructionList.list.length">
        <div class="service-title mg-b-15">
          <span>{{ mdData.instructionList.name }}</span>
        </div>
        <div class="service-ques">
          <template v-for="(item, index) in mdData.instructionList.list" :key="index">
            <p class="ques-item ques-folder mg-t-10 mg-b-10" v-if="item.category == 'folder'">{{ item.title }}</p>
            <p class="ques-item mg-t-5" v-else>
              <el-link type="primary" target="_blank" @click="viewDetailHandle(index, 'instructionList')">{{ item.title }}</el-link>
            </p>
          </template>
        </div>
      </div>
      <div class="publicservice-item" v-if="mdData.opercaseList.list.length">
        <div class="service-title mg-b-15">
          <span>{{ mdData.opercaseList.name }}</span>
        </div>
        <div class="service-ques">
          <template v-for="(item, index) in mdData.opercaseList.list" :key="index">
            <p class="ques-item ques-folder mg-t-10 mg-b-10" v-if="item.category == 'folder'">{{ item.title }}</p>
            <p class="ques-item mg-t-5" v-else>
              <el-link type="primary" target="_blank" @click="viewDetailHandle(index, 'opercaseList')">{{ item.title }}</el-link>
            </p>
          </template>
        </div>
      </div>
    </div>
    <div class="publicservice-detail" v-show="isShowDetail" :style="styleobj">
      <v-md-editor ref="previewref" :model-value="mdContent" mode="preview" />
    </div>
  </el-drawer>
</template>
<script lang="ts">
import { defineComponent, onMounted, ref, reactive, watch } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { ArrowLeft, Close } from '@element-plus/icons'
import { getMiniAppList, getRelatedList } from '@/api/service'
import _ from 'lodash'
export default defineComponent({
  components: {
    ArrowLeft,
    Close,
  },
  setup() {
    const store = useStore()
    const router = useRouter()
    let drawtitle = ref('帮助及说明')
    let styleobj = ref({ height: window.innerHeight - 65 + 'px', overflowY: 'scroll' })
    let direction = ref('rtl')
    let ServiceUrl = ref('')
    let PageUrl = ref('')
    let mdData: any = reactive({
      problemList: { list: [] },
      instructionList: { list: [] },
      opercaseList: { list: [] },
    })
    let mdContent = ref('')
    let drawer = ref(false)
    let isShowDetail = ref(false)

    const postMessage = (data: object) => {
      window.parent.postMessage(
        {
          type: 'mp-servicemessage',
          fromSource: data,
        },
        '*'
      )
    }

    const closeHandle = () => {
      drawer.value = false
      isShowDetail.value = false
      postMessage({ isShow: false })
    }

    const getRelated = () => {
      //let url = 'https://mp-t.mallcoo.cn/a/brand/brand'
      let url = PageUrl.value
      getRelatedList({ url }).then((res) => {
        let { m, d = [] } = res
        if (m == 1) {
          mdData.instructionList = d.find((item: any) => item.majorType == 2)
          mdData.problemList = d.find((item: any) => item.majorType == 4)
          mdData.opercaseList = d.find((item: any) => item.majorType == 3)
        }
      })
    }

    const getPageMessage = () => {
      window.addEventListener('message', (e) => {
        let { type, fromSource } = e.data
        if (type == 'mp-pagedocmessage') {
          let { isShow, CustomerServiceUrl, PageUrl: url } = fromSource
          drawer.value = isShow
          if (CustomerServiceUrl) {
            ServiceUrl.value = CustomerServiceUrl
          }

          if (url) {
            PageUrl.value = url
          }
        }
      })
    }
    const viewDetailHandle = (index: number, ptype: string) => {
      //1.产品更新；2.使用说明；3.运营案例；4.常见问题 5.api文档

      mdContent.value = mdData[ptype]['list'][index].content
      isShowDetail.value = true
      // let mallID = store.getters.mallId
      // router.push({
      //   name: 'ServiceDetail',
      //   query: { mallID },
      // })
    }
    const backHandle = () => {
      isShowDetail.value = false
    }

    const getMiniApp = () => {
      let { mallId } = (store as any).getters
      let data = { mallId }
      getMiniAppList(data).then((res) => {})
    }

    ;(window as any).helpCloseHandle = closeHandle

    onMounted(() => {
      // console.log('mounted', (window as any).helpCloseHandle)
      getPageMessage()
      window.onresize = _.debounce(() => {
        styleobj.value.height = `${window.innerHeight - 65}px`
      }, 200)

      //getMiiApp()
    })

    watch(
      () => drawer.value,
      (newLen, oldLen) => {
        if (drawer.value) {
          getRelated()
        }
      },
      { deep: true }
    )

    return {
      styleobj,
      ServiceUrl,
      drawtitle,
      isShowDetail,
      direction,
      drawer,
      mdData,
      mdContent,
      closeHandle,
      viewDetailHandle,
      backHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
.vuepress-markdown-body blockquote,
.vuepress-markdown-body details,
.vuepress-markdown-body dl,
.vuepress-markdown-body ol,
.vuepress-markdown-body p,
.vuepress-markdown-body pre,
.vuepress-markdown-body table,
.vuepress-markdown-body ul {
  margin-top: 0;
  margin-bottom: 16px;
}
.draw-title {
  display: flex;
  justify-content: space-between;
  padding: 23px 20px;
  font-family: PingFangSC-Medium;
  font-size: 18px;
  color: #444444;
  line-height: 14px;
  font-weight: 500;
  border-bottom: 1px solid #e9ecef;
  .draw-close {
    color: #000;
  }
}
.publicservice-con {
  padding: 0px 20px;
  .service-title {
    display: flex;
    align-items: center;
    font-size: 26px;
    color: #303133;
  }
  .ques-folder {
    color: #606266;
  }
  .service-time {
    color: #606266;
    font-size: 16px;
  }
  .service-ques {
    .ques-title {
      font-family: PingFangSC-Regular;
      font-size: 16px;
      color: #606266;
      font-weight: 400;
    }
    .ques-folder {
      font-size: 16px;
    }
    .ques-item {
      :deep(.el-link) {
        font-size: 16px;
      }
    }
  }
  .publicservice-item {
    padding: 30px 0px;
    border-bottom: 1px solid #e9ecef;
    &:last-child {
      border-bottom: 0 none;
    }
  }
}
</style>

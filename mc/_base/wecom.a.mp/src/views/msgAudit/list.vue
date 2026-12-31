<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <div>
          {{ $route.meta.title }}
          <span @click="handleRefresh" style="cursor: pointer; color: #999"
            ><el-icon :class="{ 'is-loading': isLoading }" style="margin-left: 5px; font-size: 16px; vertical-align: text-bottom; user-select: none"
              ><Refresh /></el-icon
            >更新</span
          >
        </div>
      </div>
      <div class="mg-search-box">
        <el-form ref="formDataRef" :model="formData" label-width="100px" size="large">
          <el-row class="session-wrapper" :gutter="10">
            <el-col :span="6">
              <div class="session-content">
                <div class="head-box">
                  <div class="title">客户联系人</div>
                  <div class="search-bar">
                    <el-select class="search-control" v-model="formData.searchUserId" @change="handleSearchList" filterable clearable style="width: 100%">
                      <el-option v-for="(item, index) in optionsUser" :label="item.name" :value="item.id" :key="index"></el-option>
                    </el-select>
                  </div>
                </div>
                <div class="session-box">
                  <div class="session-list">
                    <div
                      class="item"
                      @click="handleClickItem(item.id, 'userId')"
                      :class="{ active: item.id === formData.userId }"
                      v-for="(item, index) in userList"
                      :key="index"
                    >
                      {{ item.name }}
                    </div>
                  </div>
                  <!-- 暂无数据 -->
                  <div v-if="!userList.length" class="no-session-data">暂无数据</div>
                </div>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="session-content">
                <div class="head-box">
                  <div class="title">
                    会话对象&nbsp;&nbsp;<el-select
                      v-model="formData.type"
                      style="width: 140px; max-width: 100%"
                      @change="handleChangeType"
                      :disabled="!formData.userId"
                    >
                      <el-option v-for="(item, index) in optionsType" :label="item.name" :value="item.id" :key="index"></el-option>
                    </el-select>
                  </div>
                  <div class="search-bar">
                    <el-input
                      class="search-control"
                      style="width: 100%"
                      v-model="formData.keyWord"
                      placeholder="请输入搜索内容"
                      clearable
                      :disabled="!formData.userId"
                      @clear="handleSearchSubList"
                    >
                      <template #append> <el-button @click="handleSearchSubList" :icon="Search" /> </template>
                    </el-input>
                  </div>
                </div>

                <div class="session-box">
                  <div class="session-list">
                    <div
                      class="item"
                      @click="handleClickItem(item.id)"
                      :class="{ active: item.id === formData.targetId, hasPic: formData.type == 1 }"
                      v-for="(item, index) in sub.list"
                      :key="index"
                    >
                      <img v-if="formData.type === 1" :src="item.headImg" width="40" height="40" />
                      {{ item.name }}
                    </div>
                  </div>

                  <!-- 加载更多 -->
                  <el-button
                    v-if="sub.list.length && !sub.isOver"
                    :loading="sub.loading"
                    type="primary"
                    size="default"
                    style="display: block; margin: 15px auto"
                    @click="getSubData(false)"
                    >{{ sub.loading ? '加载中' : '点击加载更多' }}</el-button
                  >

                  <!-- 暂无数据 -->
                  <div v-if="sub.pageIndex === 1 && !sub.list.length" class="no-session-data">暂无数据</div>
                </div>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="session-content">
                <div class="head-box">
                  <div class="title">会话内容</div>
                  <div class="search-bar">
                    <el-select
                      class="search-control"
                      style="width: 140px; max-width: 100%; margin-right: 10px"
                      v-model="formData.msgtype"
                      clearable
                      @change="handleSearchThirdList"
                      placeholder="会话格式"
                      :disabled="!formData.userId || !formData.targetId"
                    >
                      <el-option v-for="(item, index) in optionsMsgType" :label="item.name" :value="item.id" :key="index"></el-option>
                    </el-select>
                    <el-date-picker
                      class="search-control"
                      style="width: 400px; max-width: 100%; margin-top: 10px; vertical-align: middle"
                      v-model="addTimeData"
                      type="datetimerange"
                      format="YYYY-MM-DD HH:mm:ss"
                      value-format="YYYY-MM-DD HH:mm:ss"
                      range-separator="-"
                      start-placeholder="开始时间"
                      end-placeholder="结束时间"
                      clearable
                      :disabled="!formData.userId || !formData.targetId"
                      @change="handleSearchThirdList"
                    />
                    <!-- <el-input class="search-control" style="width: 250px; max-width: 100%" v-model="formData.keys" placeholder="会话关键词" clearable /> -->
                  </div>
                </div>
                <div id="thirdListWrapper" class="session-box">
                  <!-- 加载更多 -->
                  <el-button
                    v-if="third.list.length && !third.isOver"
                    :loading="third.loading"
                    type="primary"
                    size="default"
                    style="display: block; margin: 15px auto"
                    @click="getThirdData(false)"
                    >{{ third.loading ? '加载中' : '点击加载更多' }}</el-button
                  >

                  <div class="message-list">
                    <div
                      class="message-item"
                      :class="{ 'message-item--right': item.from === formData.userId }"
                      v-for="(item, index) in third.list"
                      :key="index"
                    >
                      <img class="avatar" :src="item.headImg" width="40" height="40" />
                      <div class="content">
                        <div class="name">{{ item.name }}</div>
                        <div class="time">{{ item.sendTime }}</div>
                        <div class="message">
                          <div class="message-inner">
                            <div class="messge-text" v-if="item.msgtype === 'text'">
                              <span v-if="item.text" v-html="item.text.content"></span>
                            </div>
                            <div class="messge-text" v-else-if="item.msgtype === 'image'">
                              <el-image
                                v-if="item.file"
                                class="img"
                                style="height: 150px"
                                :src="item.file.fileUrl"
                                :zoom-rate="1.2"
                                :max-scale="7"
                                :min-scale="0.2"
                                :preview-src-list="[item.file.fileUrl]"
                                :initial-index="0"
                                fit="cover"
                              />
                            </div>
                            <div class="messge-text" v-else-if="item.msgtype === 'video'">
                              <video v-if="item.file" :src="item.file.fileUrl" controls muted width="300" preload="auto"></video>
                            </div>
                            <div class="messge-text" v-else-if="item.msgtype === 'voice'">
                              <audio v-if="item.file" :src="item.file.fileUrl" controls width="100" preload="auto"></audio>
                            </div>
                            <div class="messge-text" v-else>不支持展示的消息类型</div>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>

                  <!-- 暂无数据 -->
                  <div v-if="third.pageIndex === 1 && !third.list.length" class="no-session-data">暂无数据</div>
                </div>
              </div>
            </el-col>
          </el-row>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { FormInstance, FormRules } from 'element-plus'
import { Fries, Refresh, Search } from '@element-plus/icons-vue'
import { getMsgAuditListApi, getMsgAuditChatTargetListApi } from '@/api/wecom/msgAudit'
import { getConcatDownListApi } from '@/api/wecom/community'
import parsingEmoji from '@/utils/emjoy/parsingEmoji'

const route = useRoute()

const mallID = ref(route.query.mallID || 0)
const isLoading = ref(false)

const sub: any = reactive({
  pageIndex: 1,
  pageSize: 10,
  isOver: false,
  loading: false,
  list: [],
})

const third: any = reactive({
  pageIndex: 1,
  pageSize: 10,
  isOver: false,
  loading: false,
  list: [],
})

const userList: any = ref([])

const formDataRef = ref<FormInstance>()
const formData = reactive({
  searchUserId: '',
  keyWord: '',
  type: 1, // 客户1，客户群 2，员工3
  userId: '',
  targetId: '',
  endTime: '',
  startTime: '',
  msgtype: '', // 消息类型
  // keys: '',
})

const addTimeData = computed({
  get() {
    if (formData.startTime && formData.endTime) {
      return [formData.startTime, formData.endTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      formData.startTime = value[0]
      formData.endTime = value[1]
    } else {
      formData.startTime = ''
      formData.endTime = ''
    }
  },
})

const optionsType: any = reactive([
  {
    id: 1,
    name: '客户',
  },
  {
    id: 2,
    name: '客户群',
  },
  {
    id: 3,
    name: '员工',
  },
])

const optionsMsgType: any = reactive([
  {
    id: 'text',
    name: '文本',
  },
  {
    id: 'image',
    name: '图片',
  },
  {
    id: 'video',
    name: '视频',
  },
  {
    id: 'voice',
    name: '语音',
  },
])

const optionsUser: any = reactive([])

const handleClickItem = (id: any, data?: string) => {
  if (data === 'userId') {
    if (formData.userId && formData.userId === id) return
    formData.userId = id
    // 重置状态
    resetStatus()
    getSubData(true)
  } else {
    formData.targetId = id
    getThirdData(true)
  }
}

const handleRefresh = () => {
  isLoading.value = true

  getList()

  if (formData.userId) {
    getSubData(true)
  }

  if (formData.targetId) {
    getThirdData(true)
  }

  setTimeout(() => {
    isLoading.value = false
  }, 2000)
}

const getList = async (isFirst = false) => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res?.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    if (isFirst) {
      Object.assign(optionsUser, result)
    } else {
      if (formData.searchUserId) {
        const filterResult = result.filter((item: any) => item.id === formData.searchUserId)
        userList.value = filterResult
      } else {
        userList.value = result
      }
    }
  }
}

const resetStatus = () => {
  formData.targetId = ''

  // 清空二级
  sub.list = []
  sub.pageIndex = 1
  sub.isOver = false
  formData.keyWord = ''

  // 清空三级
  third.list = []
  third.pageIndex = 1
  third.isOver = false
  formData.startTime = ''
  formData.endTime = ''

  // 重置消息类型
  formData.msgtype = ''
}

const handleSearchList = () => {
  // 重置状态
  if (formData.userId) {
    resetStatus()
  }
  // 清空搜索列表
  formData.userId = ''
  getList()
}

const handleSearchSubList = () => {
  getSubData(true)
}

const handleSearchThirdList = () => {
  getThirdData(true)
}

const getSubData = async (first: any = false) => {
  // 首次加载
  if (first) {
    sub.isOver = false
    sub.loading = false
    sub.pageIndex = 1
    sub.list = []
  }

  if (sub.isOver || sub.loading) return
  sub.loading = true

  // 搜索客户、客户群
  const res: any = await getMsgAuditChatTargetListApi({
    mallId: mallID.value,
    type: formData.type,
    keyWord: formData.keyWord,
    userId: formData.userId,
    pageSize: sub.pageSize,
    pageIndex: sub.pageIndex,
  })
  if (res?.bizCode === 1 && res.data?.data) {
    const result = res.data.data
    result.forEach((item: any) => {
      if (!item.headImg) {
        item.headImg = '/@pic/sp_mall/71l6094d-c970-40a5-920a-e4e77352dd2b.jpg'
      }
    })
    if (result.length) {
      if (first) {
        sub.list = [...result]
      } else {
        sub.list.push(...result)
      }
      if (result.length < sub.pageSize) {
        sub.isOver = true
      } else {
        sub.pageIndex++
      }
    } else {
      if (sub.pageIndex === 1) {
        sub.list = []
      }
      sub.isOver = true
    }
  }
  sub.loading = false
}

const getThirdData = async (first: any = false) => {
  // 首次加载
  if (first) {
    third.isOver = false
    third.loading = false
    third.pageIndex = 1
    third.list = []
  }

  // 记录加载元素初次滚动条
  await nextTick()
  const ele: any = document.getElementById('thirdListWrapper')
  const beforeScrollHeight = ele.scrollHeight

  if (third.isOver || third.loading) return
  third.loading = true

  const res: any = await getMsgAuditListApi({
    mallId: mallID.value,
    pageSize: third.pageSize,
    pageIndex: third.pageIndex,
    type: formData.type,
    userId: formData.userId,
    startTime: formData.startTime,
    endTime: formData.endTime,
    targetId: formData.targetId,
    msgtype: formData.msgtype,
  })

  if (res?.bizCode === 1 && res.data?.data) {
    let result: any = res.data.data
    result.forEach((item: any) => {
      if (item.msgtype === 'text') {
        if (item.text && item.text.content) {
          item.text.content = parsingEmoji(item.text.content)
        }
      }
      if (!item.headImg) {
        item.headImg = '/@pic/sp_mall/70k9r957-9a22-4995-92b0-e8a99e99d067.png'
      }
    })
    if (result.length) {
      const reverseResult = result.reverse() // 倒序排
      if (first) {
        third.list = [...reverseResult]
      } else {
        third.list.unshift(...reverseResult) // 插到顶部
      }
      if (result.length < third.pageSize) {
        third.isOver = true
      } else {
        third.pageIndex++
      }
    } else {
      if (third.pageIndex === 1) {
        third.list = []
      }
      third.isOver = true
    }
  }
  third.loading = false

  // 滚动到底部
  await nextTick()
  const eleHeight = ele.scrollHeight - beforeScrollHeight
  const boxTop = eleHeight % ele.clientHeight
  ele.scrollTop = eleHeight + (boxTop > 30 ? 30 : boxTop - 30)
}

const handleChangeType = (value: any) => {
  // 清空二级搜索状态
  formData.targetId = ''
  formData.keyWord = ''

  // 重置三级
  third.isOver = false
  third.pageIndex = 1
  third.list = []

  getSubData(true)
}

onMounted(() => {
  getList(true)
  getList()
})
</script>

<style lang="scss">
@import '@/styles/emjoy.scss';
</style>

<style lang="scss" scoped>
.head-box {
  padding: 20px;
  min-height: 110px;
  .title {
    font-size: 14px;
    font-weight: 500;
    height: 40px;
    line-height: 40px;
  }
  border-bottom: 1px solid #ddd;
}

.search-control {
  margin-top: 10px;
}

.session-wrapper {
  min-height: 100vh;
  padding: 20px;
}

.search-bar {
  white-space: nowrap;
  overflow-x: hidden;
}

.session-content {
  border: 1px solid #ddd;
}

.session-box {
  height: calc(100vh - 330px);
  overflow-y: auto;
}

.session-list {
  .item {
    font-size: 14px;
    padding: 20px;
    word-break: break-all;
    cursor: pointer;
    &.active {
      background: #f4f4f4;
      color: var(--el-color-primary);
    }
    &.hasPic {
      display: flex;
      align-items: center;
      padding: 10px 20px;
      font-size: 14px;
      cursor: pointer;
      img {
        margin-right: 10px;
      }
    }
  }
}

.message-list {
  .message-item {
    padding: 10px 20px;
    display: flex;
    & + .message-item {
      margin-top: 10px;
    }
    &.message-item--right {
      flex-direction: row-reverse;
      text-align: right;
      .message {
        margin-left: auto;
      }
    }
    .avatar {
      width: 40px;
      height: 40px;
    }
    .content {
      flex: 1;
      min-width: 0;
      padding: 0 10px;
      .name {
        font-size: 12px;
        color: #000;
        padding: 10px 0;
      }
      .time {
        font-size: 12px;
        color: #999;
      }
      .message {
        margin-top: 10px;
        max-width: 44%;
        .message-inner {
          display: inline-block;
          border-radius: 10px;
          background: #f4f4f4;
          padding: 10px;
          text-align: left;
          word-break: break-all;
          white-space: pre-line;
        }
        .messge-text {
          img {
            object-fit: contain;
            height: 150px;
          }
        }
        .messge-text {
          & + .messge-img {
            margin-top: 10px;
          }
        }
      }
    }
  }
}

.no-session-data {
  padding: 40px 0;
  text-align: center;
  color: #999;
}
</style>

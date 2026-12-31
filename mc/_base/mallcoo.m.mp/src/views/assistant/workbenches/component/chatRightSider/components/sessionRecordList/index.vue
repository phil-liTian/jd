<!--
 * @Author: phil
 * @Date: 2025-07-16 15:26:08
 * @Description: 会话记录列表组件
-->
<template>
  <div class="session-container">
    <!-- <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="sessionForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="12">
              <el-form-item label="用户ID：" prop="userId">
                <el-input class="wd-320" v-model="sessionForm.userId" clearable placeholder="请输入用户ID" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="会员卡号：" prop="memberCardNo">
                <el-input class="wd-320" v-model="sessionForm.memberCardNo" clearable placeholder="请输入会员ID" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="12">
              <el-form-item label="手机号：" prop="mobile">
                <el-input class="wd-320" v-model="sessionForm.mobile" clearable placeholder="手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="用户名称：" prop="name">
                <el-input class="wd-320" v-model="sessionForm.mobile" clearable placeholder="名称" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <i class="el-icon-search"></i>
              查询
            </el-button>
          </el-form-item>
        </el-form>
      </div>

      <component ref="childRef" :is="renderDynamicComponent" :sessionForm="sessionForm" />
    </div> -->

    <iframe src="https://mp-t.mallcoo.cn/a/assistant/sessionrecording?mallID=12392" frameborder="0"></iframe>
  </div>
</template>

<script>
import cardlist from "./components/cardList.vue"
import dayjs from "dayjs"
// import { getSeatListApi, exportSessionList } from "@/api/assistant" // 假设这是API导入

export default {
  name: "SessionRecordList",
  components: {
    cardlist,
  },
  data() {
    return {
      mallID: this.$route.query.mallID || "0",
      renderDynamicComponent: "cardlist",
      sessionForm: {
        kfId: "",
        userId: "",
        memberCardNo: "",
        scene: 1,
        mallId: this.$route.query.mallID || "0",
        beginTime: "",
        endTime: "",
        keywords: "",
        mobile: "",
        chatWithKf: "",
        sessionId: null,
      },
      optionsReception: [],
      optionsScene: [
        {
          id: 1,
          name: "消费助手",
        },
        {
          id: 2,
          name: "客服助手",
        },
      ],
      addTimeValue: [],
    }
  },
  computed: {
    addTimeValueComputed: {
      get() {
        if (this.sessionForm.beginTime && this.sessionForm.endTime) {
          return [this.sessionForm.beginTime, this.sessionForm.endTime]
        }
        return []
      },
      set(value) {
        if (value && value.length) {
          this.sessionForm.beginTime = dayjs(value[0]).format("YYYY-MM-DD 00:00:00")
          this.sessionForm.endTime = dayjs(value[1]).format("YYYY-MM-DD 23:59:59")
        } else {
          this.sessionForm.beginTime = ""
          this.sessionForm.endTime = ""
        }
      },
    },
  },
  watch: {
    // "sessionForm.scene": {
    //   handler: async function() {
    //     this.sessionForm.kfId = ""
    //     await this.$nextTick()
    //     this.getUserListByMid()
    //   },
    //   immediate: true,
    // },
  },
  methods: {
    // 获取时间范围
    getPreMonthDay() {
      const currentDate = dayjs().format("YYYY-MM-DD 23:59:59")
      const oneMonthAgoDate = dayjs()
        .subtract(1, "month")
        .add(1, "day")
        .format("YYYY-MM-DD 00:00:00")
      this.addTimeValue = [oneMonthAgoDate, currentDate]
      this.sessionForm.beginTime = oneMonthAgoDate
      this.sessionForm.endTime = currentDate
    },
    // 获取关联账号/接待员
    // async getUserListByMid() {
    //   try {
    //     const res = await getSeatListApi({
    //       mallId: this.mallID,
    //       scene: this.sessionForm.scene,
    //       pageIndex: 1,
    //       pageSize: 5000,
    //     })
    //     if (res.bizCode === 1) {
    //       this.optionsReception = res?.data ? res.data.data : []
    //     }
    //   } catch (error) {
    //     console.error("获取坐席失败：", error)
    //   }
    // },
    // 查询
    handleSearch() {
      // this.$refs.childRef.getCustomerList(true)
    },
  },
  created() {
    // this.getUserListByMid()
    this.getPreMonthDay()
  },
  mounted() {
    // this.$refs.childRef.getCustomerList(true)
  },
}
</script>

<style lang="scss" scoped>
.session-container {
  width: 100%;
  height: 100%;
  iframe {
    width: 100%;
    height: 100%;
  }
}
</style>

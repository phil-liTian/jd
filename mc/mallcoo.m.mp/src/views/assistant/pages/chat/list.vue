<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2024-04-08 16:20:10
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-04-10 17:55:40
-->
<template>
  <div class="main">
    <div class="top top_main">
      <div class="input_main">
        <input class="serach_input" v-model="keyWord" placeholder="请输入用户昵称进行搜索" placeholder-class="input-placeholder" />
        <div @click="serachList" :class="['serach', keyWord ? 'active' : '']">搜索</div>
      </div>
      <div class="bottom_main">
        <div class="bottom_main_left">共计{{ total }}条会话记录</div>
        <div class="bottom_main_right" @click="popStatus = true">
          <img src="https://i1.mallcoo.cn/sp_mall/78o3w7f7-af39-48f9-8c0f-81bd3210ea82.png" alt="" />筛选
        </div>
      </div>
    </div>
    <!-- 聊天记录列表 -->
    <div class="chat_history">
      <scrollView :isLoadingMore="isLoadingMore" ref="scrollView" :total="total" style="height: calc(100vh - 118px);" :hasMore="hasMore" @loadMore="loadMore">
        <div class="chat_history_list" @click="toChat(item)" v-for="(item, index) in chatList" :key="index">
          <div class="chat_history_list_top">
            <div class="chat_history_list_top_left">
              <div class="line"></div>
              <div class="chat_history_list_top_left_id">ID：{{ item.sessionId }}</div>
            </div>
            <div class="chat_history_list_top_right">
              <span class="chat_history_list_item_status1" v-if="item.status == 1">接待中</span>
              <span class="chat_history_list_item_status2" v-if="item.status == 2">接待完成</span>
            </div>
          </div>
          <div class="chat_history_list_bottom">
            <div class="chat_history_list_bottom_item">
              <div class="item_left">咨询客户：</div>
              <div class="item_right">{{ item.displayName }}</div>
              <div class="item_card_title1" v-if="item.customerType == 1">&nbsp;&nbsp;@游客</div>
              <div class="item_card_title1" v-if="item.customerType == 2">&nbsp;&nbsp;@普通用户</div>
              <div class="item_card_title2" v-if="item.customerType == 3">&nbsp;&nbsp;@{{ item.mallCardName }}</div>
              <div class="item_card_title1" v-if="item.customerType == 4">&nbsp;&nbsp;@后台用户</div>
            </div>
            <div class="chat_history_list_bottom_item">
              <div class="item_left">接待客服：</div>
              <div class="item_right">{{ item.kfName }}</div>
            </div>
            <div class="chat_history_list_bottom_item">
              <div class="item_left">接待时间：</div>
              <div class="item_right">{{ item.beginTime }} - {{ item.status == 1 ? "至今" : item.endTime }}</div>
            </div>
            <div class="chat_history_list_bottom_item">
              <div class="item_left">会话组ID：</div>
              <div class="item_right">{{ item.sessionGroupId }}</div>
            </div>
          </div>
        </div>
        <div class="chat_history_list no_data" v-if="chatList.length == 0">暂无数据</div>
      </scrollView>
    </div>
    <div class="pop" v-if="popStatus">
      <div class="bg"></div>
      <div class="content">
        <div class="content_title">筛选</div>
        <div
          class="content_close"
          @click="
            popStatus = false
            findUid()
          "
        >
          <Icon name="cross" />
        </div>
        <div class="content_main">
          <div class="content_item" @click="showPicker">
            <div class="content_item_left">接待时间</div>
            <div class="content_item_right">
              <div class="content_item_righ_text">{{ dateObj.textDate }}</div>
              <Icon name="arrow" />
            </div>
          </div>
          <div class="content_item" @click="showDataPicker">
            <div class="content_item_left">客服人员</div>
            <div class="content_item_right">
              <div class="content_item_righ_text">{{ userList[userValue[0]].name }}</div>
              <Icon name="arrow" />
            </div>
          </div>
          <div class="content_item">
            <div class="content_item_left">会话组ID</div>
            <div class="content_item_right">
              <input class="serach_input" v-model="sessionGroupId" placeholder="请输入会话组ID" placeholder-class="input-placeholder" />
            </div>
          </div>
        </div>
        <div class="content_btn_list">
          <div
            class="content_btn_list_btn1"
            @click="
              popStatus = false
              findUid()
            "
          >
            取消
          </div>
          <div class="content_btn_list_btn2" @click="serachList">确定</div>
        </div>
        <!-- <div @click="showPicker">打开日历<Icon name="arrow" /></div> -->
      </div>
    </div>
    <custom-date-picker ref="datePicker" @change="handeDateChange"></custom-date-picker>
    <customDataPicker ref="dataPicker" :value="userValue" :range="userList" rangeKey="name" @change="dataPickerChange"></customDataPicker>
  </div>
</template>

<script>
import { getSessionList, getUserList } from "@/api/assistant"
import common_ad from "@/utils/common_ad"
import customDatePicker from "@/components/custom-date-picker/custom-date-picker.vue"
import customDataPicker from "@/components/custom-data-picker/custom-data-picker.vue"
import { Icon } from "vant"
import scrollView from "./scrollView.vue"
import moment from "moment"
export default {
  data() {
    return {
      popStatus: false,
      keyWord: "",
      chatList: [],
      pageIndex: 1,
      total: 0,
      beginTime: "",
      endTime: "",
      kfId: "",
      sessionGroupId: "",
      uid: "",
      dateObj: {
        startDate: moment()
          .subtract(7, "days")
          .format("YYYY-MM-DD"),
        endDate: moment()
          .subtract(0, "days")
          .format("YYYY-MM-DD"),
        textDate: `${moment()
          .subtract(7, "days")
          .format("MM-DD")}-${moment()
          .subtract(0, "days")
          .format("MM-DD")}`,
      },
      isLoadingMore: false,
      hasMore: true,
      userList: [
        {
          name: "小王",
        },
      ],
      userValue: [0],
    }
  },
  created() {},
  mounted() {
    this.kfId = this.$route.query.kfId
    this.uid = this.$route.query.uid ? this.$route.query.uid : ""
    this.getSessionList()
    this.getUserList()
  },
  activated() {
    if (this.selfScrollTop) {
      this.$refs.scrollView.setScrollViewTop(this.selfScrollTop)
    }
  },
  components: { customDatePicker, customDataPicker, Icon, scrollView },
  methods: {
    getScrollViewTop() {
      this.selfScrollTop = this.$refs.scrollView.getScrollViewTop()
    },
    async getUserList() {
      let data = {
        mallId: this.$route.query.mallId,
      }
      let { d, e, m } = await getUserList(data)
      if (m == 1 && d && d.data) {
        this.userList = d.data
        this.findUid()
      }
    },
    findUid() {
      this.userValue = [
        this.userList.findIndex(item => {
          return item.id == this.kfId
        }),
      ]
    },
    showDataPicker() {
      this.$refs.dataPicker.show()
    },
    handeDateChange(row) {
      this.dateObj = row
    },
    dataPickerChange(row) {
      this.userValue = row
    },
    showPicker() {
      this.$refs.datePicker.show({
        startDate: this.dateObj.startDate,
        endDate: this.dateObj.endDate,
      })
    },
    serachList() {
      this.popStatus = false
      this.beginTime = this.dateObj.startDate
      this.endTime = this.dateObj.endDate
      this.kfId = this.userList[this.userValue[0]].id
      this.pageIndex = 1
      this.getSessionList(true)
    },
    toChat(item) {
      this.getScrollViewTop()
      this.$router.push({
        path: "/m/assistant/chathistory",
        query: {
          target: item.sessionGroupId,
          beginTime: encodeURIComponent(item.beginTime),
          endTime: encodeURIComponent(item.endTime),
          kfId: item.kfId,
          status: item.status,
          mallId: this.$route.query.mallId,
        },
      })
    },
    loadMore() {
      if (!this.isLoadingMore && this.hasMore) {
        this.pageIndex++
        this.getSessionList()
      }
    },
    async getSessionList(reset) {
      common_ad.showLoading({
        message: "加载中...",
        forbidClick: true,
      })
      if (this.isLoadingMore) return
      let data = {
        beginTime: this.beginTime ? this.beginTime + " 00:00:00" : "",
        endTime: this.endTime ? this.endTime + " 23:59:59" : "",
        kfId: this.kfId,
        keyWord: this.keyWord,
        lastId: this.lastId,
        pageIndex: this.pageIndex,
        pageSize: 20,
        prePageIndex: this.pageIndex - 1,
        sessionGroupId: this.sessionGroupId,
        uid: this.uid,
      }
      this.isLoadingMore = true
      let res = await getSessionList(data)
      common_ad.hideLoading()
      this.isLoadingMore = false
      if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
        if (reset) {
          this.chatList = []
        }
        if (res.d.data.data) {
          this.chatList = [...this.chatList, ...res.d.data.data]
        }
        this.total = res.d.data.totalCount
        this.hasMore = this.chatList.length < res.d.data.totalCount
      } else {
        common_ad.showToast({
          title: res.e,
        })
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.main {
  .top {
    position: relative;
    padding: 19px 16px 19px 16px;
    min-height: 137px;
    background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
    .left {
      display: flex;
      align-items: center;
      .head {
        width: 50px;
        height: 50px;
        border-radius: 4px;
        overflow: hidden;
        margin-right: 10px;
        img {
          width: 100%;
          height: 100%;
        }
      }
      .center {
        .top_text {
          display: flex;
          align-items: center;
          font-family: PingFangSC-Medium;
          font-size: 16px;
          color: #ffffff;
          letter-spacing: 0;
          font-weight: 500;
          line-height: 22px;
          .top_status {
            width: 63px;
            height: 17px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 8px;
            background: #a0ff71;
            font-family: PingFangSC-Semibold;
            font-size: 10px;
            color: #000000;
            letter-spacing: 0;
            text-align: center;
            font-weight: 600;
            margin-left: 5px;
            img {
              width: 9px;
              height: 9px;
              margin-right: 3px;
            }
          }
          .top_status2 {
            background: #ffffff;
            color: #e6a23c;
          }
          .top_status3 {
            background: #ffffff;
            color: #f56c6c;
          }
        }
        .main_bottom_text {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #ffffff;
          letter-spacing: 0;
          font-weight: 400;
          line-height: 16px;
          margin-top: 6px;
        }
      }
    }
    .right {
      width: 51px;
      height: 25px;
      position: absolute;
      right: 0;
      top: 26px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-family: PingFangSC-Medium;
      font-size: 10px;
      color: #ffffff;
      letter-spacing: 0.5px;
      line-height: 14px;
      font-weight: 500;
      background: rgba(255, 255, 255, 0.12);
      border-radius: 28px 0px 0px 28px;
      img {
        width: 10px;
        height: 10px;
        margin-right: 2.5px;
      }
    }
  }
  .tool_box {
    position: relative;
    z-index: 2;
    background: #ffffff;
    box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
    border-radius: 8px;
    margin: -30px 16px 0 16px;
    padding: 12px;
    .tool_main {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding-top: 24px;
      .tool_ul {
        font-family: PingFangSC-Regular;
        font-size: 12px;
        color: #606266;
        letter-spacing: 0;
        text-align: center;
        font-weight: 400;
        line-height: 16px;
        display: flex;
        flex-direction: column;
        align-items: center;
        img {
          margin-bottom: 4px;
          width: 26px;
          height: 26px;
        }
      }
    }
    .name {
      display: flex;
      align-items: center;
      font-family: PingFangSC-Medium;
      font-size: 14px;
      color: #333333;
      letter-spacing: 0;
      font-weight: 500;
      .line {
        width: 3px;
        height: 9px;
        background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        border-radius: 2px;
        margin-right: 7px;
      }
    }
  }
}
.chat_to_list_btn {
  background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
  border-radius: 20px;
  font-family: PingFangSC-Medium;
  font-size: 14px;
  color: #ffffff;
  letter-spacing: 0;
  text-align: center;
  font-weight: 500;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 343px;
  height: 40px;
  position: fixed;
  bottom: calc(10px + env(safe-area-inset-bottom));
  left: 50%;
  transform: translateX(-50%);
}
.pop {
  position: fixed;
  left: 0;
  top: 0;
  width: 100%;
  height: 100vh;
  z-index: 19;
  .bg {
    width: 100%;
    height: 100%;
    position: absolute;
    z-index: 5;
    left: 0;
    top: 0;
    background: rgba(0, 0, 0, 0.4);
  }
  .content {
    position: absolute;
    left: 0;
    bottom: 0;
    width: 100%;
    height: 246px;
    background: #fff;
    z-index: 7;
    padding: 16px;
    background: #ffffff;
    border-radius: 12px 12px 0px 0px;
    box-sizing: border-box;
    .title {
      font-family: PingFangSC-Medium;
      font-size: 16px;
      color: #444444;
      letter-spacing: 0;
      text-align: center;
      line-height: 16px;
      font-weight: 500;
    }
    .status_list {
      .status_li {
        margin-top: 12px;
        padding: 13px;
        background: #f5f5f5;
        border-radius: 12px;
        display: flex;
        align-items: center;
        img {
          width: 16px;
          height: 16px;
          margin-right: 8px;
        }
        .li_text {
          font-family: PingFangSC-Regular;
          font-size: 16px;
          color: #333333;
          letter-spacing: 0;
          font-weight: 400;
          line-height: 23px;
          .txt2 {
            font-family: PingFangSC-Regular;
            font-size: 12px;
            color: #999999;
            letter-spacing: 0;
            font-weight: 400;
          }
        }
      }
    }
  }
}
.main {
  .top_main {
    height: 137px;
    .input_main {
      width: 100%;
      height: 35px;
      border-radius: 17px;
      overflow: hidden;
      margin-top: 18px;
      .serach_input {
        border: none;
        width: 100%;
        padding: 0 14px;
      }
      position: relative;
      .serach {
        width: 59px;
        height: 28px;
        background: #d8d8d8;
        border-radius: 14px;
        font-size: 12px;
        color: #ffffff;
        letter-spacing: 0;
        font-weight: 500;
        display: flex;
        align-items: center;
        justify-content: center;
        position: absolute;
        top: 50%;
        transform: translateY(-50%);
        right: 4px;
      }
      .active {
        background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      }
      display: flex;
    }
  }
  .bottom_main {
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: 14px;
    color: #ffffff;
    font-weight: 400;
    margin-top: 12px;
    &_right {
      display: flex;
      align-items: center;

      img {
        width: 15px;
        height: 15px;
        margin-right: 2px;
      }
    }
  }
}
.chat_history {
  width: 90%;
  margin: -24px auto 0 auto;
  position: relative;
  z-index: 9;
  border-radius: 8px;
  overflow: hidden;
  &_list {
    width: 100%;
    background: #ffffff;
    box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
    border-radius: 8px;
    padding: 12px 15px;
    margin-bottom: 10px;
    &_top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding-bottom: 12px;
      border-bottom: 1px solid rgba(244, 244, 244, 1);
      &_left {
        display: flex;
        align-items: center;
        .line {
          width: 2px;
          height: 10px;
          background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
          border-radius: 1.5px;
        }
        &_id {
          font-family: PingFangSC-Regular;
          font-size: 14px;
          color: #333333;
          font-weight: 400;
          line-height: 20px;
          margin-left: 7px;
        }
      }
      &_right {
        line-height: 20px;
        .chat_history_list_item_status1 {
          font-family: PingFangSC-Medium;
          font-size: 14px;
          color: #0091ff;
          text-align: right;
          font-weight: 500;
        }
        .chat_history_list_item_status2 {
          font-family: PingFangSC-Medium;
          font-size: 14px;
          color: #67c23a;
          text-align: right;
          font-weight: 500;
        }
      }
    }
    &_bottom {
      &_item {
        display: flex;
        align-items: center;
        font-family: PingFangSC-Regular;
        line-height: 20px;
        font-size: 14px;
        color: #999999;
        font-weight: 400;
        margin-top: 12px;
        .item_left {
          flex: 0 0 70px;
        }
        .item_right {
          color: #333333;
          font-weight: 500;
        }
        .item_card_title1 {
          font-size: 12px;
          color: #67c23a;
          font-weight: 500;
        }
        .item_card_title2 {
          font-size: 12px;
          color: #e6a23c;
          font-weight: 500;
        }
      }
    }
  }
}
.pop {
  .content {
    padding: 16px 0;
    &_btn_list {
      display: flex;
      align-items: center;
      justify-content: space-around;
      margin-top: 12px;
      &_btn1 {
        width: 100px;
        height: 40px;
        display: flex;
        align-items: center;
        justify-content: center;
        background: rgba(96, 98, 102, 0.1);
        border-radius: 20px;
        font-size: 14px;
        color: #606266;
        letter-spacing: 0;
        text-align: center;
        font-weight: 500;
      }
      &_btn2 {
        background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        border-radius: 20px;
        width: 233px;
        height: 40px;
        font-size: 14px;
        font-weight: 500;
        color: #ffffff;
        display: flex;
        align-items: center;
        justify-content: center;
      }
    }
    &_close {
      position: absolute;
      right: 16px;
      top: 16px;
      font-size: 16px;
    }
    &_main {
      padding: 0 16px;
    }
    &_title {
      font-size: 16px;
      color: #444;
      line-height: 16px;
      text-align: center;
      font-weight: 500;
      padding-bottom: 13px;
      border-bottom: 1px solid rgba(244, 244, 244, 1);
    }
    &_item {
      display: flex;
      padding: 13px 0;
      border-bottom: 1px solid rgba(244, 244, 244, 1);
      align-items: center;
      justify-content: space-between;
      &_left {
        font-size: 16px;
        color: #333333;
        font-weight: 400;
      }
      &_right {
        display: flex;
        align-items: center;
        font-size: 16px;
        color: #999999;
        font-weight: 400;
        .serach_input {
          border: none;
          text-align: right;
        }
      }
    }
  }
}
.no_data {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 50vh;
}
</style>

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
      <div class="top_main_left">
        <img
          :src="userInfo.headImg ? formatImgUrl(userInfo.headImg) : 'https://i1-t.mallcoo.cn/sp_mall/7691o191-4197-499f-8ca1-2c2db55eec87_100x100_0_0_90.jpg'"
          alt=""
        />
      </div>
      <div class="top_main_right">
        <div class="top_main_right_name">{{ userInfo.displayName }}</div>
        <div class="top_main_right_card_title1" v-if="userInfo.customerType == 1">@游客</div>
        <div class="top_main_right_card_title1" v-if="userInfo.customerType == 2">@普通用户</div>
        <div class="top_main_right_card_title3" v-if="userInfo.customerType == 3">@{{ userInfo.mallCardName }}</div>
        <div class="top_main_right_card_title1" v-if="userInfo.customerType == 4">@后台</div>
      </div>
    </div>
    <!-- 聊天记录列表 -->
    <div class="chat_history">
      <div class="chat_history_list" v-if="userInfo.customerType != 1">
        <div class="chat_history_list_top">
          <div class="chat_history_list_top_left">
            <div class="line"></div>
            <div class="chat_history_list_top_left_id">用户信息</div>
          </div>
        </div>
        <div class="chat_history_list_bottom">
          <div class="chat_history_list_bottom_item">
            <div class="item_left">用户ID</div>
            <div class="item_right">{{ userInfo.mcUserId }}</div>
          </div>
          <div class="chat_history_list_bottom_item">
            <div class="item_left">手机号码</div>
            <div class="item_right">{{ userInfo.mobile }}</div>
          </div>
          <div class="chat_history_list_bottom_item">
            <div class="item_left">会员卡号</div>
            <div class="item_right">{{ userInfo.mallCardNo }}</div>
          </div>
          <div class="chat_history_list_bottom_item">
            <div class="item_left">会员卡等级</div>
            <div class="item_right" v-if="userInfo.customerType == 1">游客</div>
            <div class="item_right" v-if="userInfo.customerType == 2">普通用户</div>
            <div class="item_right" v-if="userInfo.customerType == 3">{{ userInfo.mallCardName }}</div>
            <div class="item_right" v-if="userInfo.customerType == 4">后台用户</div>
          </div>
          <div class="chat_history_list_bottom_item">
            <div class="item_left">会员积分</div>
            <div class="item_right">{{ userInfo.bonus }}</div>
          </div>
          <div class="chat_history_list_bottom_item">
            <div class="item_left">付费会员状态</div>
            <div class="item_right" v-if="userInfo.memberPlusStatus == 1">未开通</div>
            <div class="item_right" v-if="userInfo.memberPlusStatus == 2">生效中</div>
            <div class="item_right" v-if="userInfo.memberPlusStatus == 3">已过期</div>
            <div class="item_right" v-if="userInfo.memberPlusStatus == 4">已冻结</div>
            <div class="item_right" v-if="userInfo.memberPlusStatus == 5">未生效</div>
            <div class="item_right" v-if="userInfo.memberPlusStatus == 6">已生效</div>
          </div>
          <!-- <div class="chat_history_list_bottom_item">
            <div class="item_left">会员标签</div>
            <div class="item_right">{{ userInfo.tags }}</div>
          </div> -->
        </div>
      </div>
      <div class="chat_history_list" v-if="userInfo.customerType != 1">
        <div class="chat_history_list_top">
          <div class="chat_history_list_top_left">
            <div class="line"></div>
            <div class="chat_history_list_top_left_id">备注信息</div>
          </div>
        </div>
        <div
          class="chat_history_list_bottom"
          @click="
            popStatus = true
            textarea = userInfo.memo
          "
        >
          <div class="chat_history_list_bottom_item">
            <div class="item_left">客户备注</div>
            <div class="item_right">{{ userInfo.memo ? userInfo.memo : "暂无" }}<Icon class="color_ddd" name="arrow" /></div>
          </div>
        </div>
      </div>
      <div class="chat_history_list customer_type_1" v-if="userInfo.customerType == 1">
        <img src="https://i1.mallcoo.cn/sp_mall/78odw8da-d307-4f05-8669-1e0a1b54adf6.png" alt="" />
        <div>暂无用户信息</div>
      </div>
    </div>
    <div class="pop" v-if="popStatus">
      <div class="bg" @click="popStatus = false"></div>
      <div class="content">
        <div class="content_top">
          <div class="content_title">备注信息</div>
          <div class="content_close" @click="popStatus = false"><Icon name="cross" /></div>
        </div>
        <div class="content_main">
          <textarea v-model="textarea" id="" placeholder="请输入备注信息" cols="10" rows="3"></textarea>
        </div>
        <div class="content_btn" @click="updateMemo">确定</div>
      </div>
    </div>
  </div>
</template>

<script>
import { getUserInfoDetail, updateMemo } from "@/api/assistant"
import { formatImgUrl } from "../../../../utils/img"
import common_ad from "@/utils/common_ad"
import { Icon } from "vant"
export default {
  data() {
    return {
      popStatus: false,
      uid: "",
      userInfo: {
        customerType: 1,
      },
      textarea: "",
    }
  },
  created() {
    this.uid = this.$route.query.uid
    this.getUserInfoDetail()
  },
  components: { Icon },
  methods: {
    formatImgUrl,
    async getUserInfoDetail() {
      let data = {
        uid: this.uid,
      }
      let { d, m, e } = await getUserInfoDetail(data)
      if (d && m == 1) {
        this.userInfo = d.data
      } else {
        common_ad.showToast({
          title: e,
        })
      }
    },
    async updateMemo() {
      let data = {
        uid: this.uid,
        memo: this.textarea,
      }
      if (this.textarea.length == 0) {
        common_ad.showToast({
          title: "请输入备注信息",
        })
        return
      }
      let { d, m, e } = await updateMemo(data)
      if (d && m == 1 && d.bizCode == 1) {
        common_ad.showToast({
          title: "备注信息修改成功",
        })
        this.popStatus = false
        this.getUserInfoDetail()
      } else {
        common_ad.showToast({
          title: e,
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
  .customer_type_1 {
    min-height: 234px;
    display: flex;
    align-items: center;
    justify-content: center;
    flex-direction: column;
    font-size: 14px;
    color: #999999;
    line-height: 20px;

    img {
      margin-bottom: 10px;
      width: 44px;
    }
  }
  .top_main {
    height: 116px;
    display: flex;
    padding-bottom: 46px;
    padding-top: 19px;
    align-items: center;
    &_left {
      width: 50px;
      height: 50px;
      border-radius: 4px;
      overflow: hidden;
      img {
        width: 100%;
        height: 100%;
      }
    }
    &_right {
      margin-left: 11px;
      &_name {
        font-family: PingFangSC-Regular;
        font-size: 16px;
        color: #fff;
        font-weight: 500;
        line-height: 22px;
      }
      &_card_title3 {
        font-size: 12px;
        color: #ffb23e;
        font-weight: 500;
      }
      &_card_title1 {
        font-size: 12px;
        color: #67c23a;
        font-weight: 500;
        line-height: 16px;
      }
    }
  }
}
.chat_history {
  width: 90%;
  margin: -30px auto 0 auto;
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
        justify-content: space-between;
        font-weight: 400;
        margin-top: 12px;
        .item_left {
          flex: 0 0 auto;
          margin-right: 10px;
        }
        .item_right {
          color: #333333;
          font-weight: 500;
          display: flex;
          align-items: center;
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
    height: auto;
    padding-bottom: 12px;
    &_main {
      height: 164px;
      overflow: hidden;
      padding: 0 !important;
      textarea {
        border-radius: 8px;
        border: none;
        padding: 15px;
        width: 100%;
        height: 164px;
        background: #f4f4f4;
      }
    }
    &_btn {
      // width: 90vw;
      height: 40px;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      border-radius: 20px;
      display: flex;
      justify-content: center;
      align-items: center;
      color: #fff;
      margin: 12px auto;
      margin-bottom: 0;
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
    }
  }
}
.color_ddd {
  color: #ddd;
}
</style>

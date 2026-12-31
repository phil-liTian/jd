<template>
  <div class="main">
    <div class="top">
      <div class="left">
        <div class="head"><img src="https://i1-t.mallcoo.cn/sp_mall/7a86u66d-b0d6-4fd7-bd9c-700239658e96_42x42_0_0_90.jpg" alt="" /></div>
        <div class="center" @click="popStatus = true">
          <div class="top_text">
            {{ userInfo.name }}
            <div class="top_status" v-if="userInfo.status == 1">
              <img src="https://i1.mallcoo.cn/sp_mall/79n2h8d9-d031-4a23-b8e3-78d9f5be56fe.png" alt="" />正在接待
            </div>
            <div class="top_status top_status3" v-if="userInfo.status == 3">
              <img src="https://i1.mallcoo.cn/sp_mall/7bn3hd32-6baa-43de-b460-6393689582a4.png" alt="" />停止接待
            </div>
            <div class="top_status top_status2" v-if="userInfo.status == 2">
              <img src="https://i1.mallcoo.cn/sp_mall/75n0ha5b-7a43-494a-8466-f804a514c9b3.png" alt="" />暂停接待
            </div>
          </div>
          <div class="main_bottom_text">{{ userInfo.serviceTimeDesc }} 接待</div>
        </div>
      </div>
      <div class="right" style="" @click="gotoPage(`/m/assistant/configuration?mallId=${$route.query.mallId}&kfId=${userInfo.id}`)">
        <img src="https://i1.mallcoo.cn/sp_mall/72n6ha95-c551-45e3-a9f5-a088efdf4d18.png" alt="" />
        设置
      </div>
    </div>
    <!-- 工具箱 -->
    <div class="tool_box">
      <div class="name">
        <div class="line"></div>
        <div>工具栏</div>
      </div>
      <div class="tool_main">
        <div class="tool_ul" @click="gotoPage(`/m/assistant/quickReplay?mallId=${$route.query.mallId}&kfId=${userInfo.id}`)">
          <img src="https://i1.mallcoo.cn/sp_mall/7endh2c0-b027-4b42-aa8a-ac8c6fbec05b.png" alt="" />
          快捷回复
        </div>
        <div class="tool_ul" @click="gotoPage(`/m/assistant/chatlist?mallId=${$route.query.mallId}&kfId=${userInfo.id}`)">
          <img src="https://i1.mallcoo.cn/sp_mall/73n3h7db-94a7-41bf-a222-4b319f606b4f.png" alt="" />
          会话记录
        </div>
        <div class="tool_ul" @click="gotoPage(`/m/assistant/tools?mallId=${$route.query.mallId}`)">
          <img src="https://i1.mallcoo.cn/sp_mall/76nah722-5cea-4651-a394-128221c9d7cb.png" alt="" />
          聊天工具栏
        </div>
        <!-- <div class="tool_ul">
          <img src="https://i1.mallcoo.cn/sp_mall/77n7h3f8-a373-4d4a-bb26-e7b1146ad256.png" alt="" />
          数据统计
        </div> -->
      </div>
    </div>
    <div class="chat_to_list_btn" @click="gotoChatList">立即接待</div>
    <div class="pop" v-if="popStatus">
      <div class="bg" @click="popStatus = false"></div>
      <div class="content">
        <div class="title">切换状态</div>
        <div class="status_list">
          <div class="status_li" @click="changeStatus(1)">
            <img src="https://i1.mallcoo.cn/sp_mall/7dnfh52b-773c-4a58-8385-3b66a3ee61aa.png" alt="" />
            <div class="li_text">正在接待</div>
          </div>
          <div class="status_li" @click="changeStatus(2)">
            <img src="https://i1.mallcoo.cn/sp_mall/75n0ha5b-7a43-494a-8466-f804a514c9b3.png" alt="" />
            <div class="li_text">
              暂停接待
              <div class="txt2">停止分配新的客户，已经接待的客户还可以进行接待</div>
            </div>
          </div>
          <div class="status_li" @click="changeStatus(3)">
            <img src="https://i1.mallcoo.cn/sp_mall/7bn3hd32-6baa-43de-b460-6393689582a4.png" alt="" />
            <div class="li_text">停止接待</div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getKfInfo, updateKfState, imLoginToGroup } from "@/api/assistant"
import common_ad from "@/utils/common_ad"
import wfc from "./wfc/client/wfc"
export default {
  data() {
    return {
      popStatus: false,
      userInfo: {
        week: [1, 2, 3],
      },
      arr: ["一", "二", "三", "四", "五", "六", "日"],
    }
  },
  created() {
    this.getKfInfo()
    this.imLoginToGroup()
  },
  methods: {
    async getKfInfo() {
      let data = {
        clientId: wfc.getClientId(),
        mallId: this.$route.query.mallId,
        platform: 5,
      }
      let d = await getKfInfo(data)
      if (d && d.m == 1 && d.d.bizCode == 1) {
        this.userInfo = d.d.data
      } else {
        common_ad.showToast({
          title: d.d.msg,
        })
      }
    },
    gotoPage(url) {
      this.$router.push({
        path: url,
      })
    },
    async imLoginToGroup() {
      let data = {
        clientId: wfc.getClientId(),
        mallId: this.$route.query.mallId,
        platform: 5,
        type: 1,
      }
      let { d } = await imLoginToGroup(data)
      sessionStorage.setItem("_token", d.data.token)
      sessionStorage.setItem("_userId", d.data.userId)
    },
    gotoChatList() {
      if (this.userInfo.id) {
        this.$router.push({
          path: "/m/assistant/list",
          query: {
            id: this.userInfo.id,
            mallId: this.$route.query.mallId,
          },
        })
      } else {
        common_ad.showToast({
          title: "暂无客服账号",
        })
      }
    },
    async changeStatus(status) {
      let data = {
        mallId: this.$route.query.mallId,
        status,
        kfId: this.userInfo.id,
      }
      let d = await updateKfState(data)
      if (d && d.m == 1 && d.d.bizCode == 1) {
        this.popStatus = false
        this.getKfInfo()
        common_ad.showToast({
          title: "设置成功",
        })
      } else {
        common_ad.showToast({
          title: d.e,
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
</style>

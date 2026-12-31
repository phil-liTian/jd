<template>
  <div class="config pg_hd">
    <div class="inner">
      <CellGroup inset class="cell">
        <Cell title="头像" value="内容" is-link center>
          <template #default>
            <van-uploader :after-read="afterRead">
              <VanImage class="imgcrop" width="50" height="50" radius="8" :src="avatar"></VanImage>
            </van-uploader>
          </template>
        </Cell>
        <Cell title="客服名称" :value="userdata.name || '请填写客服名称'" is-link :to="`/m/assistant/configset?type=name&mallId=${this.mid}`"></Cell>
        <Cell title="欢迎语" :value="userdata.welcome || '请填写欢迎语'" is-link :to="`/m/assistant/configset?type=welcome&mallId=${this.mid}`"></Cell>
      </CellGroup>
      <CellGroup inset title="接待时间" class="cell">
        <Cell title="接待时间" value="内容" is-link center :to="`/m/assistant/configset?type=time&mallId=${this.mid}`">
          <template #default>
            <div class="cell_rigcon">
              <div class="cell_rigcon_tit">{{ userdata.serverTimeArr[0] }}</div>
              <div class="cell_rigcon_sub">{{ userdata.serverTimeArr[1] }}</div>
            </div>
          </template>
        </Cell>
        <Cell title="分流规则" :value="userdata.serviceRuleDesc.name || '填写分流规则'" is-link @click="showPicker = true"></Cell>
        <Cell title="单人最多同时接待" :value="userdata.maxServiceCountDesc || '填写最多同时接待顾客'" is-link @click="serverPopShow = true"></Cell>
      </CellGroup>
    </div>
    <Popup v-model="showPicker" round position="bottom">
      <Picker
        show-toolbar
        value-key="name"
        :default-index="userdata.serviceRuleDesc.index"
        :columns="pickerData"
        @cancel="showPicker = false"
        @confirm="onpickConfirm"
      />
    </Popup>
    <Popup v-model="serverPopShow" round position="bottom">
      <div style="padding: 32px 32px 0;">
        <van-field
          v-model="userdata.maxServiceCount"
          label="单人最多可同时接待"
          label-width="200"
          size="large"
          input-align="right"
          type="digit"
          placeholder="请输入单人最多可接待客户数"
        />
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" style="margin-right: 10px;" @click="serverPopShow = false">
            取消
          </div>
          <div class="bill-bottom-btn bill-bottom-btn--plain2 " @click="handelSaveServer">
            确定
          </div>
        </div>
      </div>
    </Popup>
  </div>
</template>
<script>
import { Cell, CellGroup, Image as VanImage, Uploader, Toast, Picker, Popup, Field } from "vant"
import { getAssistantDetailAPI, updateKfAvataAPI, updateKfServiceRuleAPI, updateKfMaxServiceCountAPI } from "@/api/assistant"
import { formatImgUrl, uploadBase64 } from "@/utils/img"
import { isNullOrEmpty } from "@/utils/baseUtils"

export default {
  data() {
    return {
      mid: "",
      countObj: {
        inReceptionNum: 0,
        queuingNum: 0,
      },
      avatar: "",
      userdata: { serverTimeArr: ["", ""], serviceRuleDesc: { name: "", value: "", index: "" } },
      pickerData: [
        { name: "轮流接待", value: 1 },
        { name: "空闲接待", value: 2 },
      ],
      showPicker: false,
      serverPopShow: false,
    }
  },
  components: { Cell, CellGroup, VanImage, Uploader, Picker, Popup, Field },
  created() {
    this.mid = +this.$route.query.mallId
    this.getData()
  },
  mounted() {},
  methods: {
    async handelSaveServer() {
      const res = await updateKfMaxServiceCountAPI({ kfId: this.userdata.id, mallId: this.mid, maxServiceCount: this.userdata.maxServiceCount })
      if (res?.d?.bizCode === 1) {
        Toast.success("修改成功")
        this.getData()
      } else {
        Toast.fail(res?.d?.msg || "修改失败")
      }
      this.serverPopShow = false
    },
    async onpickConfirm(value, index) {
      const res = await updateKfServiceRuleAPI({ kfId: this.userdata.id, mallId: this.mid, serviceRule: this.pickerData[index].value })
      if (res?.d?.bizCode === 1) {
        this.userdata.serviceRuleDesc = { name: this.pickerData[index].name, index, ...value }
        Toast.success("修改成功")
      } else {
        Toast.fail(res?.d?.msg || "修改失败")
      }
      this.showPicker = false
    },
    async getData() {
      const res = await getAssistantDetailAPI({ mallId: this.mid })
      if (res?.d.bizCode === 1 && res?.d?.data) {
        const result = res.d.data
        result.serverTimeArr = result.serviceTimeDesc.split(" ")
        result.maxServiceCountDesc = `${result.maxServiceCount}位客户`
        let index = this.pickerData.findIndex(item => item.value == result.serviceRule)
        result.serviceRuleDesc = { name: this.pickerData[index].name, value: result.serviceRule, index }
        this.userdata = result
        if (!isNullOrEmpty(result.headImg)) {
          this.avatar = formatImgUrl(result.headImg, 50, 50)
        } else {
          this.avatar = "https://i1-t.mallcoo.cn/sp_mall/7691o191-4197-499f-8ca1-2c2db55eec87_undefinedxundefined_0_0_80.jpg"
        }
      }
    },
    async afterRead(e) {
      let postdata = { data: e.content }
      let result = await uploadBase64(postdata)
      this.avatar = result.fullPath
      let { id: kfId, userId: mpUserId } = this.userdata
      let res = await updateKfAvataAPI({ headImg: `sp_mall/${result.filePath}`, kfId, mpUserId, mallId: this.mid })
      if (res?.d.bizCode === 1) {
        Toast.success("修改成功")
      } else {
        Toast.fail(res?.msg || "修改失败")
      }
    },
  },
}
</script>
<style lang="scss" scoped>
@import "~@/assets/advertisement/css/variables";
.inner {
  position: relative;
  z-index: 1;
  margin-top: -40px;
  .cell {
    background: #fff;
    box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
    border-radius: 16px;
    margin-bottom: 12px;
    &:last-child {
      margin-bottom: 0;
    }
    .cell_rigcon {
      display: flex;
      flex-direction: column;
      font-size: 32px;
      color: #303133;
    }
    .cropviewsimg {
      position: relative;
      width: 100px;
      height: 100px;
      .imgcrop {
        width: 100%;
        height: 100%;
        position: absolute;
        left: 0;
        top: 0;
      }
      .imgcro {
        width: 99px;
        height: 99px;
        min-width: 100px;
        min-height: 100px;
      }
    }
  }
}
::v-deep .van-cell__value {
  color: #303133;
}
</style>

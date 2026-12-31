<template>
  <div class="config pg_hd">
    <div class="inner">
      <CellGroup inset class="cell">
        <van-field
          v-if="type === 'name'"
          v-model="userData.name"
          label="客户名称"
          maxlength="15"
          size="large"
          input-align="right"
          placeholder="请输入,不超过15个汉字"
        />
        <van-field v-if="type === 'welcome'" v-model="userData.welcome" type="textarea" rows="5" label="" size="large" placeholder="请输入欢迎语内容" />
        <div class="time" v-if="type === 'time'">
          <div class="time_tit">星期</div>
          <div class="time_con">
            <div :class="['time_btn', { cur: item.cur }]" v-for="(item, index) in btnsArr" @click="item.cur = !item.cur">{{ item.name }}</div>
          </div>
        </div>
      </CellGroup>
      <CellGroup inset title="接待时间" class="cell" v-if="type === 'time'">
        <Cell title="上班时间" :value="userData.startTime ? userData.startTime : '请选择上班时间'" is-link @click="handelTime('startTime')"></Cell>
        <Cell title="下班时间" :value="userData.endTime ? userData.endTime : '请选择下班时间'" is-link @click="handelTime('endTime')"></Cell>
      </CellGroup>
    </div>
    <div class="bottom-btns dis-flex ">
      <div :class="['bottom-btn', btnDisabled ? 'bottom-btn--disabled' : '']" @click="handleApply">
        确定
      </div>
    </div>
    <Popup v-model="time.showPop" position="bottom" round>
      <van-datetime-picker type="time" title="选择时间" @confirm="handlePickerConfirm" @cancel="time.showPop = false" />
    </Popup>
  </div>
</template>
<script>
import { getAssistantDetailAPI, updateKfNameAPI, updateKfWelcomeAPI, updateKfReceptionTimeAPI } from "@/api/assistant"
import { Cell, CellGroup, Field, DatetimePicker, Popup, Toast } from "vant"
import { goBack } from "@/utils/route"
import { isNullOrEmpty } from "@/utils/baseUtils"
import dayjs from "dayjs"
export default {
  data() {
    return {
      userData: { name: "", welcome: "", week: [], startTime: "", endTime: "" },
      btnDisabled: false,
      type: "",
      time: {
        type: "startTime",
        showPop: false,
      },
      btnsArr: [
        { name: "一", cur: false, value: 1 },
        { name: "二", cur: false, value: 2 },
        { name: "三", cur: false, value: 3 },
        { name: "四", cur: false, value: 4 },
        { name: "五", cur: false, value: 5 },
        { name: "六", cur: false, value: 6 },
        { name: "日", cur: false, value: 7 },
      ],
    }
  },
  watch: {
    userData: {
      handler(newVal, oldVal) {
        if (this.type === "time") {
          this.btnDisabled = isNullOrEmpty(newVal.startTime) || isNullOrEmpty(newVal.endTime) || newVal.week?.length < 1
        } else {
          this.btnDisabled = isNullOrEmpty(newVal[this.type])
        }
      },
      deep: true,
    },
    btnsArr: {
      handler(newVal, oldVal) {
        this.userData.week = newVal.filter(item => item.cur).map(items => items.value)
      },
      deep: true,
    },
  },
  components: { Cell, CellGroup, Field, DatetimePicker, Popup },
  created() {
    this.type = this.$route.query.type
    this.mid = +this.$route.query.mallId
    this.getData()
    // this.init()
  },
  mounted() {},
  methods: {
    //处理修改结果
    async handleApply() {
      if (this.btnDisabled) {
        return
      }
      let postdata = { kfId: this.userData.id, mallId: this.mid, mpUserId: this.userData.userId }
      if (this.type === "name") {
        //修改客服名称
        postdata.name = this.userData.name
        const res = await updateKfNameAPI(postdata)
        if (res?.d?.bizCode === 1) {
          Toast.success("修改成功")
          goBack()
        } else {
          Toast.fail(res?.d?.msg || "修改失败，请重试")
        }
      } else if (this.type === "welcome") {
        //修改客服欢迎语
        postdata.welcome = this.userData.welcome
        const res = await updateKfWelcomeAPI(postdata)
        if (res?.d?.bizCode === 1) {
          Toast.success("修改成功")
          goBack()
        } else {
          Toast.fail(res?.msg || "修改失败，请重试")
        }
      } else {
        let end = dayjs(`2024-01-01T${this.userData.endTime}`).unix()
        let start = dayjs(`2024-01-01T${this.userData.startTime}`).unix()
        console.log(end, start)
        if (end < start) {
          Toast.fail("下班时间需大于上班时间")
          return
        }
        //修改接待时间
        postdata.week = this.userData.week
        postdata.startTime = this.userData.startTime
        postdata.endTime = this.userData.endTime
        const res = await updateKfReceptionTimeAPI(postdata)
        if (res?.d?.bizCode === 1) {
          Toast.success("修改成功")
          goBack()
        } else {
          Toast.fail(res?.msg || "修改失败，请重试")
        }
      }
    },
    handelTime(type) {
      this.time.type = type
      this.time.showPop = true
    },
    handlePickerConfirm(e) {
      console.log(e)
      this.userData[this.time.type] = `${e}:00`
      this.time.showPop = false
    },
    async getData() {
      const res = await getAssistantDetailAPI({ mallId: this.mid })
      if (res?.d?.bizCode === 1 && res?.d?.data) {
        let result = res.d.data
        //处理时间
        if (this.type === "time") {
          this.btnsArr.forEach(items => {
            items.cur = result.week.includes(items.value)
          })
        }
        this.userData = result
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
  margin-top: -20px;
  .cell {
    background: #fff;
    box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
    // border-radius: 16px;
    margin-bottom: 12px;
    &:last-child {
      margin-bottom: 0;
    }
    .time {
      padding: 18px 12px 26px;
      &_tit {
        font-size: 16px;
        color: #333;
        font-weight: 500;
        margin-bottom: 21px;
      }
      &_con {
        display: flex;
        align-items: center;
      }
      &_btn {
        width: 37px;
        height: 37px;
        border-radius: 24px;
        border: 1px solid rgba(151, 151, 151, 1);
        line-height: 37px;
        text-align: center;
        font-size: 16px;
        color: #333;
        font-weight: 500;
        background: #fff;
        margin-right: 12px;
        &.cur {
          background: $theme-btn-bg;
          color: #fff;
          border: 0;
        }
      }
    }
  }
}
</style>

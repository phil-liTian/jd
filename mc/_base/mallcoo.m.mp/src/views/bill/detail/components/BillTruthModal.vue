<template>
  <div>
    <div class="mask" v-if="isShow"></div>
    <div class="pop-billtruth-modal" :class="{ in: isShow }">
      <div class="pop-modal-title">票据真伪配置</div>
      <div class="pop-modal-body">
        <div class="billtruth-tips">
          <div>严格校验(建议):</div>
          <div>票据真伪校验将以高标准进行识别，侧重拦截更多可疑票据;</div>
          <div>宽松校验:</div>
          <div>
            票据真伪校验将放宽要求，在确保较高准确性的前提下侧重放行更多票据，避免误判引起客诉;
          </div>
          <div>关闭校验:</div>
          <div>单独关闭对应类型的真伪校验;</div>
        </div>
        <div class="billtruth-type-list">
          <template v-for="(item, index) in configData">
            <div v-if="item.hasPermission" class="billtruth-type-item" :key="index">
              <div class="name">
                {{ item.label }}
              </div>
              <div class="radio-group">
                <van-radio-group v-model="item.value" direction="horizontal" class="radio-group-inner">
                  <van-radio v-for="(item2, index2) in item.children" :key="index2" :name="item2.value" checked-color="#3AA0FF" icon-size="18px">{{
                    item2.label
                  }}</van-radio>
                </van-radio-group>
              </div>
            </div>
          </template>
        </div>
      </div>
      <div class="pop-modal-footer">
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" @click="handleCancel">
            取消
          </div>
          <div class="bill-bottom-btn marl7" @click="handleConfirm">确定</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import common from "@/utils/common"

export default {
  data() {
    return {
      isShow: false,
      optionsData: null,
      selectType: [],
      configData: [
        {
          label: "电子篡改",
          code: "billTruthModeForTP",
          value: "",
          children: [],
        },
        {
          label: "手写篡改",
          code: "billTruthModeForHW",
          value: "",
          children: [],
        },
        {
          label: "翻拍屏幕",
          code: "billTruthModeForSC",
          value: "",
          children: [],
        },
        {
          label: "票据遮挡",
          code: "billTruthModeForOB",
          value: "",
          children: [],
        },
        {
          label: "票据伪造",
          code: "receiptStyleMode",
          value: "",
          children: [],
        },
      ],
    }
  },
  mounted() {},
  methods: {
    init(options) {
      this.optionsData = options

      this.configData.forEach(item => {
        item.value = options.data[item.code] || ""
        if (item.code === "receiptStyleMode") {
          item.hasPermission = options.permissions.receiptStyleMode
          item.children = [
            {
              label: "判伪直接拦截",
              value: 2,
            },
            {
              label: "判伪可转人工",
              value: 1,
            },
            {
              label: "关闭校验",
              value: 3,
            },
          ]
        } else {
          item.hasPermission = true
          item.children = [
            {
              label: "严格校验（建议）",
              value: 2,
            },
            {
              label: "宽松校验",
              value: 1,
            },
            {
              label: "关闭校验",
              value: 3,
            },
          ]
        }
      })

      this.isShow = true
    },
    handleCancel() {
      if (this.optionsData.cancel) {
        this.optionsData.cancel()
      }
      this.isShow = false
    },
    async handleConfirm() {
      const isFalse = this.configData.some(item => item.value === "")
      if (isFalse) {
        common.showToast({
          title: "数据未配置完整",
        })
        return
      }
      if (this.optionsData.confirm) {
        const result = this.configData.reduce((acc, cur) => {
          acc[cur.code] = cur.value
          return acc
        }, {})
        await this.optionsData.confirm({
          data: result,
        })
        this.isShow = false
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.pop-billtruth-modal {
  position: fixed;
  left: 50%;
  width: 100%;
  bottom: 0;
  background: #fff;
  border-radius: 10.5px 10.5px 0 0;
  z-index: 101;
  transform: translateX(-50%) translateY(100%);
  transition: all 0.3s ease-in-out;
  &.in {
    transform: translateX(-50%) translateY(0);
  }
  .pop-modal-title {
    padding: 16px 0;
    font-size: 16px;
    color: #444;
    letter-spacing: 0;
    text-align: center;
    font-weight: 500;
  }
  .pop-modal-body {
    padding: 0 16px;
    max-height: 70vh;
    overflow-y: auto;
    -webkit-overflow-scrolling: touch;
  }
}

@media (min-width: 886px) {
  .pop-billtruth-modal {
    max-width: 618px;
    &.in {
      transform: translateX(-50%) translateY(0);
    }
  }
}

.billtruth-tips {
  font-size: 12px;
  line-height: 1.4;
  padding: 12px 16px;
  word-break: break-all;
  color: #999;
  background: #f7f7f7;
  border-radius: 8px;
}

.billtruth-type-list {
  padding: 16px 0;
  .billtruth-type-item {
    & + .billtruth-type-item {
      margin-top: 20px;
    }
    .name {
      font-size: 16px;
      font-weight: 500;
      color: #333333;
      margin-right: 5px;
    }
    .radio-group {
      font-size: 14px;
      margin-top: 13px;
      line-height: 1.2;
    }
  }
}

::v-deep .van-radio-group {
  display: flex;
  justify-content: space-between;
  .van-radio {
    &--horizontal {
      margin-right: 0;
    }
    .van-radio__label {
      font-size: 14px;
    }
  }
}
</style>

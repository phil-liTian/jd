<template>
  <div class="discount-cells-box" v-if="rightsRuleModelList.length || rightsRuleModelList1.length">
    <!-- 其他费用 -->
    <view class="discount-cells" v-if="hasHighLight && rightsRuleModelList1.length">
      <view class="discount-cell">
        <!-- 标题 -->
        <view class="discount-cell-title">加购服务</view>
        <!-- 优惠项 -->
        <template v-for="(item, index) in rightsRuleModelList1">
          <discount-item2 :key="index" :item="item" :disabled="item.disabled" :borderZero="index === 0" @select="handleClickItem1($event, index)"></discount-item2>
        </template>
      </view>
    </view>

    <!-- 列表展示 -->
    <view class="discount-cells" v-if="rightsRuleModelList.length">
      <view class="discount-cell" v-for="(item, index) in rightsRuleModelList" :key="index">
        <template v-if="item.IsShow">
          <!-- 商场优惠标题 -->
          <template v-if="item.showItemHeader && item.RuleShowType === 0">
            <view class="discount-cell-title" v-if="mallTitle != '' && showTitle">{{ mallTitle }}</view>
            <view class="discount-cell-desc" v-if="offlineDeduction">{{ offlineDeduction }}</view>
          </template>

          <!-- 商户优惠标题 -->
          <template v-if="item.showItemHeader && item.RuleShowType === 1">
            <view class="discount-cell-title" v-if="shopTitle != '' && showTitle">{{ shopTitle }}</view>
          </template>

          <!-- 优惠项 -->
          <discount-item :item="item" :disabled="disabled" :canUse="baseExtraData.canUse" :borderZero="index === 0 && offlineDeduction === ''" @select="handleClickItem($event, index, item.ShowType)"></discount-item>
        </template>
      </view>
    </view>

    <!-- 其他费用 -->
    <view class="discount-cells" v-if="!hasHighLight && rightsRuleModelList1.length">
      <view class="discount-cell">
        <!-- 标题 -->
        <view class="discount-cell-title">加购服务</view>
        <!-- 优惠项 -->
        <template v-for="(item, index) in rightsRuleModelList1">
          <discount-item2 :key="index" :item="item" :disabled="item.disabled" :borderZero="index === 0" @select="handleClickItem1($event, index)"></discount-item2>
        </template>
      </view>
    </view>

    <template v-for="(item, index) in rightsRuleModelList">
      <template v-if="item.isShowModal">
        <!-- 单选弹窗 -->
        <radio-modal :topHeight="topHeight" :key="index" v-if="item.ShowType === 1" :item="item" @change="handleChangeRadio($event, index)" @close="handleCloseRadio(index)"> </radio-modal>
        <!-- 多选弹窗 -->
        <checkbox-modal v-else :topHeight="topHeight" :key="index" :item="item" @change="handleChangeCheckbox($event, index)" @close="handleCloseCheckbox($event, index)" @confirm="handleConfirmCheckbox($event, index)"></checkbox-modal>
      </template>
    </template>

    <!-- 提示弹窗 -->
    <mc-modal ref="mcModal"></mc-modal>
  </div>
</template>

<script>
  import { mapGetters } from 'vuex'
  import discountItem from './components/discount-item.vue'
  import discountItem2 from './components/discount-item2.vue'
  import radioModal from './components/radio-modal.vue'
  import checkboxModal from './components/checkbox-modal.vue'

  export default {
    components: {
      discountItem,
      discountItem2,
      radioModal,
      checkboxModal,
    },
    props: {
      busiType: {
        type: Number,
        default: 0,
        validator: (value) => {
          return [0, 1, 2].indexOf(value) !== -1 // 业务类型： 0车场，1电影，2团购、买单
        },
      },
      mallTitle: {
        type: String,
        default: '商场优惠',
      },
      shopTitle: {
        type: String,
        default: '商户优惠',
      },
      extraData: {
        type: Object,
        default: () => {},
      },
      zeroTip: {
        type: Boolean,
        default: true,
      },
      refreshData: {
        type: Object,
        default: () => {},
      },
      disabled: {
        type: Boolean,
        default: false,
      },
      topHeight: {
        type: Number,
        default: 0,
      },
    },
    data() {
      return {
        baseExtraData: {}, // 基础配置数据
        showDiscountTips: false, // 是否显示已使用过优惠的提示
        showTitle: false, // 是否显示标题
        offlineDeduction: '', // 线下优惠描述文案
        rightsRuleModelList: [], // 优惠项集合集合
        rightsRuleModelList1: [], // 其他费用
        currentSelectItem: '', // 当前选择项
        isHasZero: false, // 是否含有0元限制的情况
        isFinishedIS: false, // 是否已完成智选
        selectISList: [], // 当前智选列表
        discountLimitModel: {
          MutexList: [], // 互斥
          UpperList: [], // 上限
        },
        mappingData: {}, // 暂存映射值，用于查找优惠项索引
        typeEnum: {
          QUERY: 0,
        },
        hasHighLight: false, // 其他费用是否有高亮项
      }
    },
    watch: {
      extraData: {
        immediate: true,
        deep: true,
        handler(newVal) {
          if (Object.keys(newVal).length) {
            const isChange = newVal.mType === 0 && newVal.MallID
            this.setExtraData(newVal, isChange)
          }
        },
      },
      refreshData: {
        immediate: true,
        deep: true,
        handler(newVal) {
          this.setRefreshData(newVal)
        },
      },
    },
    computed: {
      ...mapGetters(['platform', 'isInsideAlipay', 'isInsideWechat']),
    },
    methods: {
      // 获取权益
      async getDiscount() {
        const { MallID, BusiID = '', NeedPayAmount, ParkingMinutes = 0, ExtendFields = '' } = this.baseExtraData
        let platform = 0
        if (this.platform === 'mp-weixin' || this.isInsideWechat) {
          platform = 1
        } else if (this.platform === 'mp-alipay' || this.isInsideAlipay) {
          platform = 2
        }
        const res = await this.$axios({
          url: `api/discount/DiscountCore/QueryEn`,
          data: {
            Data: this.$common.encryptJson({
              MallID,
              BusiID,
              NeedPayAmount,
              ParkingMinutes,
              ExtendFields,
              BusiType: this.busiType,
              Platform: platform,
            }),
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          // 处理基础数据
          const { MutexList = [], UpperList = [] } = res.d.DiscountLimit
          const list0 = res.d.RightsRuleModelList.filter((item) => item.DiscountType === 0)
          const list1 = res.d.RightsRuleModelList.filter((item) => item.DiscountType === 1 && item.IsShow)

          const rightsRuleModelList = this.initRightsRuleModelListData(list0)
          // 其他费用
          list1.forEach((item) => {
            if (item.RuleShowType === 2 && item.RightsList?.length) {
              item.RightsList.forEach((item2) => {
                item2.AmountDisplay = this.$common.priceToYuan(item2.Amount)
              })
            }
            if (!this.baseExtraData.canUse) {
              item.disabled = true
            }
          })

          // 重置中间变量状态
          this.isFinishedIS = false
          this.showDiscountTips = false
          this.rightsRuleModelList = rightsRuleModelList
          this.rightsRuleModelList1 = list1
          this.hasHighLight = list1.some((item) => item.IsHighLight)
          this.isHasZero = rightsRuleModelList.some((item) => item.IsZeroLimit)
          this.selectISList = rightsRuleModelList.filter((item) => item.IsIntellegent && item.Status)
          this.showTitle = rightsRuleModelList.some((item) => item.IsShow)
          this.discountLimitModel = {
            MutexList,
            UpperList,
          }

          // 优惠组件禁用
          if (!this.baseExtraData.canUse) {
            this.endRuleHandle()
            return
          }

          // 处理0元限制
          if (this.isHasZero) {
            this.handleZeroLimit()
          }

          // 处理智选
          if (!this.isFinishedIS && this.selectISList.length) {
            this.handleIS()
          } else {
            this.isFinishedIS = true
          }

          // 加购智选
          setTimeout(() => {
            this.rightsRuleModelList1.forEach((item) => {
              if (item.RuleShowType === 2 && item.RightsList?.length && item.IsIntellegent) {
                item.Checked = true
              }
            })
            if (this.rightsRuleModelList1.some((item) => item.RuleShowType === 2 && item.IsIntellegent && item.Checked)) {
              // 刷新金额
              this.triggerFun(this.getFeeInfo(), this.typeEnum.QUERY)
            }
          }, 200)

          this.endRuleHandle()
        } else {
          this.endRuleHandle()
        }
      },
      // 设置配置数据
      setExtraData(extarData, isChange = false) {
        this.offlineDeduction = extarData._OfflineDeduction || ''
        this.baseExtraData = { ...this.baseExtraData, ...extarData }
        if (isChange) {
          this.getDiscount()
        }
      },
      // 初始化优惠数据
      initRightsRuleModelListData(rightsRuleModelList) {
        let list = []
        if (rightsRuleModelList?.length) {
          const StandOrderRecordList = ['1', '2', '3', '4', '5']
          list = rightsRuleModelList.filter((item) => item?.IsShow)
          list.forEach((item, index) => {
            //将以前标准优惠默认选中更新到智选中
            if (item.RightsList.length && item.Checked && item.Status && StandOrderRecordList.indexOf(item.RightsList[0].OrderRecord) === -1) {
              item.IsIntellegent = true
              item.IntellegentType = 1
            }

            item.BindID = `key_${index + 1}`
            item.Checked = false // 重置选中状态
            item.CanSelectedMaxCount = item.SelectedMaxCount || 0
            item.isNotU = true

            item.isShowModal_M = false
            item.isShowModal = false

            // 处理标题显示，仅第一个显示
            if (item.RuleShowType === 0 || item.RuleShowType === 1) {
              const showItemHeader = list.filter((item2) => item2.RuleShowType === item.RuleShowType).some((item) => item.showItemHeader)
              item.showItemHeader = !showItemHeader
            }

            if (item.RightsList.length) {
              this.mappingData['OrderRecord' + item.RightsList[0].OrderRecord] = index
            }

            if (item.IsIntellegent && item.Status) {
              item.IndexIS = index
            }

            try {
              const intellegentParams = JSON.parse(item.IntellegentParams || '{}')
              if (intellegentParams?.rightTips) {
                item.IntellegentRightTips = intellegentParams.rightTips
              }
            } catch (e) {}
          })
        }
        return list
      },
      // 处理0元限制项状态
      handleZeroStatus(rightsList, needPayAmount) {
        const hideItemList = [] // 记录需要隐藏的项
        rightsList.forEach((item, index) => {
          if (item.Amount > 0) {
            item.IsHideItem = item.Amount >= needPayAmount //隐藏优惠权益金额超过应付金额的项
            if (item.IsHideItem) {
              // 记录当前索引和差额
              hideItemList.push({
                index: index,
                Amount: item.Amount - needPayAmount,
              })
            }
          }
        })
        // 在隐藏的项中放开显示一个与应付金额差额最小的优惠权益项
        if (hideItemList.length) {
          const index = hideItemList.sort(this.amountSortAscending)[0].index
          rightsList[index].IsHideItem = false
        }
        return rightsList
      },
      // 处理0元限制
      handleZeroLimit() {
        const rightsRuleModelList = JSON.parse(JSON.stringify(this.rightsRuleModelList))

        rightsRuleModelList.forEach((item) => {
          if (!item.disabled && item.Status && item.IsZeroLimit) {
            if (item.Checked) {
              const itemSelect = rightsRuleModelList[this.getIndex(this.currentSelectItem)]
              if ((item.ShowType === 1 || item.ShowType === 2) && itemSelect.BindID !== item.BindID) {
                const totalAmount = item.RightsList.filter((item) => item.Checked).reduce((total, currentItem) => {
                  return total + currentItem.Amount // FIX: ShowType: 2暂不支持0元限制，此处做累加只为将来做拓展
                }, 0)
                item.zeroDis = false
                item.RightsList = this.handleZeroStatus(item.RightsList, this.baseExtraData.NeedPayAmount + totalAmount)
              }
            } else {
              item.zeroDis = this.baseExtraData.NeedPayAmount <= 0
              if (item.ShowType !== 0 && this.baseExtraData.NeedPayAmount > 0) {
                item.RightsList = this.handleZeroStatus(item.RightsList, this.baseExtraData.NeedPayAmount)
              }
            }
          }
        })

        this.rightsRuleModelList = rightsRuleModelList
      },
      // 获取上限金额
      getUpperAmount() {
        const list = this.discountLimitModel.UpperList || []
        let upperAmount = Number.MAX_VALUE

        list.forEach((item) => {
          if (item.OrderRecordList.indexOf(this.currentSelectItem) > -1) {
            const totalAmount = item.OrderRecordList.filter((item) => this.currentSelectItem != item).reduce((total, currentItem) => {
              return total + this.getAmount(this.getIndex(currentItem), true, false)
            }, 0)

            // 设置金额上限
            if (upperAmount > item.UpperAmount - totalAmount) {
              upperAmount = item.UpperAmount - totalAmount
            }
          }
        })

        return upperAmount
      },
      // 处理智选选项状态
      handleISStatus(item, index) {
        item.RightsList[index].CheckedM = !item.RightsList[index].CheckedM
        const checkedMItems = item.RightsList.filter((item) => item.CheckedM)
        item = this.getUpdateItemStatus(item, checkedMItems)
        return item
      },
      // 处理智选
      handleIS() {
        if (!this.selectISList.length || this.baseExtraData.NeedPayAmount == 0) {
          this.isFinishedIS = true
          return
        }

        const item = this.selectISList.shift() // 删除智选中的第一个元素并返回
        let rightsRuleItem = this.rightsRuleModelList[item.IndexIS] // 当前智选优惠项

        //没有被选中，没有被禁用，没有被零元限制
        if (!item.Checked && !item.disabled && !(item.zeroDis && item.ShowType === 0)) {
          this.currentSelectItem = rightsRuleItem.RightsList[0].OrderRecord
          if (item.ShowType === 0) {
            let needIs = true
            const rightsItem = item.RightsList[0]
            if (rightsItem?.Amount > 0) {
              needIs = rightsItem.Amount > this.getUpperAmount()
            } else {
              needIs = false
            }

            // 判断是否开启智选
            if (needIs) {
              this.isFinishedIS = this.selectISList.length === 0
              if (!this.isFinishedIS) {
                this.handleIS()
              }
            } else {
              this.refreshPrice()
            }
          } else if (item.ShowType === 1) {
            let needIs = true
            const itemICType = item.IntellegentType || 1

            if (itemICType === 1) {
              for (let i = 0, length = rightsRuleItem.RightsList.length; i < length; i++) {
                const rightsItem = rightsRuleItem.RightsList[i]
                if (!rightsItem.IsHideItem && rightsItem.Amount > 0 && rightsItem.Amount < this.getUpperAmount()) {
                  needIs = false
                  rightsItem.CheckedM = true
                  break
                }
              }
            } else if (itemICType === 2) {
              let j = 0
              let tag = false
              let maxAmount = Number.MAX_VALUE
              let minAmount = Number.MIN_VALUE

              const upperAmount = this.getUpperAmount()
              const needPayAmount = this.baseExtraData.NeedPayAmount
              const needPayAmountFinal = upperAmount < needPayAmount ? upperAmount : needPayAmount
              const isUp = upperAmount < needPayAmount

              const rightsList = [].concat(item.RightsList)

              rightsList.forEach((item, index) => {
                item.index = index
              })

              rightsList.sort(this.amountSortDescending) // 按金额降序排列

              for (let i = 0, len = rightsList.length; i < len; i++) {
                const rightsItem = rightsRuleItem.RightsList[rightsList[i].index]
                if (!rightsItem.IsHideItem && rightsItem.Amount > 0) {
                  if (rightsItem.Amount === needPayAmountFinal) {
                    tag = false
                    needIs = false
                    rightsItem.CheckedM = true
                    maxAmount = rightsItem.Amount
                  } else if (!isUp && rightsItem.Amount > needPayAmountFinal && rightsItem.Amount < maxAmount) {
                    j = i
                    tag = true
                    maxAmount = rightsItem.Amount
                  } else if (isUp && rightsItem.Amount < needPayAmountFinal && rightsItem.Amount > minAmount) {
                    tag = true
                    minAmount = rightsItem.Amount
                    j = i
                  }
                }
              }

              if (needIs && (tag || (!isUp && maxAmount === Number.MAX_VALUE) || (isUp && minAmount === Number.MIN_VALUE))) {
                const rightsItem = rightsRuleItem.RightsList[rightsList[j].index]
                if (rightsItem.Amount > 0) {
                  needIs = false
                  rightsItem.CheckedM = true
                }
              }
            }

            // 判断是否开启智选
            if (needIs) {
              this.isFinishedIS = this.selectISList.length === 0
              if (!this.isFinishedIS) {
                this.handleIS()
              }
            } else {
              this.refreshPrice()
            }
          } else if (item.ShowType === 2) {
            let needIs = true
            const itemICType = rightsRuleItem.IntellegentType || 3

            const upperAmount = this.getUpperAmount()
            const needPayAmount = this.baseExtraData.NeedPayAmount
            const needPayAmountFinal = upperAmount < needPayAmount ? upperAmount : needPayAmount

            if (itemICType === 1) {
              if (!(!rightsRuleItem.RightsList[0].CheckedM && rightsRuleItem.SelectedMaxCount > 0 && rightsRuleItem.CanSelectedMaxCount === 0)) {
                rightsRuleItem = this.handleISStatus(rightsRuleItem, 0)
                needIs = false
              }
            } else if (itemICType === 2) {
              let totalAmount = 0
              for (let i = 0, length = rightsRuleItem.RightsList.length; i < length; i++) {
                if (!(!rightsRuleItem.RightsList[i].CheckedM && rightsRuleItem.SelectedMaxCount > 0 && rightsRuleItem.CanSelectedMaxCount === 0 && totalAmount < needPayAmountFinal)) {
                  totalAmount += rightsRuleItem.RightsList[i].Amount
                  rightsRuleItem = this.handleISStatus(rightsRuleItem, i)
                  needIs = false
                }

                if (totalAmount >= needPayAmountFinal || (rightsRuleItem.SelectedMaxCount > 0 && rightsRuleItem.CanSelectedMaxCount === 0)) {
                  break
                }
              }
            } else if (itemICType === 3) {
              const dICParams = JSON.parse(item.IntellegentParams || '{}')
              const canExceed = upperAmount <= needPayAmount ? false : dICParams.canExceed || false
              const weightList = dICParams.weightList || []

              // 使用贪心算法
              const tempRes = this.getGreedyArr(rightsRuleItem.RightsList, needPayAmountFinal, weightList, canExceed, item.SelectedMaxCount, upperAmount !== Number.MAX_VALUE, upperAmount)

              let totalAmount = 0
              for (let j = 0, length = tempRes.length; j < length; j++) {
                const i = tempRes[j]
                if (!(!rightsRuleItem.RightsList[i].CheckedM && rightsRuleItem.SelectedMaxCount > 0 && rightsRuleItem.CanSelectedMaxCount === 0 && totalAmount < needPayAmountFinal)) {
                  totalAmount += rightsRuleItem.RightsList[i].Amount
                  rightsRuleItem = this.handleISStatus(rightsRuleItem, i)
                  needIs = false
                }
              }
            } else if (itemICType === 4) {
              let totalAmount = 0
              const dICParams = JSON.parse(item.IntellegentParams || '{}')
              const canExceed = upperAmount <= needPayAmount ? false : dICParams.canExceed || false
              for (let i = 0, length = rightsRuleItem.RightsList.length; i < length; i++) {
                if (!(!rightsRuleItem.RightsList[i].CheckedM && rightsRuleItem.SelectedMaxCount > 0 && rightsRuleItem.CanSelectedMaxCount === 0 && totalAmount < needPayAmountFinal)) {
                  totalAmount += rightsRuleItem.RightsList[i].Amount
                  if (totalAmount > needPayAmountFinal && !canExceed) {
                    // 智选金额超过了实付金额，如果后台关闭了允许超过实付金额按钮，则终止智选
                    needIs = false
                    break
                  }
                  rightsRuleItem = this.handleISStatus(rightsRuleItem, i)
                  needIs = false
                }

                if (totalAmount >= needPayAmountFinal || (rightsRuleItem.SelectedMaxCount > 0 && rightsRuleItem.CanSelectedMaxCount === 0)) {
                  break
                }
              }
            }

            // 判断是否开启智选
            if (needIs) {
              this.isFinishedIS = this.selectISList.length === 0
              if (!this.isFinishedIS) {
                this.handleIS()
              }
            } else {
              this.refreshPrice()
            }
          }
        } else {
          this.isFinishedIS = this.selectISList.length === 0
          if (!this.isFinishedIS) {
            this.handleIS()
          }
        }
      },
      // 按金额升序
      amountSortAscending(a, b) {
        return a.Amount - b.Amount
      },
      // 按金额降序
      amountSortDescending(a, b) {
        return b.Amount - a.Amount
      },
      // 获取当前选择项的索引
      getIndex(key) {
        return this.mappingData[`OrderRecord${key}`]
      },
      // 获取金额
      getAmount(index, needCheck = false, needS = false) {
        const item = this.rightsRuleModelList[index]
        let amount = 0

        if (item === undefined) return amount

        if (item.ShowType === 0) {
          // needCheck区分是否只返回选中项的值，未选中直接返回0
          if (!needCheck || (needCheck && item.Checked)) {
            return item.RightsList[0].Amount
          } else {
            return amount
          }
        } else {
          item.RightsList.forEach((item2) => {
            if ((!needS && item2.CheckedM) || (needS && (item2.CheckedM || item2.Checked))) {
              amount += item2.Amount
            }
          })
          return amount
        }
      },
      // 提示使用上限
      showUpperLimitTips(item) {
        if (item?.OrderRecordList?.length) {
          const ruleNames = item.OrderRecordList.filter((item) => this.getRuleName(item) !== '').map((item) => this.getRuleName(item))
          this.$showModal({
            title: '提示',
            content: `${ruleNames.join(',')}使用上限为${this.$common.signFigures(item.UpperAmount / 100.0)}元`,
            showCancel: false,
          })
        }
      },
      handleUpperStatus() {
        const item = this.rightsRuleModelList[this.getIndex(this.currentSelectItem)]
        if (item === undefined || item.ShowType === 0) return
        item.RightsList.forEach((item) => {
          item.CheckedM = false
          item.Disabled = false
        })
        if (item.ShowType === 2) {
          item.CanSelectedMaxCount = item.SelectedMaxCount
        }
      },
      upperHandle() {
        let isUp = false
        if (this.discountLimitModel.UpperList?.length) {
          this.discountLimitModel.UpperList.forEach((item) => {
            if (item.OrderRecordList.indexOf(this.currentSelectItem) > -1) {
              const amount = this.getAmount(this.getIndex(this.currentSelectItem), false, false)
              const totalAmount = item.OrderRecordList.filter((item) => this.currentSelectItem != item).reduce((total, currentItem) => total + this.getAmount(this.getIndex(currentItem), true, true), amount)
              if (totalAmount > item.UpperAmount) {
                if (this.isFinishedIS) {
                  this.showUpperLimitTips(item)
                }
                // 变更选中状态
                this.handleUpperStatus()
                isUp = true
              }
            }
          })
        }
        return isUp
      },
      // 过滤筛选项
      metexFilter(orderRecordList, item) {
        let temp = false

        for (let i = 0; i < this.discountLimitModel.MutexList.length; i++) {
          const oldItemList = this.discountLimitModel.MutexList[i]

          if (oldItemList.OrderRecordList.indexOf(this.currentSelectItem) === -1 && oldItemList.OrderRecordList.indexOf(item) > -1) {
            for (let j = 0; j < oldItemList.OrderRecordList.length; j++) {
              if (oldItemList.OrderRecordList[j] !== item) {
                const indexOld = this.getIndex(oldItemList.OrderRecordList[j])
                if (indexOld !== undefined && indexOld > -1 && this.rightsRuleModelList[indexOld] !== undefined && this.rightsRuleModelList[indexOld].Checked) {
                  temp = true
                  orderRecordList.splice(orderRecordList.indexOf(item), 1)
                  break
                }
              }
            }
          }

          if (temp) {
            break
          }
        }

        return { orderRecordList, temp }
      },
      // 处理互斥
      mutexHandle() {
        const curItem = this.rightsRuleModelList[this.getIndex(this.currentSelectItem)]
        if (this.discountLimitModel.MutexList?.length) {
          this.discountLimitModel.MutexList.forEach((item) => {
            if (item.OrderRecordList.indexOf(this.currentSelectItem) > -1) {
              let copyItemOrderRecordList = item.OrderRecordList.slice(0)

              item.OrderRecordList.forEach((item) => {
                if (this.currentSelectItem != item) {
                  if (curItem.Checked && this.getIndex(item) !== undefined) {
                    this.$set(this.rightsRuleModelList[this.getIndex(item)], 'disabled', curItem.Checked)
                  } else {
                    const { orderRecordList, temp } = this.metexFilter(copyItemOrderRecordList, item)
                    copyItemOrderRecordList = orderRecordList
                    if (this.getIndex(item) !== undefined) {
                      this.$set(this.rightsRuleModelList[this.getIndex(item)], 'disabled', temp)
                    }
                  }
                }
              })

              if (!curItem.Checked) {
                copyItemOrderRecordList.forEach((item) => {
                  if (this.getIndex(item) !== undefined) {
                    this.$set(this.rightsRuleModelList[this.getIndex(item)], 'disabled', false)
                  }
                })
              }
            }
          })
        }
      },
      statusHandle() {
        const index = this.getIndex(this.currentSelectItem)
        const item = this.rightsRuleModelList[index]
        if (item.ShowType === 0) {
          item.Checked = !item.Checked
        } else if (item.ShowType === 1 || item.ShowType === 2) {
          const checkedMItems = item.RightsList.filter((item) => item.CheckedM)
          item.isNotU = !checkedMItems.length
          item.Checked = !!checkedMItems.length
          item.RightsList.forEach((item2) => {
            item2.Checked = item2.CheckedM
            if (item.ShowType === 1) {
              item2.CheckedM = false
            }
          })
          this.handleCloseModal(item)
        }
      },
      // 检查各项是否有未选中的项
      canCheck() {
        const item = this.rightsRuleModelList[this.getIndex(this.currentSelectItem)]
        let check = false
        if (item.ShowType === 0) {
          check = !item.Checked
        } else if (item.ShowType === 1 || item.ShowType === 2) {
          check = item.RightsList.some((item) => item.CheckedM)
        }
        return check
      },
      // 限制规则处理
      ruleHandle() {
        if (this.canCheck() && this.upperHandle()) return true
        this.statusHandle()
        this.mutexHandle()
        return false
      },
      showDiscount() {
        this.showDiscountTips = true
        this.$showModal({
          title: '提示',
          content: `当前选择的优惠内容已足够抵扣应付费用，不必再选择额外的优惠`,
          showCancel: false,
        })
      },
      // 获取RuleName
      getRuleName(key) {
        const item = this.rightsRuleModelList[this.getIndex(key)]
        if (item === undefined) return ''
        return item.RuleName || ''
      },
      // 选中统计
      getFeeInfo() {
        const result = {
          Minutes: 0,
          Amount: 0,
          AllowanceAmount: 0,
          ChargeAmount: 0,
        }

        // 优惠
        this.rightsRuleModelList.forEach((item) => {
          if (item.ShowType === 0) {
            if (item.Checked) {
              if (item.RightsList[0].RightsType === 0) {
                result.Amount += parseFloat(item.RightsList[0].Amount)
                result.AllowanceAmount += parseFloat(item.RightsList[0].AllowanceAmount)
              } else {
                result.Minutes += parseFloat(item.RightsList[0].Minutes)
              }
            }
          } else {
            item.RightsList.forEach((item) => {
              if (item.Checked) {
                if (item.RightsType === 0) {
                  result.Amount += parseFloat(item.Amount)
                  result.AllowanceAmount += parseFloat(item.AllowanceAmount)
                } else {
                  result.Minutes += parseFloat(item.Minutes)
                }
              }
            })
          }
        })

        // 其他费用
        this.rightsRuleModelList1.forEach((item) => {
          if (item.ShowType === 0) {
            if (item.Checked) {
              if (item.RightsList[0].RightsType === 0) {
                result.ChargeAmount += parseFloat(item.RightsList[0].Amount)
              }
            }
          } else {
            item.RightsList.forEach((item) => {
              if (item.Checked) {
                if (item.RightsType === 0) {
                  result.ChargeAmount += parseFloat(item.RightsList[0].Amount)
                }
              }
            })
          }
        })

        return result
      },
      // 刷新外部页面金额数据
      refreshPrice() {
        if (this.ruleHandle()) {
          if (!this.isFinishedIS) {
            this.handleIS()
          }
          return
        }
        this.triggerFun(this.getFeeInfo(), this.typeEnum.QUERY)
      },
      // 贪心算法
      getGreedyArr(origin, needPay, weightListParam, canExceedParam, SelectedMaxCountParam, isUserUpper, UpperAmount) {
        const n = origin.length
        const canExceed = canExceedParam || false
        const weightList = weightListParam || []
        const SelectedMaxCount = SelectedMaxCountParam || 0
        const resArr = []

        let totalTemp = 0

        if (!weightList.length) {
          for (let i = 0; i < n; i++) {
            weightList.push(i)
          }
        }

        for (let i = 0; i < n && totalTemp < needPay; i++) {
          if (origin[weightList[i]].Amount > 0) {
            if (totalTemp + origin[weightList[i]].Amount <= needPay && (resArr.length < SelectedMaxCount || SelectedMaxCount === 0)) {
              totalTemp += origin[weightList[i]].Amount
              resArr.push(weightList[i])
            }
          }

          if (resArr.length === SelectedMaxCount && SelectedMaxCount !== 0) {
            break
          }
        }

        const length = resArr.length

        if (length && length !== n && totalTemp < needPay && canExceed) {
          const waitSelect = []

          for (let i = 0; i < n; i++) {
            if (resArr.indexOf(weightList[i]) === -1 && totalTemp + origin[weightList[i]].Amount >= needPay) {
              if (isUserUpper) {
                if (totalTemp + origin[weightList[i]].Amount <= UpperAmount) {
                  waitSelect.push({
                    index: weightList[i],
                    Amount: origin[weightList[i]].Amount,
                  })
                }
              } else {
                waitSelect.push({
                  index: weightList[i],
                  Amount: origin[weightList[i]].Amount,
                })
              }
            }
          }

          const waitSelectLen = waitSelect.length

          if (waitSelectLen > 0) {
            waitSelect.sort(this.amountSortAscending)

            for (let j = 0; j < waitSelectLen; j++) {
              let tempT = waitSelect[j].Amount + totalTemp

              if (tempT >= needPay) {
                for (let k = length - 1; k >= 0; k--) {
                  if (tempT - origin[weightList[resArr[k]]].Amount >= needPay) {
                    resArr.splice(k, 1)
                  }
                }

                if ((SelectedMaxCount !== 0 && resArr.length < SelectedMaxCount) || SelectedMaxCount === 0) {
                  resArr.push(waitSelect[j].index)
                  break
                } else {
                  tempT = tempT - waitSelect[j].Amount
                }
              }
            }
          }
        } else if (!length && canExceed) {
          const waitSelect = []
          let tempNeedPay = Number.MAX_VALUE
          let tempIndex = -1
          let tempAmount = 0

          for (let i = 0; i < n; i++) {
            if (resArr.indexOf(weightList[i]) === -1 && origin[weightList[i]].Amount > 0 && origin[weightList[i]].Amount < tempNeedPay) {
              if (!isUserUpper || (isUserUpper && origin[weightList[i]].Amount <= UpperAmount)) {
                tempIndex = weightList[i]
                tempAmount = origin[weightList[i]].Amount
                tempNeedPay = tempAmount
              }
            }
          }

          if (tempIndex > -1) {
            waitSelect.push({
              index: tempIndex,
              Amount: tempAmount,
            })
            resArr.push(tempIndex)
          }
        }

        return resArr
      },
      // 获取选中的优惠项
      getRightsModelList() {
        const freeData = {
          Minutes: 0,
          Amount: 0,
          ChargeAmount: 0,
        }

        // 优惠
        const list = this.rightsRuleModelList
          .filter((item) => item.Checked)
          .map((item) => {
            const obj = {}
            obj.RuleShowType = item.RuleShowType || 0
            obj.RightsName = item.RuleName
            if (item.ShowType === 0) {
              const { OrderRecord, Minutes, Amount, RightsID, RightsType, AllowanceAmount, ThresholdAmount = 0 } = item.RightsList[0]
              obj.OrderRecord = OrderRecord
              obj.RightsType = RightsType
              obj.RightsID = RightsID
              obj.Minutes = Minutes
              obj.Amount = Amount
              obj.AllowanceAmount = AllowanceAmount
              obj.ThresholdAmount = ThresholdAmount
              if (RightsType === 0) {
                freeData.Amount += parseFloat(Amount)
                freeData.AllowanceAmount += parseFloat(AllowanceAmount)
              } else {
                freeData.Minutes += parseFloat(Minutes)
              }
              const RightsItemModelList = [JSON.parse(JSON.stringify(obj))]
              obj.RightsItemModelList = RightsItemModelList
            } else if (item.ShowType === 1 || item.ShowType === 2) {
              const temp = {
                Minutes: 0,
                Amount: 0,
                AllowanceAmount: 0,
              }
              const rightsIDs = []
              const RightsItemModelList = []
              const checkedItems = item.RightsList.filter((item) => item.Checked)
              const showType = item.ShowType
              let thresholdAmount = 0
              checkedItems.forEach((item, index) => {
                const { OrderRecord, Minutes, Amount, RightsID, RightsName, RightsType, AllowanceAmount, ThresholdAmount = 0 } = item
                if (showType === 1) {
                  if (ThresholdAmount > thresholdAmount) {
                    thresholdAmount = ThresholdAmount
                  }
                } else if (showType === 2) {
                  thresholdAmount += ThresholdAmount
                }
                if (index === 0) {
                  obj.OrderRecord = OrderRecord
                  obj.RightsType = RightsType
                }
                rightsIDs.push(RightsID)
                if (RightsType === 0) {
                  temp.Amount += parseFloat(Amount)
                  temp.AllowanceAmount += parseFloat(AllowanceAmount)
                  freeData.Amount += parseFloat(Amount)
                  freeData.AllowanceAmount += parseFloat(AllowanceAmount)
                } else {
                  temp.Minutes += parseFloat(Minutes)
                  freeData.Minutes += parseFloat(Minutes)
                }
                RightsItemModelList.push({
                  OrderRecord,
                  Amount,
                  AllowanceAmount,
                  RightsID,
                  RightsName,
                  RightsType,
                  ThresholdAmount,
                })
              })
              obj.RightsID = rightsIDs.join(',')
              obj.Minutes = temp.Minutes
              obj.Amount = temp.Amount
              obj.AllowanceAmount = temp.AllowanceAmount
              obj.RightsItemModelList = RightsItemModelList
              obj.ThresholdAmount = thresholdAmount
            }
            return obj
          })

        const hasDiscount = this.rightsRuleModelList.some((item) => {
          const canUse = this.baseExtraData.canUse && item.Status && item.IsShow
          const ruleOne = item.ShowType === 0 && item.RightsList.length && (item.RightsList[0].Minutes > 0 || item.RightsList[0].Amount > 0)
          const ruleTwo = (item.ShowType === 1 || item.ShowType === 2) && item.RightsList.some((item) => item.Minutes > 0 || item.Amount > 0)
          return canUse && (ruleOne || ruleTwo)
        })

        const list1 = this.rightsRuleModelList1
          .filter((item) => item.Checked)
          .map((item) => {
            const obj = {}
            obj.RuleShowType = item.RuleShowType || 0
            obj.RightsName = item.RuleName
            if (item.ShowType === 0) {
              const { OrderRecord, Minutes, Amount, RightsID, RightsType, AllowanceAmount, ThresholdAmount = 0 } = item.RightsList[0]
              obj.OrderRecord = OrderRecord
              obj.RightsType = RightsType
              obj.RightsID = RightsID
              obj.Minutes = Minutes
              obj.Amount = Amount
              obj.AllowanceAmount = AllowanceAmount
              obj.ThresholdAmount = ThresholdAmount
              if (RightsType === 0) {
                freeData.ChargeAmount += parseFloat(Amount)
              }
              const RightsItemModelList = [JSON.parse(JSON.stringify(obj))]
              obj.RightsItemModelList = RightsItemModelList
            }
            return obj
          })

        return {
          list: [...list, ...list1],
          freeData,
          hasDiscount,
        }
      },
      // 返回最新数据
      triggerFun(data = {}, type) {
        this.$emit('RefreshEvent', {
          detail: {
            data,
            type,
            needUpdate: this.isHasZero,
          },
        })
      },
      // 返回点击优惠项事件
      triggerTapFun(data = {}) {
        this.$emit('ClickPopEvent', {
          detail: {
            data,
          },
        })
      },
      // 更新应付金额
      setRefreshData(obj = {}) {
        if (Object.prototype.toString.call(obj) !== '[object Object]' || !Object.keys(obj).length) return

        this.baseExtraData.NeedPayAmount = obj.data || 0
        if (this.isHasZero) {
          this.handleZeroLimit()
        }
        if (!this.isFinishedIS) {
          this.handleIS()
        }
      },
      // 获取更新状态后的选项
      getUpdateItemStatus(item, checkedItems) {
        if (item.SelectedMaxCount > 0) {
          item.CanSelectedMaxCount = item.SelectedMaxCount - checkedItems.length
          if (item.CanSelectedMaxCount === 0) {
            item.RightsList.forEach((item) => {
              item.Disabled = !item.CheckedM
            })
          } else if (item.CanSelectedMaxCount === 1) {
            item.RightsList.forEach((item) => {
              item.Disabled = false
            })
          }
        }
        return item
      },
      // 点击优惠项
      handleClickItem(e, index, showType) {
        let item = this.rightsRuleModelList[index]
        if (!(this.baseExtraData.canUse && item.Status) || item.disabled || (item.IsZeroLimit && item.zeroDis)) return

        const showTip = this.zeroTip && !item.Checked && !this.showDiscountTips && this.baseExtraData.NeedPayAmount === 0
        this.currentSelectItem = item.RightsList[0].OrderRecord

        if (showType === 0) {
          if (showTip) {
            this.showDiscount()
            return
          }
          this.refreshPrice()
        } else if (showType === 1 || showType === 2) {
          const checkedItems = item.RightsList.filter((item) => item.Checked)

          if (showTip && !checkedItems.length) {
            this.showDiscount()
            return
          }

          if (showType === 2) {
            item = this.getUpdateItemStatus(item, checkedItems)
          }

          item.isShowModal_M = true
          item.isShowModal = true

          this.triggerTapFun({
            type: showType,
            open: true,
          })
        }
      },
      handleClickItem1(e, index) {
        const { ShowType, disabled } = this.rightsRuleModelList1[index]
        if (disabled) return
        if (ShowType === 0) {
          this.rightsRuleModelList1[index].Checked = !this.rightsRuleModelList1[index].Checked
        }
        this.triggerFun(this.getFeeInfo(), this.typeEnum.QUERY)
      },
      handleCloseRadio(index) {
        this.handleCloseModal(this.rightsRuleModelList[index])
        this.triggerTapFun({
          type: 1,
          open: false,
        })
      },
      handleChangeRadio(e, index) {
        const rightsRuleModelList = JSON.parse(JSON.stringify(this.rightsRuleModelList))
        const item = rightsRuleModelList[index]
        const selectIndex = e.selectIndex

        if (selectIndex === -1) {
          if (item.isNotU) {
            this.handleCloseModal(this.rightsRuleModelList[index])
            return
          }
          item.RightsList.forEach((item) => {
            item.Checked = false
          })
          item.Checked = false
          item.isNotU = true
        } else {
          if (item.RightsList[selectIndex].Checked) {
            this.handleCloseModal(this.rightsRuleModelList[index])
            return
          }
          item.RightsList[selectIndex].CheckedM = true
        }

        this.rightsRuleModelList = rightsRuleModelList
        this.$nextTick(() => {
          this.handleCloseModal(this.rightsRuleModelList[index], () => {
            this.refreshPrice()
            this.triggerTapFun({
              type: 1,
              open: false,
            })
          })
        })
      },
      handleCloseCheckbox(e, index) {
        const rightsRuleModelList = JSON.parse(JSON.stringify(this.rightsRuleModelList))
        const item = rightsRuleModelList[index]
        const checkedItems = item.RightsList.filter((item) => item.Checked)

        item.isNotU = !checkedItems.length
        item.Checked = !!checkedItems.length

        item.RightsList.forEach((item) => {
          item.CheckedM = item.Checked || false
        })

        const checkedMItems = item.RightsList.filter((item) => item.CheckedM)

        if (item.SelectedMaxCount > 0) {
          if (item.CanSelectedMaxCount === 0) {
            item.RightsList.forEach((item) => {
              item.Disabled = false
            })
          }
          item.CanSelectedMaxCount = item.SelectedMaxCount - checkedMItems.length
        }

        this.rightsRuleModelList = rightsRuleModelList
        this.handleCloseModal(this.rightsRuleModelList[index])
      },
      handleChangeCheckbox(e, index) {
        const rightsRuleModelList = JSON.parse(JSON.stringify(this.rightsRuleModelList))
        let item = rightsRuleModelList[index]
        const selectIndex = e.selectIndex

        if (item.RightsList[selectIndex].Disabled || (!item.RightsList[selectIndex].CheckedM && item.SelectedMaxCount > 0 && item.CanSelectedMaxCount === 0)) return

        item.RightsList[selectIndex].CheckedM = !item.RightsList[selectIndex].CheckedM

        const checkedMItems = item.RightsList.filter((item) => item.CheckedM)

        item = this.getUpdateItemStatus(item, checkedMItems)

        this.rightsRuleModelList = rightsRuleModelList

        this.triggerTapFun({
          type: 2,
          open: false,
        })
      },
      handleConfirmCheckbox(e, index) {
        this.handleCloseModal(this.rightsRuleModelList[index], () => {
          this.refreshPrice()
        })
      },
      handleCloseModal(item, cb) {
        item.isShowModal_M = false
        setTimeout(() => {
          item.isShowModal = false
          if (typeof cb === 'function') {
            cb()
          }
        }, 300)
      },
      endRuleHandle() {
        this.$emit('end')
      },
    },
  }
</script>

<style lang="scss" scoped>
  .discount-cells {
    position: relative;
    background-color: #fff;
    border-radius: 16rpx;
    overflow: hidden;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.04);
    & + .discount-cells {
      margin-top: 32rpx;
    }
    .discount-cell {
      .discount-cell-title {
        background-color: #f8f8f8;
        padding: 0 24rpx;
        height: 80rpx;
        line-height: 80rpx;
        font-size: 28rpx;
        color: #999;
      }
      .discount-cell-desc {
        color: $theme-color;
        padding: 42rpx 24rpx;
        word-break: break-all;
      }
    }
  }
</style>

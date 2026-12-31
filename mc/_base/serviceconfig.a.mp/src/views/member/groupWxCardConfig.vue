<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 引导图 -->
        <div class="guide">
          <el-image :src="require('@/assets/images/member-config-guide.png')" class="guide-img" />
          <span class="guide-text">配置字段在用户端显示示例</span>
        </div>
        <!-- 表单信息 -->
        <el-form ref="form" label-width="140px" :model="form" :rules="rules">
          <!-- 会员池选项卡 -->
          <el-tabs v-model="tabsActive">
            <el-tab-pane v-for="(item, index) in form.list" :key="index" :name="index.toString()"
              :label="item.userBusinessName">
              <!-- 覆盖项目 -->
              <el-form-item label="覆盖项目" :prop="'list.' + index + '.busPoolBrandConfigList'"
                :rules="[busPoolBrandConfigListIndexValueCustomValidator]">
                <el-table :data="item.busPoolBrandConfigList" style="width: 630px">
                  <el-table-column prop="name" label="项目名称" min-width="180"></el-table-column>
                  <el-table-column prop="id" label="用途" min-width="120"></el-table-column>
                  <el-table-column label="微信商圈子品牌ID" min-width="328">
                    <template v-slot="scope">
                      <el-input v-model.trim="scope.row.brandId" placeholder="" clearable></el-input>
                    </template>
                  </el-table-column>
                </el-table>
                <div class="tip-text mg-t-6">
                  1. 配置后所属的所有项目都将只能使用此会员卡配署
                </div>
                <div class="tip-text">
                  2. 各项目需项目侧开后微信会员卡功能后生效使用
                </div>
                <div class="tip-text">
                  3. 覆盖项目只能查看此配置，无法更改
                </div>
                <div class="tip-text">
                  4. 微信子品牌ID为每个项目向微信申请的子品牌ID，且以与下方主品牌ID在微信侧申请建立了关联关系
                </div>
                <div class="tip-text">
                  如需调整覆盖项目请联系您的客服经理配置当前会员池所覆盖的项目
                </div>
              </el-form-item>
              <!-- 基础功能信息配置 -->
              <div class="panel">
                <div class="panel-title">基础功能信息配置</div>
                <div class="panel-body">
                  <group-base-config :ref="`groupBaseConfig${index}`"></group-base-config>
                </div>
              </div>
              <!-- 会员卡内容配置 -->
              <div class="panel">
                <div class="panel-title">会员卡内容配置</div>
                <div class="panel-body">
                  <content-config :ref="`contentConfig${index}`"></content-config>
                </div>
              </div>
              <!-- 微信会员卡开卡字段 -->
              <div class="panel">
                <div class="panel-title">微信会员卡开卡字段</div>
                <div class="panel-body">
                  <card-field-config :ref="`cardFieldConfig${index}`"></card-field-config>
                </div>
              </div>
              <!-- 会员权益设置 -->
              <div class="panel">
                <div class="panel-title">会员权益设置</div>
                <div class="panel-body">
                  <equity-config :ref="`equityConfig${index}`"></equity-config>
                </div>
              </div>
              <!-- 操作按钮 -->
              <div class="footer-btn">
                <el-button v-if="checkPermission('WxMemberCardConfigEdit')" type="primary" :loading="loading"
                  @click="handleSubmit(index)">提交【{{ item.userBusinessName }}】</el-button>
                <el-button v-if="checkPermission('WxMemberCardConfigEdit') && item.backup" :loading="loading"
                  @click="handleStaging(index)">暂存【{{ item.userBusinessName }}】</el-button>
              </div>
            </el-tab-pane>
          </el-tabs>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import groupBaseConfig from './components/groupBaseConfig.vue'
import contentConfig from './components/contentConfig.vue'
import cardFieldConfig from './components/cardFieldConfig.vue'
import equityConfig from './components/equityConfig.vue'
import { getCardconfigByGroupId, getMemberPoolExList, saveCardconfig, stagingCardconfig } from '@/api/member'
import { getRes, updateRes } from '@/api/system'

export default {
  components: {
    groupBaseConfig,
    contentConfig,
    cardFieldConfig,
    equityConfig,
  },
  data () {
    return {
      // 集团ID
      groupId: this.$route.query.mgroupID ? parseInt(this.$route.query.mgroupID) : undefined,
      // 表单对象
      form: {},
      // 表单校验规则
      rules: {},
      // 覆盖项目自定义校验规则
      busPoolBrandConfigListIndexValueCustomValidator: {
        validator: (rule, value, callback) => {
          if (this.tabsActive === rule.field.split('.')[1]) { // 只校验当前选中TAB下的覆盖项目
            if (value?.length) {
              value.forEach(item => {
                if (!item.brandId) {
                  callback(new Error('请完善微信商圈子品牌ID'))
                }
              })
              callback()
            } else {
              callback()
            }
          } else {
            callback()
          }
        },
        trigger: ['change', 'blur'],
      },
      // 当前选中会员池TAB
      tabsActive: '0',
      // 提交按钮loading
      loading: false,
    };
  },
  computed: {},
  created () {
    this.getCardConfig()
  },
  mounted () { },
  methods: {
    /**
     * 查询微信会员卡配置
     */
    async getCardConfig () {
      const para = {}
      para.groupId = this.groupId
      const res = await getCardconfigByGroupId(para)
      if (res.bizCode === 1) {
        // 查询会员池映射关系集合
        const poolsRes = await getMemberPoolExList(para)
        if (poolsRes.bizCode === 1) {
          // 数据源处理
          res.data.list = res.data.list?.map((item) => {
            // 通过会员池映射关系集合匹配会员池下面的项目集合
            const mallList = poolsRes.data.find(poolItem => {
              return poolItem.id === item.userBusinessId
            }).mallList || []
            item.busPoolBrandConfigList = mallList.map(mallItem => {
              mallItem.mallId = mallItem.id
              mallItem.brandId = item.busPoolBrandConfigList?.find(brandItem => {
                return brandItem.mallId === mallItem.id
              })?.brandId
              return mallItem
            })
            // 自身基础数据处理
            item.cardBackgroundConfigList = item.cardBackgroundConfigList?.map((item, index) => {
              item.key = index
              item.title = item.title?.substr(0, 5) || ''
              return item
            }) || []
            item.wxOpenCardFieldList = item.wxOpenCardFieldList || []
            return item
          }) || []
          this.form = Object.assign({}, res.data)
          this.$nextTick(() => {
            this.form.list.forEach(async (item, index) => {
              // 给每个会员池下面的组件表单赋值
              this.$refs[`groupBaseConfig${index}`][0].form = item
              this.$refs[`groupBaseConfig${index}`][0]._parentFormList = this.form.list // 这个组件赋值特殊的多设置了一个_parentFormList属性，为了在组件中可以做去重校验
              this.$refs[`contentConfig${index}`][0].form = item
              this.$refs[`cardFieldConfig${index}`][0].form = item
              this.$refs[`equityConfig${index}`][0].form = item
              // 设置3个系统功能组件的值
              const pointJumpSysData = Boolean(item.bonusRedirectSysFunctionRes?.sysFunctionResId) && (await getRes({ resIDList: [item.bonusRedirectSysFunctionRes.sysFunctionResId] }))?.d[0]
              const selfPointSysData = Boolean(item.bonusExchangeSysFunctionRes?.sysFunctionResId) && (await getRes({ resIDList: [item.bonusExchangeSysFunctionRes.sysFunctionResId] }))?.d[0]
              const memberDiscountSysData = Boolean(item.promotionSysFunctionRes?.sysFunctionResId) && (await getRes({ resIDList: [item.promotionSysFunctionRes.sysFunctionResId] }))?.d[0]
              this.$refs[`equityConfig${index}`][0].pointJumpSysData = pointJumpSysData || {}
              this.$refs[`equityConfig${index}`][0].selfPointSysData = selfPointSysData || {}
              this.$refs[`equityConfig${index}`][0].memberDiscountSysData = memberDiscountSysData || {}
            })
          })
        } else {
          this.$message.error(poolsRes.msg);
        }
      } else {
        this.$message.error(res.msg);
      }
    },

    /**
     * 提交
     */
    async handleSubmit (index) {
      console.log(this.form)
      // pointJumpSys selfPointSys memberDiscountSys
      // 开始校验
      await this.$refs.form.validate()
      await this.$refs[`groupBaseConfig${index}`][0].$refs.form.validate()
      await this.$refs[`contentConfig${index}`][0].$refs.form.validate()
      await this.$refs[`cardFieldConfig${index}`][0].$refs.form.validate()
      await this.$refs[`equityConfig${index}`][0].$refs.form.validate()
      this.form.list[index].showBonus && await this.$refs[`equityConfig${index}`][0].$refs.pointJumpSys?.getRefForm().validate()
      this.form.list[index].showBonus && await this.$refs[`equityConfig${index}`][0].$refs.selfPointSys?.getRefForm().validate()
      this.form.list[index].showPromotion && await this.$refs[`equityConfig${index}`][0].$refs.memberDiscountSys?.getRefForm().validate()
      // 校验通过
      this.loading = true

      const item = { ...this.form.list[index] }
      if (item.showBonus) {
        // 获取2个系统功能组件的值
        var pointJumpSysData = this.$refs[`equityConfig${index}`][0].$refs.pointJumpSys?.getData()
        var selfPointSysData = this.$refs[`equityConfig${index}`][0].$refs.selfPointSys?.getData()
        // 换取funcId
        var pointJumpSysRes = pointJumpSysData && pointJumpSysData.OptionType !== '-1' && (await updateRes({ updateList: [{ ...pointJumpSysData }] }))?.d[0] // false || 65456
        var selfPointSysRes = selfPointSysData && selfPointSysData.OptionType !== '-1' && (await updateRes({ updateList: [{ ...selfPointSysData }] }))?.d[0] // false || 65456
      } else {
        delete item.bonusTitle
        delete item.bonusRedirectDesc
        delete item.bonusRedirectMiniAppId
        delete item.bonusExchangeDesc
        delete item.bonusExchangeMiniAppId
      }
      if (item.showPromotion) {
        // 获取1个系统功能组件的值
        var memberDiscountSysData = this.$refs[`equityConfig${index}`][0].$refs.memberDiscountSys?.getData()
        // 换取funcId
        var memberDiscountSysRes = memberDiscountSysData && memberDiscountSysData.OptionType !== '-1' && (await updateRes({ updateList: [{ ...memberDiscountSysData }] }))?.d[0] // false || 65456
      } else {
        delete item.promotionName
        delete item.promotionTitle
        delete item.promotionDesc
        delete item.promotionMiniAppId
      }
      item.bonusRedirectSysFunctionRes = item.showBonus ? {
        sysFunctionResId: pointJumpSysRes || null
      } : undefined
      item.bonusExchangeSysFunctionRes = item.showBonus ? {
        sysFunctionResId: selfPointSysRes || null
      } : undefined
      item.promotionSysFunctionRes = item.showPromotion ? {
        sysFunctionResId: memberDiscountSysRes || null
      } : undefined

      // 请求参数
      if (item.backup) delete item.id // 如果当前数据是暂存数据则删除暂存数据的主键ID再提交
      const para = {
        items: [item]
      }
      const res = await saveCardconfig(para)
      if (res.bizCode === 1) {
        await this.getCardConfig()
        this.$message.success('提交成功');
      } else {
        this.$message.error(res.msg);
      }
      this.loading = false
    },

    /**
     * 暂存
     */
    async handleStaging (index) {
      this.loading = true

      const item = { ...this.form.list[index] }
      if (item.showBonus) {
        // 获取2个系统功能组件的值
        var pointJumpSysData = this.$refs[`equityConfig${index}`][0].$refs.pointJumpSys?.getData()
        var selfPointSysData = this.$refs[`equityConfig${index}`][0].$refs.selfPointSys?.getData()
        // 换取funcId
        var pointJumpSysRes = pointJumpSysData && pointJumpSysData.OptionType !== '-1' && (await updateRes({ updateList: [{ ...pointJumpSysData }] }))?.d[0] // false || 65456
        var selfPointSysRes = selfPointSysData && selfPointSysData.OptionType !== '-1' && (await updateRes({ updateList: [{ ...selfPointSysData }] }))?.d[0] // false || 65456
      } else {
        delete item.bonusTitle
        delete item.bonusRedirectDesc
        delete item.bonusRedirectMiniAppId
        delete item.bonusExchangeDesc
        delete item.bonusExchangeMiniAppId
      }
      if (item.showPromotion) {
        // 获取1个系统功能组件的值
        var memberDiscountSysData = this.$refs[`equityConfig${index}`][0].$refs.memberDiscountSys?.getData()
        // 换取funcId
        var memberDiscountSysRes = memberDiscountSysData && memberDiscountSysData.OptionType !== '-1' && (await updateRes({ updateList: [{ ...memberDiscountSysData }] }))?.d[0] // false || 65456
      } else {
        delete item.promotionName
        delete item.promotionTitle
        delete item.promotionDesc
        delete item.promotionMiniAppId
      }
      item.bonusRedirectSysFunctionRes = item.showBonus ? {
        sysFunctionResId: pointJumpSysRes || null
      } : undefined
      item.bonusExchangeSysFunctionRes = item.showBonus ? {
        sysFunctionResId: selfPointSysRes || null
      } : undefined
      item.promotionSysFunctionRes = item.showPromotion ? {
        sysFunctionResId: memberDiscountSysRes || null
      } : undefined

      // 请求参数
      const para = {
        items: [item]
      }
      const res = await stagingCardconfig(para)
      if (res.bizCode === 1) {
        await this.getCardConfig()
        this.$message.success('暂存成功');
      } else {
        this.$message.error(res.msg);
      }
      this.loading = false
    }
  }
};
</script>

<style lang="scss" scoped>
.mg-box {
  padding-bottom: 60px;
}

.mg-con-box {
  display: flex;
  align-items: flex-start;

  .guide {
    flex: none;

    .guide-img {
      display: block;
      width: 500px;
      margin-bottom: 15px;
    }

    .guide-text {
      display: inline-block;
      padding-left: 76px;
    }
  }
}

.panel {
  padding: 0 20px;
  margin-bottom: 20px;

  .panel-title {
    padding: 10px 0;
    font-size: 16px;
    color: #303133;
    border-bottom: 1px solid #ddd;
    margin-bottom: 20px;
  }
}

.app-wrapper {
  .footer-btn {
    padding: 10px 0 10px 550px;
    background-color: #fff;
    border-top: 1px solid #ddd;
    position: fixed;
    right: 10px;
    bottom: 0;
    z-index: 999;
    transition: left 0.28s;
  }

  &.openSidebar {
    .footer-btn {
      left: 210px;
    }
  }

  &.hideSidebar {
    .footer-btn {
      left: 10px;
    }
  }
}

.tip-text {
  color: #737373;
  line-height: normal;
}
</style>
<style lang="scss">
.el-tabs__nav {
  white-space: break-spaces !important;
  position: static !important;
}
</style>
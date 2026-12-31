<template>
  <el-form ref="form" label-width="140px" :model="form" :rules="rules" :disabled="disabled">
    <el-form-item label="会员积分信息展示">
      <el-switch v-model="form.showBonus" :disabled="showBonusDisabled"></el-switch>
      <div class="tip-text">
        开启并提交后无法关闭
      </div>
    </el-form-item>
    <template v-if="form.showBonus">
      <el-form-item label="积分标题" prop="bonusTitle" key="bonusTitle"><!-- 这里多使用了个KEY是因为vue的diff算法问题导致动态表单复用原则导致校验失效 -->
        <el-input v-model.trim="form.bonusTitle" placeholder="" clearable maxlength="4" class="wd-300"></el-input>
        <div class="tip-text mg-t-6">
          不超过4个字，例如：我的积分
        </div>
      </el-form-item>
      <el-form-item label="积分跳转文案">
        <el-input v-model.trim="form.bonusRedirectDesc" placeholder="" clearable maxlength="8" class="wd-300"></el-input>
        <div class="tip-text mg-t-6">
          不超过8个字，例如：我的积分记录或是积分商城
        </div>
      </el-form-item>
      <el-form-item label="积分跳转页面">
        <el-select v-model="form.bonusRedirectMiniAppId" placeholder="请选择" clearable>
          <el-option
            v-for="item in wxMiniArr"
            :key="item.miniId"
            :label="item.name"
            :value="item.miniId">
          </el-option>
        </el-select>
        <system v-if="form.bonusRedirectMiniAppId" ref="pointJumpSys" :isShowNav="false" :mallID="mallId" :sysRes="pointJumpSysData" :disabled="disabled" style="display: inline-block;margin-left: 10px"></system>
        <div class="tip-text" :style="{ marginTop: form.bonusRedirectMiniAppId ? '-18px' : '6px' }">
          仅支持配置微信小程序页面，请先选择对应微信小程序再选择对应业务页面
        </div>
      </el-form-item>
      <el-form-item label="积分兑换文案" prop="bonusExchangeDesc">
        <el-input v-model.trim="form.bonusExchangeDesc" placeholder="" clearable maxlength="14" class="wd-300"></el-input>
        <div class="tip-text mg-t-6">
          不超过14个字，必须包含“=”号，例如100积分=1元
        </div>
      </el-form-item>
      <el-form-item label="自助积分页面">
        <el-select v-model="form.bonusExchangeMiniAppId" placeholder="请选择" clearable>
          <el-option
            v-for="item in wxMiniArr"
            :key="item.miniId"
            :label="item.name"
            :value="item.miniId">
          </el-option>
        </el-select>
        <system v-if="form.bonusExchangeMiniAppId" ref="selfPointSys" :isShowNav="false" :mallID="mallId" :sysRes="selfPointSysData" :disabled="disabled" style="display: inline-block;margin-left: 10px"></system>
        <div class="tip-text" :style="{ marginTop: form.bonusExchangeMiniAppId ? '-18px' : '6px' }">
          仅支持配置微信小程序页面，请配置例如扫码积分页面或拍照积分页面
        </div>
      </el-form-item>
    </template>
    <el-form-item label=""></el-form-item>
    <el-form-item label="会员优惠信息展示">
      <el-switch v-model="form.showPromotion" :disabled="showPromotionDisabled"></el-switch>
      <div class="tip-text">
        开启并提交后无法关闭
      </div>
    </el-form-item>
    <template v-if="form.showPromotion">
      <el-form-item label="会员优惠栏目名称" prop="promotionName">
        <el-radio-group v-model="form.promotionName">
          <el-radio :label="1">会员优惠</el-radio>
          <el-radio :label="2">会员专享</el-radio>
        </el-radio-group>
        <div class="tip-text">
          仅影响会员优惠栏目的展示名称为“会员优惠”还是“会员专享”
        </div>
      </el-form-item>
      <el-form-item label="会员优惠标题" prop="promotionTitle">
        <el-radio-group v-model="form.promotionTitle">
          <el-radio :label="1">会员活动</el-radio>
          <el-radio :label="2">会员价</el-radio>
        </el-radio-group>
        <div class="tip-text">
          仅影响会员优惠栏目下的标题展示文案为“会员活动”还是“会员价”
        </div>
      </el-form-item>
      <el-form-item label="会员优惠文案" prop="promotionDesc">
        <el-input v-model.trim="form.promotionDesc" placeholder="" clearable maxlength="8" class="wd-300"></el-input>
        <div class="tip-text mg-t-6">
          不超过8个字，例如：周三消费积分翻倍
        </div>
      </el-form-item>
      <el-form-item label="会员优惠页面" prop="promotionMiniAppId">
        <el-select v-model="form.promotionMiniAppId" placeholder="请选择" clearable>
          <el-option
            v-for="item in wxMiniArr"
            :key="item.miniId"
            :label="item.name"
            :value="item.miniId">
          </el-option>
        </el-select>
        <system v-if="form.promotionMiniAppId" ref="memberDiscountSys" :isShowNav="false" :mallID="mallId" :sysRes="memberDiscountSysData" :disabled="disabled" style="display: inline-block;margin-left: 10px"></system>
        <div class="tip-text" :style="{ marginTop: form.promotionMiniAppId ? '-18px' : '6px' }">
          建议配置例如该会员活动或优惠的线上页面或活动说明页面
        </div>
      </el-form-item>
    </template>
  </el-form>
</template>

<script>
import System from "@/components/System"
import { getWxMiniByMallId, getWxMiniListByGroupId } from '@/api/member'
export default {
  components: {
    System,
  },
  data() {
    return {
      // 项目ID
      mallId: this.$route.query.mallID ? parseInt(this.$route.query.mallID) : undefined,
      // 集团ID
      groupId: this.$route.query.mgroupID ? parseInt(this.$route.query.mgroupID) : undefined,
      // 微信小程序数据源
      wxMiniArr: [],
      // 表单对象
      form: {},
      // 表单校验规则
      rules: {
        bonusTitle: [{ required: true, message: '请输入积分标题', trigger: 'blur' }],
        bonusExchangeDesc: [
          { required: true, message: '请输入积分兑换文案', trigger: 'blur' },
          {
            validator: (rule, value, callback) => {
              if (value.includes('=')) {
                callback()
              } else {
                callback(new Error('积分兑换文案内容必须包含“=”号'))
              }
            },
            trigger: 'blur',
          },
        ],
        promotionName: [{ required: true, message: '请选择会员优惠栏目名称', trigger: 'change' }],
        promotionTitle: [{ required: true, message: '请选择会员优惠标题', trigger: 'change' }],
        promotionDesc: [{ required: true, message: '请输入会员优惠文案', trigger: 'blur' }],
        promotionMiniAppId: [{ required: true, message: '请选择会员优惠页面', trigger: 'change' }],
      },
      // 3个系统功能组件的值
      pointJumpSysData: {},
      selfPointSysData: {},
      memberDiscountSysData: {},
      // 会员积分信息展示 控件 是否禁用
      showBonusDisabled: false,
      // 会员优惠信息展示 控件 是否禁用
      showPromotionDisabled: false
    };
  },
  computed: {
    // 是否禁用
    disabled () {
      return this.mallId && this.form.configUsageMode === 2
    }
  },
  watch: {
    'form.id'(val) {
      if (val && !this.form.backup && this.form.showBonus) { // 有主键ID && 非草稿数据 && 需固定开关的字段初始状态
        this.showBonusDisabled = true
      }
      if (val && !this.form.backup && this.form.showPromotion) { // 有主键ID && 非草稿数据 && 需固定开关的字段初始状态
        this.showPromotionDisabled = true
      }
    }
  },
  created() {
    this.getWxMini()
  },
  mounted() {},
  methods: {
    // 查询微信小程序下拉数据源
    async getWxMini () {
      const para = {}
      para.mallId = this.mallId
      para.groupId = this.groupId
      const api = this.mallId ? getWxMiniByMallId : getWxMiniListByGroupId
      const res = await api(para)
      if (res.bizCode === 1) {
        if (this.mallId) {
          this.wxMiniArr = res.data || []
        } else {
          this.wxMiniArr = res.data || []
        }
      } else {
        this.$message.error(res.msg);
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.tip-text {
  color: #737373;
  line-height: normal;
}
</style>

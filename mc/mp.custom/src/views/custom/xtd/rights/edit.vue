<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ form.ID ? '编辑权益' : '新增权益' }}</h1>
        <span class="text-btn act" @click="goBack"><i class="el-icon-back"></i>返回列表</span>
      </div>
      <div class="rights-wrap" v-loading="loading">
        <el-form ref="form" :model="form" :rules="rules" label-width="100px" class="rights-form">

          <!-- ───────── 基础信息 ───────── -->
          <el-form-item label="权益名称" prop="Name">
            <el-input v-model="form.Name" placeholder="请输入权益名称" maxlength="30" show-word-limit class="w-input" />
          </el-form-item>
          <el-form-item label="状态" prop="Status">
            <el-radio-group v-model="form.Status">
              <el-radio :label="1">启用</el-radio>
              <el-radio :label="0">停用</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="是否精选" prop="IsFeatured">
            <el-switch v-model="form.IsFeatured" active-text="精选" inactive-text="非精选" />
            <span class="field-tip">精选权益可在 C 端权益中心精选列表展示</span>
          </el-form-item>
          <el-form-item label="所属分类" prop="CategoryID">
            <el-select v-model="form.CategoryID" placeholder="请选择分类" filterable clearable class="w-input">
              <el-option v-for="c in categories" :key="c.id" :value="c.id" :label="c.name" />
            </el-select>
          </el-form-item>
          <el-form-item label="展示期限" prop="DisplayType">
            <el-radio-group v-model="form.DisplayType" @change="onDisplayTypeChange">
              <el-radio :label="1">长期</el-radio>
              <el-radio :label="2">时间段</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item v-if="form.DisplayType === 2" label="起止时间" prop="timeRange">
            <el-date-picker
              v-model="form.timeRange"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="yyyy-MM-dd HH:mm:ss"
              class="w-input"
            />
          </el-form-item>
          <el-form-item label="适用卡级" prop="selectedCardLevels">
            <el-checkbox-group v-model="selectedCardLevels" @change="onSelectedCardLevelsChange">
              <el-checkbox v-for="c in cardLevels" :key="c.ID" :label="c.ID">{{ c.Title }}</el-checkbox>
            </el-checkbox-group>
          </el-form-item>
          <el-form-item label="权重" prop="Weight">
            <el-input-number v-model="form.Weight" :min="0" :controls="false" />
            <span class="field-tip">数字越大越靠前</span>
          </el-form-item>

          <el-divider />

          <!-- ───────── 权益内容 ───────── -->
          <el-form-item label="类型" prop="Type">
            <el-radio-group v-model="form.Type" @change="onTypeChange">
              <el-radio :label="1">海报</el-radio>
              <el-radio :label="2">月月领券</el-radio>
              <!-- <el-radio :label="3">积分换礼</el-radio> -->
            </el-radio-group>
          </el-form-item>

          <!-- Type=1：跳转地址 -->
          <el-form-item v-if="form.Type === 1" label="跳转地址" prop="RedirectUrl">
            <el-button type="primary" size="small" @click="openSysDialog('redirect')">
              {{ form.RedirectUrl ? '修改跳转地址' : '选择跳转地址' }}
            </el-button>
            <el-link v-if="form.RedirectUrl" type="primary" :underline="false" class="link-preview">{{ form.RedirectUrl }}</el-link>
          </el-form-item>

          <!-- Type=1：权益图片 -->
          <el-form-item v-if="form.Type === 1" label="权益图片" prop="CardLevels">
            <el-button type="primary" size="small" icon="el-icon-picture-outline" @click="openImgConfigDialog(form, 'card')">
              配置图片
            </el-button>
            <span class="cfg-status">
              <span v-if="cardConfigMode === 'single' && form.CommonImage" class="cfg-done">已配置</span>
              <span v-else-if="cardConfigMode === 'byLevel'" class="cfg-done">已配置（按卡级）</span>
              <span v-else class="cfg-empty">未配置</span>
            </span>
            <p class="form-tip">建议尺寸 694 × 336 像素</p>
          </el-form-item>

          <!-- Type=2：会员优惠 table -->
          <el-form-item v-if="form.Type === 2" label="会员优惠" prop="MemberPromotions">
            <el-table :data="form.MemberPromotions" border size="small" class="promo-table">
              <el-table-column label="优惠名称" prop="PromotionName" min-width="160" show-overflow-tooltip />
              <el-table-column label="图片配置" width="180">
                <template slot-scope="{ row }">
                  <span v-if="row.configMode === 'single' && row.CommonImage" class="cfg-done">已配置</span>
                  <span v-else-if="row.configMode === 'byLevel' && row.Images.some(i => i.Image)" class="cfg-done">已配置</span>
                  <span v-else class="cfg-empty">未配置</span>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="140">
                <template slot-scope="{ row }">
                  <el-button type="text" size="small" @click="openImgConfigDialog(row, 'promo')">配置图片</el-button>
                  <el-button type="text" size="small" class="btn-danger" @click="removePromotion('' + row.PromotionID)">移除</el-button>
                </template>
              </el-table-column>
            </el-table>
            <el-button type="primary" size="small" icon="el-icon-plus" style="margin-top:8px" @click="showPromotionDialog = true">添加优惠</el-button>
            <p class="form-tip">建议尺寸 192 × 192 像素</p>
          </el-form-item>

          <!-- Type=2：月月领券背景图 -->
          <el-form-item v-if="form.Type === 2" label="背景图" prop="Backgrounds">
            <el-button type="primary" size="small" icon="el-icon-picture-outline" @click="openImgConfigDialog(form, 'bg2')">
              配置背景图
            </el-button>
            <span class="cfg-status">
              <span v-if="bgConfigMode === 'single' && form.CommonBackground" class="cfg-done">已配置</span>
              <span v-else-if="bgConfigMode === 'byLevel' && form.Backgrounds.some(i => i.Image)" class="cfg-done">已配置（按卡级）</span>
              <span v-else class="cfg-empty">未配置</span>
            </span>
            <p class="form-tip">建议尺寸 718 × 304 像素</p>
          </el-form-item>

          <!-- Type=3：礼品 table（暂时注释）
          <el-form-item v-if="form.Type === 3" label="换礼礼品" prop="Gifts">
            <el-table :data="form.Gifts" border size="small" class="gift-table">
              <el-table-column label="礼品名称" prop="GiftName" min-width="200" show-overflow-tooltip />
              <el-table-column label="礼品ID" prop="GiftID" width="120" />
              <el-table-column label="操作" width="80">
                <template slot-scope="{ row }">
                  <el-button type="text" size="small" class="btn-danger" @click="removeGift(row.GiftID)">移除</el-button>
                </template>
              </el-table-column>
            </el-table>
            <el-button type="primary" size="small" icon="el-icon-plus" style="margin-top:8px" @click="showGiftDialog = true">添加礼品</el-button>
          </el-form-item>

          Type=3：积分换礼背景图
          <el-form-item v-if="form.Type === 3" label="背景图" prop="Backgrounds">
            <el-button type="primary" size="small" icon="el-icon-picture-outline" @click="openImgConfigDialog(form, 'bg3')">
              配置背景图
            </el-button>
            <span class="cfg-status">
              <span v-if="bgConfigMode === 'single' && form.CommonBackground" class="cfg-done">已配置</span>
              <span v-else-if="bgConfigMode === 'byLevel' && form.Backgrounds.some(i => i.Image)" class="cfg-done">已配置（按卡级）</span>
              <span v-else class="cfg-empty">未配置</span>
            </span>
            <p class="form-tip">建议尺寸 716 × 832 像素</p>
          </el-form-item>

          Type=3：广告图（内嵌，不弹窗）
          <el-form-item v-if="form.Type === 3" label="广告图" prop="AdImage">
            <custom-upload
              :ShowSty="{ width: 208, height: 100 }"
              :height="0"
              :width="0"
              fKey="AdImage"
              :value="form"
            />
            <p class="form-tip">积分换礼广告图，单张</p>
          </el-form-item>

          Type=3：广告跳转地址
          <el-form-item v-if="form.Type === 3" label="广告跳转" prop="AdRedirectUrl">
            <el-button type="primary" size="small" @click="openSysDialog('ad')">
              {{ form.AdRedirectUrl ? '修改跳转地址' : '选择跳转地址' }}
            </el-button>
            <el-link v-if="form.AdRedirectUrl" type="primary" :underline="false" class="link-preview">{{ form.AdRedirectUrl }}</el-link>
          </el-form-item>
          -->

          <div class="form-actions">
            <el-button type="primary" :loading="submitting" @click="handleSubmit">保 存</el-button>
            <el-button @click="goBack">取 消</el-button>
          </div>
        </el-form>
      </div>
    </div>

    <!-- 地址选择弹窗 -->
    <el-dialog title="选择跳转地址" :visible.sync="sysDialogVisible" width="680px" append-to-body>
      <custom-system
        v-if="sysDialogVisible"
        ref="sysDialogRef"
        :key="sysDialogType + '-' + form.ID"
        :defaultUrl="sysDialogType === 'redirect' ? form.RedirectUrl : form.AdRedirectUrl"
      />
      <span slot="footer">
        <el-button @click="sysDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="confirmSysDialog">确 定</el-button>
      </span>
    </el-dialog>

    <!-- 选择优惠弹窗 -->
    <el-dialog width="70%" title="选择优惠" :visible.sync="showPromotionDialog" append-to-body>
      <detail33 @selectDetailHandle="onSelectPromotion" :detailType="33" :mallId="'' + mallId" />
    </el-dialog>

    <!-- 图片配置弹窗（权益图 / 优惠图 / 背景图通用） -->
    <el-dialog
      :title="imgConfigTitle"
      :visible.sync="imgConfigVisible"
      width="620px"
      append-to-body
      @close="imgConfigPromo = null; imgConfigMode = null"
    >
      <img-config-panel
        v-if="imgConfigPanel"
        :mode="imgConfigPanel.mode"
        :common-key="imgConfigPanel.commonKey"
        :common-value="imgConfigPanel.commonValue"
        :list="imgConfigPanel.list"
        :show-sty="imgConfigPanel.showSty"
        :tip="imgConfigPanel.tip"
        :tab-label="cardTabLabel"
        @update:mode="onImgConfigModeChange"
      />
      <span slot="footer">
        <el-button type="primary" @click="imgConfigVisible = false">完 成</el-button>
      </span>
    </el-dialog>

    <!-- 选择礼品弹窗（Type=3，暂时注释）
    <select-gift :visible="showGiftDialog" @SelectRow="onSelectGift" @Close="showGiftDialog = false" />
    -->
  </div>
</template>

<script>
import { getRights, saveRights, queryCategoryList } from '@/api/xtd3-rights-api'
import { getMemberCardConfig } from '@/api/common'
import { formatImgUrl } from '@/utils'
import customUpload from '@/components/customUploadV2'
import customSystem from '@/components/custom-systemV2'
import detail33 from '@/components/System/detail33.vue'
import SelectGift from '@/components/SelectGift/index.vue'
import ImgConfigPanel from './components/ImgConfigPanel.vue'
import { mapGetters } from 'vuex'

export default {
  name: 'XTD3RightsEdit',
  components: { customUpload, customSystem, detail33, SelectGift, ImgConfigPanel },
  computed: {
    ...mapGetters(['mallId']),
    // 图片配置弹窗的差异化参数（背景图 / 权益图 / 优惠图 三种场景归一）
    imgConfigPanel() {
      const mode = this.imgConfigMode
      if (!mode) return null
      // 背景图：月月领券(bg2) / 积分换礼(bg3)
      if (mode === 'bg2' || mode === 'bg3') {
        return {
          mode: this.bgConfigMode,
          commonKey: 'CommonBackground',
          commonValue: this.form,
          list: this.form.Backgrounds,
          showSty: { width: 240, height: 102 },
          tip: '建议尺寸 718 × 304 像素'
        }
      }
      // 权益图 / 优惠图
      const target = this.imgConfigTarget
      if (!target) return null
      const isCard = mode === 'card'
      return {
        mode: isCard ? this.cardConfigMode : target.configMode,
        commonKey: 'CommonImage',
        commonValue: isCard ? this.form : target,
        list: target.Images || [],
        showSty: isCard ? { width: 347, height: 168 } : { width: 192, height: 192 },
        tip: isCard ? '建议尺寸 694 × 336 像素' : '建议尺寸 192 × 192 像素'
      }
    }
  },
  data() {
    const validateCardLevels = (rule, value, callback) => {
      // Type=2（月月领券）/Type=3（积分换礼）图片挂在各优惠上，本校验只管 Type=1
      if (this.form.Type === 2 || this.form.Type === 3) {
        callback()
        return
      }
      // 统一一张图模式：只校验公共图片
      if (this.cardConfigMode === 'single') {
        if (!this.form.CommonImage) {
          callback(new Error('请上传图片'))
          return
        }
        callback()
        return
      }
      // 按卡级模式：至少勾选一个卡级，且每个已勾选卡级都要有图片
      if (!this.selectedCardLevels.length) {
        callback(new Error('请至少勾选一个卡级'))
        return
      }
      if (!value || !value.length) {
        callback(new Error('至少配置一个卡级-图片'))
        return
      }
      for (const item of value) {
        if (!item.Image) {
          callback(new Error('请上传卡级图片'))
          return
        }
      }
      callback()
    }
    // Type=2：优惠必填且每个优惠都要配图
    const validatePromotions = (rule, value, callback) => {
      if (this.form.Type !== 2) {
        callback()
        return
      }
      if (!value || !value.length) {
        callback(new Error('请至少添加一个优惠'))
        return
      }
      if (!this.selectedCardLevels.length) {
        callback(new Error('请至少勾选一个卡级'))
        return
      }
      for (const p of value) {
        const label = p.PromotionName || p.PromotionID
        if (p.configMode === 'single') {
          if (!p.CommonImage) {
            callback(new Error(`请为「${label}」上传图片`))
            return
          }
        } else {
          if (!p.Images || !p.Images.length || p.Images.some(i => !i.Image)) {
            callback(new Error(`请为「${label}」的每个卡级上传图片`))
            return
          }
        }
      }
      callback()
    }
    // Type=2/3：背景图必填（统一图模式校验 CommonBackground，按卡级模式校验每个卡级）
    const validateBackgrounds = (rule, value, callback) => {
      if (this.form.Type !== 2 && this.form.Type !== 3) {
        callback()
        return
      }
      if (this.bgConfigMode === 'single') {
        if (!this.form.CommonBackground) {
          callback(new Error('请上传背景图'))
          return
        }
        callback()
        return
      }
      if (!value || !value.length || value.some(i => !i.Image)) {
        callback(new Error('请为每个卡级上传背景图'))
        return
      }
      callback()
    }
    // Type=3：礼品必填
    const validateGifts = (rule, value, callback) => {
      if (this.form.Type !== 3) {
        callback()
        return
      }
      if (!value || !value.length) {
        callback(new Error('请至少添加一个礼品'))
        return
      }
      callback()
    }
    return {
      loading: false,
      submitting: false,
      cardLevels: [],
      categories: [],
      showPromotionDialog: false,
      showGiftDialog: false,
      activePromoTab: '',
      cardConfigMode: 'single',
      selectedCardLevels: [],
      // 图片配置弹窗（通用）
      imgConfigVisible: false,
      imgConfigMode: null,      // 'card' | 'promo' | 'bg2' | 'bg3'
      imgConfigTarget: null,    // card/promo 时的目标对象
      imgConfigTitle: '配置图片',
      imgConfigPromo: null,     // 兼容旧引用，保留
      bgConfigMode: 'byLevel',
      // 地址选择弹窗
      sysDialogVisible: false,
      sysDialogType: 'redirect',
      form: this.defaultForm(),
      rules: {
        Name: [{ required: true, message: '请输入权益名称', trigger: 'blur' }],
        Status: [{ required: true, message: '请选择状态', trigger: 'change' }],
        DisplayType: [{ required: true, message: '请选择展示期限', trigger: 'change' }],
        CategoryID: [{ required: true, message: '请选择分类', trigger: 'change' }],
        Type: [{ required: true, message: '请选择类型', trigger: 'change' }],
        MemberPromotions: [{ validator: validatePromotions, trigger: 'change' }],
        Gifts: [{ validator: validateGifts, trigger: 'change' }],
        CardLevels: [{ validator: validateCardLevels, trigger: 'change' }],
        Backgrounds: [{ validator: validateBackgrounds, trigger: 'change' }]
      }
    }
  },
  async created() {
    this.loadCategories()
    await this.loadCardLevels()
    if (this.$route.query.id) {
      await this.loadDetail(Number(this.$route.query.id))
    } else {
      // 新增：默认统一一张图，卡级模式默认全选备用
      this.selectedCardLevels = this.cardLevels.map(c => c.ID)
      this.syncCardLevelsBySelection()
    }
  },
  methods: {
    formatImgUrl,
    defaultForm() {
      return {
        ID: 0,
        Name: '',
        Status: 1,
        IsFeatured: false,
        DisplayType: 1,
        timeRange: null,
        Weight: 0,
        Type: 1,
        RedirectUrl: '',
        CategoryID: undefined,
        MemberPromotions: [], // Type=2：[{ PromotionID, PromotionName, configMode, CommonImage, activeTab, Images:[{CardLevelID, Image}] }]
        Gifts: [], // Type=3：[{ GiftID, GiftName }]
        CommonImage: null,
        CardLevels: [],
        Backgrounds: [], // Type=2/3：按卡级背景图 [{CardLevelID, Image}]
        CommonBackground: null, // Type=2/3 统一一张背景图
        AdImage: null, // Type=3 广告图（单张）
        AdRedirectUrl: '' // Type=3 广告跳转地址
      }
    },
    async loadCardLevels() {
      try {
        const res = await getMemberCardConfig({})
        if (res.d && res.d.bizCode === 1) {
          this.cardLevels = res.d.data || []
        }
      } catch (e) {}
    },
    async loadCategories() {
      try {
        const res = await queryCategoryList({})
        if (res.d && res.d.bizCode === 1) {
          this.categories = res.d.data.list || []
        }
      } catch (e) {}
    },
    async loadDetail(id) {
      this.loading = true
      try {
        const res = await getRights({ ID: id })
        if (res.d && res.d.bizCode === 1) {
          const d = res.d.data
          this.form = {
            ID: d.id,
            Name: d.name,
            Status: d.status,
            IsFeatured: !!d.isFeatured,
            DisplayType: d.displayType,
            timeRange: (d.startTime && d.endTime) ? [d.startTime, d.endTime] : null,
            Weight: d.weight,
            Type: d.type,
            RedirectUrl: d.redirectUrl,
            CategoryID: d.categoryID,
            MemberPromotions: (d.memberPromotions || []).map(p => this.buildPromotion(p)),
            Gifts: (d.gifts || []).map(g => ({ GiftID: g.giftID, GiftName: g.giftName })),
            CommonImage: null,
            CardLevels: (d.cardLevels || []).map(cl => ({ CardLevelID: Number(cl.cardLevelID), Image: cl.image })),
            Backgrounds: (d.backgrounds || []).map(bg => ({ CardLevelID: Number(bg.cardLevelID), Image: bg.image })),
            CommonBackground: null,
            AdImage: d.adImage || null,
            AdRedirectUrl: d.adRedirectUrl || ''
          }
          // 适用卡级（与类型无关）：只根据详情返回的 cardLevels 确定勾选，不从图片反推
          this.selectedCardLevels = this.cardLevels
            .filter(c => this.form.CardLevels.some(cl => cl.CardLevelID === c.ID))
            .map(c => c.ID)
          if (!this.selectedCardLevels.length) {
            // 详情 cardLevels 为空：无适用卡级，图片等全部重置为初始值
            this.form.CardLevels = []
            this.form.CommonImage = null
            this.form.Backgrounds = []
            this.form.CommonBackground = null
            this.form.MemberPromotions.forEach(p => {
              p.Images = []
              p.CommonImage = null
              p.configMode = 'single'
            })
            this.cardConfigMode = 'single'
            this.bgConfigMode = 'byLevel'
          } else {
            // 图片模式判定（与类型无关）：字段有值则判定，统一图优先，再按卡级
            // 权益图（CardLevels 有值才处理，否则保持默认 single）
            if (this.form.CardLevels.length > 0) {
              const imgs = this.form.CardLevels.map(c => c.Image).filter(Boolean)
              const allSame = imgs.length === this.form.CardLevels.length &&
                imgs.every(img => img === imgs[0])
              if (allSame) {
                this.cardConfigMode = 'single'
                this.form.CommonImage = imgs[0]
              } else {
                this.cardConfigMode = 'byLevel'
              }
            }
            // 背景图（Backgrounds 有值才处理，否则保持默认 byLevel）
            if (this.form.Backgrounds.length > 0) {
              const bgs = this.form.Backgrounds.map(b => b.Image).filter(Boolean)
              const bgAllSame = bgs.length === this.form.Backgrounds.length &&
                bgs.every(img => img === bgs[0])
              if (bgAllSame) {
                this.bgConfigMode = 'single'
                this.form.CommonBackground = bgs[0]
              } else {
                this.bgConfigMode = 'byLevel'
              }
            }
            this.syncCardLevelsBySelection()
          }
        } else {
          this.$message.error(res.d ? res.d.msg : '加载失败')
        }
      } finally {
        this.loading = false
      }
    },
    // 依据勾选的卡级同步 form.CardLevels：保留已选卡级的图片，剔除未选的
    syncCardLevelsBySelection() {
      const existed = this.form.CardLevels || []
      const selected = this.selectedCardLevels.map(s => '' + s)
      // 按 cardLevels 原始顺序排列勾选的卡级，页签顺序更稳定
      this.form.CardLevels = this.cardLevels
        .filter(c => selected.includes('' + c.ID))
        .map(c => {
          const hit = existed.find(item => '' + item.CardLevelID === '' + c.ID)
          return hit || { CardLevelID: c.ID, Image: null }
        })
      // Type=2/3：同步每个优惠的按卡级图片列表
      this.form.MemberPromotions.forEach(p => this.syncPromotionImages(p))
      // Type=2/3：同步按卡级背景图列表
      this.syncBackgroundsBySelection()
      // 确保 activeCardTab 指向有效页签
      if (!this.form.CardLevels.find(item => 'cl-' + item.CardLevelID === this.activeCardTab)) {
        this.activeCardTab = this.form.CardLevels[0] ? 'cl-' + this.form.CardLevels[0].CardLevelID : ''
      }
    },
    // 依据勾选的卡级同步 form.Backgrounds：保留已选卡级的背景图，剔除未选的
    syncBackgroundsBySelection() {
      const existed = this.form.Backgrounds || []
      const selected = this.selectedCardLevels.map(s => '' + s)
      this.form.Backgrounds = this.cardLevels
        .filter(c => selected.includes('' + c.ID))
        .map(c => {
          const hit = existed.find(item => '' + item.CardLevelID === '' + c.ID)
          return hit || { CardLevelID: c.ID, Image: null }
        })
      const last = this.form.Backgrounds.length - 1
      if (!this.form.Backgrounds.find(item => 'bg-' + item.CardLevelID === this.activeBgTab)) {
        this.activeBgTab = last >= 0 ? 'bg-' + this.form.Backgrounds[last].CardLevelID : 'bg-'
      }
    },
    // 依据勾选的卡级同步单个优惠的 Images：保留已选卡级的图片，剔除未选的
    syncPromotionImages(p) {
      const existed = p.Images || []
      const selected = this.selectedCardLevels.map(s => '' + s)
      p.Images = this.cardLevels
        .filter(c => selected.includes('' + c.ID))
        .map(c => {
          const hit = existed.find(item => '' + item.CardLevelID === '' + c.ID)
          return hit || { CardLevelID: c.ID, Image: null }
        })
      const last = p.Images.length - 1
      if (!p.Images.find(item => 'p' + p.PromotionID + '-' + item.CardLevelID === p.activeTab)) {
        p.activeTab = last >= 0 ? 'p' + p.PromotionID + '-' + p.Images[last].CardLevelID : 'p' + p.PromotionID + '-'
      }
    },
    // 构造优惠对象（含图片配置模式与按卡级图片），用于新增/回显
    buildPromotion(src) {
      const images = (src.images || []).map(img => ({ CardLevelID: Number(img.cardLevelID), Image: img.image }))
      const nonEmpty = images.map(i => i.Image).filter(Boolean)
      // 回显模式判定：所有卡级图片一致且非空 → 统一一张图，否则按卡级
      const allSame = images.length > 0 &&
        nonEmpty.length === images.length &&
        nonEmpty.every(img => img === nonEmpty[0])
      return {
        PromotionID: src.promotionID != null ? src.promotionID : src.PromotionID,
        PromotionName: src.promotionName != null ? src.promotionName : src.PromotionName,
        configMode: allSame ? 'single' : (images.length ? 'byLevel' : 'single'),
        CommonImage: allSame ? nonEmpty[0] : null,
        activeTab: 'p' + (src.promotionID != null ? src.promotionID : src.PromotionID) + '-' + (images[0] ? images[0].CardLevelID : ''),
        Images: images
      }
    },
    onSelectedCardLevelsChange() {
      this.syncCardLevelsBySelection()
    },
    cardTabLabel(item, idx) {
      if (item.CardLevelID) {
        const hit = this.cardLevels.find(c => c.ID === item.CardLevelID)
        if (hit) return hit.Title
      }
      return `卡级${idx + 1}`
    },
    // 图片配置弹窗切换「统一图 / 按卡级」，写回对应场景的 configMode
    onImgConfigModeChange(val) {
      const mode = this.imgConfigMode
      if (mode === 'bg2' || mode === 'bg3') {
        this.bgConfigMode = val
      } else if (mode === 'card') {
        this.cardConfigMode = val
      } else if (this.imgConfigTarget) {
        this.imgConfigTarget.configMode = val
      }
    },
    onDisplayTypeChange(val) {
      if (val === 1) {
        this.form.timeRange = null
      }
    },
    onTypeChange(val) {
      if (val !== 2) {
        this.form.MemberPromotions = []
      }
      if (val !== 3) {
        this.form.Gifts = []
      }
      // 切到 Type=2/3：确保背景图按当前勾选卡级初始化
      if (val === 2 || val === 3) {
        this.syncBackgroundsBySelection()
      }
    },
    onSelectPromotion(select) {
      // 累加优惠，已存在则跳过；新优惠按当前勾选卡级初始化图片列表
      if (this.form.MemberPromotions.some(p => String(p.PromotionID) === String(select.ID))) {
        this.showPromotionDialog = false
        return
      }
      const p = this.buildPromotion({ promotionID: select.ID, promotionName: select.Name, images: [] })
      this.syncPromotionImages(p)
      this.form.MemberPromotions.push(p)
      this.showPromotionDialog = false
    },
    removePromotion(promotionID) {
      this.form.MemberPromotions = this.form.MemberPromotions
        .filter(p => String(p.PromotionID) !== String(promotionID))
    },
    onSelectGift(row) {
      if (this.form.Gifts.some(g => String(g.GiftID) === String(row.ID))) {
        this.showGiftDialog = false
        return
      }
      this.form.Gifts.push({ GiftID: row.ID, GiftName: row.Name })
      this.showGiftDialog = false
    },
    removeGift(giftID) {
      this.form.Gifts = this.form.Gifts.filter(g => String(g.GiftID) !== String(giftID))
    },
    handleSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) return
        // 跳转地址（Type=1）
        let redirectUrl = this.form.RedirectUrl
        let adRedirectUrl = this.form.AdRedirectUrl
        const payload = {
          ID: this.form.ID,
          Name: this.form.Name,
          Status: this.form.Status,
          IsFeatured: this.form.IsFeatured,
          DisplayType: this.form.DisplayType,
          StartTime: this.form.DisplayType === 2 && this.form.timeRange ? this.form.timeRange[0] : null,
          EndTime: this.form.DisplayType === 2 && this.form.timeRange ? this.form.timeRange[1] : null,
          Weight: this.form.Weight,
          Type: this.form.Type,
          RedirectUrl: this.form.Type === 1 ? redirectUrl : null,
          CategoryID: this.form.CategoryID,
          // Type=2：优惠带按卡级图片
          MemberPromotions: this.form.Type === 2
            ? this.form.MemberPromotions.map(p => ({
              PromotionID: p.PromotionID,
              PromotionName: p.PromotionName,
              Images: p.configMode === 'single'
                ? p.Images.map(item => ({ CardLevelID: item.CardLevelID, Image: p.CommonImage }))
                : p.Images.map(item => ({ CardLevelID: item.CardLevelID, Image: item.Image }))
            }))
            : null,
          // Type=3：礼品列表
          Gifts: this.form.Type === 3
            ? this.form.Gifts.map(g => ({ GiftID: g.GiftID, GiftName: g.GiftName }))
            : null,
          // Type=2/3：背景图（统一一张图=下发到所有勾选卡级）
          Backgrounds: (this.form.Type === 2 || this.form.Type === 3)
            ? (this.bgConfigMode === 'single'
              ? this.form.Backgrounds.map(item => ({ CardLevelID: item.CardLevelID, Image: this.form.CommonBackground }))
              : this.form.Backgrounds.map(item => ({ CardLevelID: item.CardLevelID, Image: item.Image })))
            : null,
          // Type=3：广告图 + 广告跳转地址
          AdImage: this.form.Type === 3 ? this.form.AdImage : null,
          AdRedirectUrl: this.form.Type === 3 ? adRedirectUrl : null,
          // Type=1：权益图（统一一张图/按卡级）
          CardLevels: this.form.Type === 1
            ? (this.cardConfigMode === 'single'
              ? this.form.CardLevels.map(item => ({ CardLevelID: item.CardLevelID, Image: this.form.CommonImage }))
              : this.form.CardLevels.map(item => ({ CardLevelID: item.CardLevelID, Image: item.Image })))
            : []
        }
        this.submitting = true
        try {
          const res = await saveRights(payload)
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('保存成功')
            this.goBack()
          } else {
            this.$message.error(res.d ? res.d.msg : '保存失败')
          }
        } finally {
          this.submitting = false
        }
      })
    },
    goBack() {
      // 剔除 id，避免把编辑态的 id 带回列表 URL，进而污染后续新增
      const { id, ...query } = this.$route.query
      this.$router.push({ path: '/a/custom/xtd/rightsList', query })
    },
    // 打开地址选择弹窗
    openSysDialog(type) {
      this.sysDialogType = type
      this.sysDialogVisible = true
    },
    async confirmSysDialog() {
      const ref = this.$refs.sysDialogRef
      if (ref) {
        const sysData = await ref.getSysfunctionDataUrl()
        const url = sysData ? (sysData.Url || '') : ''
        if (this.sysDialogType === 'redirect') {
          this.form.RedirectUrl = url
        } else {
          this.form.AdRedirectUrl = url
        }
      }
      this.sysDialogVisible = false
    },
    // 打开通用图片配置弹窗
    // mode: 'card'=权益图, 'promo'=优惠图, 'bg2'=月月领券背景, 'bg3'=积分换礼背景
    openImgConfigDialog(target, mode) {
      this.imgConfigMode = mode
      const titleMap = { card: '配置权益图片', promo: '配置优惠图片', bg2: '配置背景图', bg3: '配置背景图' }
      this.imgConfigTitle = (mode === 'promo' && target.PromotionName) ? target.PromotionName : (titleMap[mode] || '配置图片')
      if (mode === 'card') {
        // 权益图：用 form 本身，Images 用 CardLevels
        if (!target.configMode) target.configMode = this.cardConfigMode
        target.Images = this.form.CardLevels
      } else if (mode === 'promo') {
        if (!target.configMode) target.configMode = 'single'
        // tab name 用纯 CardLevelID，取第一个作为默认选中
        this.imgConfigActiveTab = (target.Images && target.Images[0]) ? '' + target.Images[0].CardLevelID : ''
      } else {
        // bg2 / bg3：背景图，初始化 bgConfigMode
        if (!this.bgConfigMode) this.bgConfigMode = 'byLevel'
      }
      this.imgConfigTarget = target
      this.imgConfigVisible = true
    }
  }
}
</script>

<style scoped>
.rights-wrap {
  padding: 38px 32px 32px;
}
.rights-form {
  max-width: 820px;
}
.rights-form .el-form-item {
  margin-bottom: 20px;
}
.w-input {
  width: 400px;
}
.field-tip {
  margin-left: 10px;
  font-size: 12px;
  color: #909399;
}
.tag-box {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px;
}
.radio-group-mb {
  display: block;
  margin-bottom: 10px;
}
/* 优惠 Tab 容器 */
.promo-tab-wrap {
  position: relative;
}
.promo-add-btn {
  margin-top: 8px;
}
/* col 布局图片区 */
.img-col-row {
  margin-top: 8px;
}
.img-col-item {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-bottom: 8px;
}
.img-col-label {
  font-size: 12px;
  color: #606266;
  font-weight: 500;
}
/* 缩略图预览 */
.img-thumb {
  width: 120px;
  height: 60px;
  object-fit: cover;
  border: 1px solid #dcdfe6;
  border-radius: 3px;
}
.img-thumb--bg {
  width: 80px;
  height: 100px;
}
.link-preview {
  margin-left: 10px;
  font-size: 12px;
  color: #909399;
  word-break: break-all;
}
/* 上传弹窗内容区 */
.img-dialog-body {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 8px 0 4px;
}
.img-dialog-tip {
  margin-top: 10px;
}
.form-tip {
  font-size: 12px;
  color: #909399;
  margin-top: 6px;
  line-height: 1.5;
}
.form-actions {
  display: flex;
  gap: 12px;
  margin-top: 68px;
  margin-left: 100px;
}
/* 优惠/礼品 table */
.promo-table,
.gift-table {
  max-width: 600px;
}
.cfg-done {
  color: #67c23a;
  font-size: 12px;
   margin-left: 20px;
}
.cfg-empty {
  color: #c0c4cc;
  font-size: 12px;
  margin-left: 20px;
  color: #f56c6c;
}
.btn-danger {
  color: #f56c6c;
}
</style>

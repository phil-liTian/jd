<template>
  <div class="headerBox dis_flex" v-if="isShowHead">
    <!-- <div class="logo">
      <a class="dis_flex_center" :href="projectlisturl" target="_self">
        <img src="../assets/images/eyelogo.png" alt />
      </a>
    </div> -->
    <!-- <div class="name dis_flex">
      <h3 class="wordellipsis changespace">
        {{ basicInfo.project.name }}
        <el-popover
          v-if="basicInfo.project && basicInfo.project.updateDate"
          popper-class="wenhao-pop"
          placement="right-start"
          title=""
          width="300"
          trigger="click"
        >
          <div class="project_info">
            {{ '数据更新时间: ' + basicInfo.project.updateDate }}
          </div>
          <div v-if="maintInfo" class="project_info">
            {{ '维保到期时间: ' + maintInfo.endTime }}
          </div>
          <div v-if="maintInfo" class="project_info project_info_status">
            {{ '维保状态: ' + maintInfo.maintStatusDesc }}
          </div>
          <i class="wenhao iconfont iconshizhong" slot="reference"></i>
        </el-popover>
      </h3>
    </div> -->
    <!-- <div class="nav" :key="analyKey">
      <el-menu v-if="system == 'bi'" class="el-menu-default" mode="horizontal" @select="handleSelect">
        <template v-for="(item, index) in headdata">
          <el-menu-item
            v-if="item.code !== 'analysis'"
            :index="index + 1 + ''"
            :class="{
              selected: itemKey == index,
            }"
            :key="index"
          >
            <a v-if="itemKey != index" :href="item.href">{{ item.title }}</a>
            <a v-if="itemKey == index">{{ item.title }}</a>
          </el-menu-item>
          <el-submenu
            :popper-class="'analysis-popper marginLeft' + item.children.length"
            v-if="item.code === 'analysis'"
            :index="index + 1 + ''"
            :class="{ selected: itemKey == index }"
            :key="index"
          >
            <template slot="title">
              <a>{{ item.title }}</a>
            </template>
            <headAnalysis :propdata="item" />
          </el-submenu>
        </template>
      </el-menu>
    </div> -->
    <div class="malls"><malls /></div>
    <div class="head-r">
      <ul class="dis_flex">
        <!-- <ShortUrl /> -->
        <!-- <li>
          <el-tooltip class="item" content="工作台" placement="bottom">
            <i @click="toWorkbench" class="iconfont iconshouye"></i>
          </el-tooltip>
        </li> -->
        <template v-if="system == 'bi'">
          <NewsIcon />
          <li>
            <el-tooltip class="item" effect="light" content="一键搜索" placement="bottom">
              <i @click="searchUser" class="iconfont iconchaxun"></i>
            </el-tooltip>
          </li>
          <li>
            <el-tooltip class="item" effect="light" content="帮助中心" placement="bottom">
              <i @click="openHelp" class="iconfont iconwenhao4"></i>
            </el-tooltip>
          </li>
          <li>
            <el-dropdown placement="bottom-end">
              <span class="el-dropdown-link">
                <i class="iconfont iconguanli"></i>
              </span>
              <el-dropdown-menu class="thmemBottomMenu" slot="dropdown" style="width: 100px;">
                <!-- <el-dropdown-item v-if="$commonJs._point('后台_权限管理_用户管理')">
                  <a :href="bigmanageurl1" target="_blank">用户管理</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="$commonJs._point('后台_权限管理_角色管理')">
                  <a :href="bigmanageurl2" target="_blank">角色管理</a>
                </el-dropdown-item> -->
                <!-- <el-dropdown-item v-if="$commonJs._point('BI_M0108') && $EnvIsMallcoo">
                  <a :href="subscribeurl" target="_blank">订阅管理</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="$commonJs._point('BI_M0111') && $EnvIsMallcoo">
                  <a :href="earlywarnurl" target="_blank">预警管理</a>
                </el-dropdown-item> -->
                <el-dropdown-item>
                  <a :href="bigmanageurl3" target="_blank">下载中心</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="$EnvIsMallcoo">
                  <a :href="bigmanageurl5" target="_blank">操作日志</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="$commonJs._point('BI报表_全局配置_皮肤管理')" @click.native="setdialogTheme">
                  <a>皮肤管理</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="$commonJs._point('BI报表_全局配置_计数单位')" @click.native="setdialogUnit">
                  <a>计数单位</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="$commonJs._point('BI_F0047')" @click.native="dialogwatermark = true">
                  <a>页面水印</a>
                </el-dropdown-item>
              </el-dropdown-menu>
            </el-dropdown>
          </li>
          <!-- <li @click="checkLang">{{ $t('language.name') }}</li> -->
        </template>
        <li class="user">
          <el-dropdown trigger="click" placement="bottom-end">
            <div class="el-dropdown-link dis_flex" v-if="basicInfo && basicInfo.user">
              <span>{{ basicInfo.user.name }}</span
              ><i class="el-icon-arrow-down el-icon--right"></i>
            </div>
            <el-dropdown-menu class="thmemBottomMenu" slot="dropdown" style="width: 100px;">
              <el-dropdown-item>
                <a :href="changepwd">修改密码</a>
              </el-dropdown-item>
              <el-dropdown-item @click.native="signout">
                <a>退出登录</a>
              </el-dropdown-item>
            </el-dropdown-menu>
          </el-dropdown>
        </li>
      </ul>
    </div>

    <el-dialog
      class="dialogTheme thmemBottomMenu"
      title="皮肤管理"
      :visible.sync="dialogTheme"
      width="600px"
      :close-on-click-modal="false"
      :append-to-body="true"
    >
      <div class="dialog-body">
        <div class="dialogitem">
          <label>高亮主色：</label>
          <div class="dialogitem-r dialogitem-r_mrb10">
            <el-radio v-model="radioMainColor" label="0">沉稳蓝</el-radio>
            <el-radio v-model="radioMainColor" label="1">活力橙</el-radio>
            <el-radio v-model="radioMainColor" label="2">明亮青</el-radio>
            <el-radio v-model="radioMainColor" label="3">浪漫红</el-radio>
            <el-radio v-model="radioMainColor" label="4">梦幻紫</el-radio>
          </div>
        </div>
        <div class="dialogitem">
          <label>同环比颜色：</label>
          <el-radio v-model="contrastColor" label="0">上升绿下降红</el-radio>
          <el-radio v-model="contrastColor" label="1">上升红下降绿</el-radio>
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="dialogTheme = false">取 消</el-button>
        <el-button type="primary" size="small" @click="setTheme">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      class="dialogUnit thmemBottomMenu"
      title="计数单位"
      :visible.sync="dialogUnit"
      width="600px"
      :close-on-click-modal="false"
      :append-to-body="true"
    >
      <div class="dialog-body">
        <div class="dialogitem">
          <label>计数单位选择：</label>
          <div class="dialogitem-r dialogitem-r_mrb10">
            <el-radio v-model="radioUnit" label="chinese">中国标准（万、亿）</el-radio>
            <el-radio v-model="radioUnit" label="international">国际标准（K、M，其中K表示千，M表示百万）</el-radio>
            <el-radio v-model="radioUnit" label="none">不显示计数单位</el-radio>
          </div>
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="dialogUnit = false">取 消</el-button>
        <el-button type="primary" size="small" @click="setUnit">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      class="dialogUnit thmemBottomMenu"
      title="页面水印"
      :visible.sync="dialogwatermark"
      width="600px"
      :close-on-click-modal="false"
      :append-to-body="true"
    >
      <div class="dialog-body">
        <div class="dialogitem dis_flex">
          <label>页面水印：</label>
          <div class="dialogitem-r dis_flex">
            <el-radio v-model="disableWatermark" :label="false">显示</el-radio>
            <el-radio v-model="disableWatermark" :label="true">不显示</el-radio>
          </div>
        </div>
        <div class="dialogitem dis_flex" v-if="!disableWatermark">
          <label>透明度：</label>
          <div class="dialogitem-r dis_flex">
            <el-slider v-model="watermarkOpacity" input-size="small" :min="10" :max="30" :show-tooltip="true" :format-tooltip="formatTooltip" />
          </div>
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="dialogwatermark = false">取 消</el-button>
        <el-button type="primary" size="small" @click="setwatermark">确 定</el-button>
      </div>
    </el-dialog>

    <el-dialog class="dialogUser thmemBottomMenu" title="" :visible.sync="dialogUser" width="600px" @close="userClose" :append-to-body="true">
      <div class="dialog-body">
        <el-select v-model="modelUser" size="small" type="text" placeholder="请选择" @change="userSelectChange" popper-class="modelUserValue thmemBottomMenu">
          <el-option v-for="item in userSelects" :key="item.value" :label="item.label" :value="item.value"> </el-option>
        </el-select>
        <div class="dialogitem">
          <el-input
            v-model="modelUserVal"
            @input="onInput"
            @keyup.enter.native="onEnter"
            size="small"
            prefix-icon="el-icon-search"
            placeholder="请输入关键字"
          ></el-input>
          <ul v-if="modelUserVal" v-loading="userFilterLoading">
            <li v-for="(l, lidx) in showList" :key="lidx">
              <a
                :href="baseUrl + analysisProxy + '/user/' + $route.params.projectID + '?projectID=' + $route.params.projectID + '&userID=' + l['_user_mid']"
                target="_blank"
                >{{ l.splits[0] }}<b>{{ modelUserVal }}</b
                >{{ l.splits[1] }}</a
              >
            </li>
          </ul>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { removeToken } from '@/utils/auth'
import BI_config from '@/utils/config'
import { putTheme, getHomeInfo, putAxisunit } from '@/api/bi.js'
import { getUserRetrieval } from '@/api/bi.js'
import { putWatermark } from '@/api/otherapi'
import ShortUrl from '@/components/shortUrl.vue'
import NewsIcon from '@/components/newsIcon.vue'
import headAnalysis from '@/componentsv3/headAnalysis.vue'
import malls from './malls.vue'
export default {
  name: 'headerBox',
  props: ['headdata', 'menuKey'],
  components: { ShortUrl, NewsIcon, headAnalysis, malls },
  data() {
    let vm = this
    return {
      itemKey: '',
      dialogTheme: false,
      dialogUnit: false,

      dialogwatermark: false,
      disableWatermark: true,
      watermarkOpacity: 12,

      contrastColor: '0',

      modelUser: BI_config.mobileCode || '_user_mobile',
      userSelects: [
        {
          label: '手机号',
          value: BI_config.mobileCode || '_user_mobile',
        },
        // {
        //   label: '会员卡号',
        //   value: '_membercard_id',
        // },
        // {
        //   label: '用户ID',
        //   value: '_uid',
        // },
      ],
      modelUserVal: '',
      dialogUser: false,
      showList: [],
      timer: 0,
      userFilterLoading: false,
      baseUrl: BI_config.analysisUrl,
      analysisProxy: BI_config.analysisProxy,

      radioUnit: 'chinese',
      radioMainColor: '',
      bigmanageurl1: BI_config.bigmanage + BI_config.manageProxy + '/manage/permissions/users',
      bigmanageurl2: BI_config.bigmanage + BI_config.manageProxy + '/manage/permissions/roles',
      bigmanageurl3: BI_config.bigmanage + BI_config.manageProxy + '/manage/downCenter/list?projectID=' + vm.$route.params.projectID,
      bigmanageurl4: BI_config.bigmanage + '/MarketingPlan/NoticeList',
      bigmanageurl5: BI_config.analysisProxy + '/bzlog/' + vm.$route.params.projectID + '?projectID=' + vm.$route.params.projectID,
      subscribeurl: BI_config.analysisProxy + '/subscribe/' + vm.$route.params.projectID,
      earlywarnurl: BI_config.analysisProxy + '/earlywarn/' + vm.$route.params.projectID,

      changepwd: BI_config.changePwd,
      projectlisturl: BI_config.dashboardUrl + BI_config.dashboardProxy + '/list',

      // v3
      analyKey: 0,

      isShowHead: true, // 是否显示头
    }
  },
  filters: {
    hrefFilter(s) {
      let idx =
        (s.includes('/v2') && s.indexOf('/v2')) ||
        (s.includes('.com') && s.indexOf('.com/') + 4) ||
        (s.includes('.cn') && s.indexOf('.cn/') + 3) ||
        (s.includes('.net') && s.indexOf('.net/') + 4)
      return '/a/console' + s.substring(idx + 2)
    },
  },
  computed: {
    ...mapState({
      maintInfo: state => state.maintInfo,
      basicInfo: state => state.basicInfo,
      system: state => state.system,
    }),
  },
  watch: {
    '$route.fullPath': function() {
      this.initShowHead()
      setTimeout(() => {
        this.init()
        this.analyKey++
      }, 100)
    },
  },
  created() {
    this.initShowHead()
    this.itemKey = this.menuKey
    this.setMainColor()
    //路由权限 没权限跳转404
    const metapoint = this.$route.meta && this.$route.meta.points
    if (metapoint) {
      if (!this.$commonJs._point(metapoint) && (!this.system || this.system == 'bi')) {
        this.$router.push({ path: `${BI_config.analysisProxy}/404` })
      }
    }
    this.radioMainColor = this.basicInfo.project.mainColor.toString()
    this.radioUnit = this.basicInfo.project.axisUnit
    const contrastTrendColor = this.basicInfo.project.contrastTrendColor || 0
    this.contrastColor = contrastTrendColor.toString()

    this.disableWatermark = this.basicInfo.project.disableWatermark
    this.watermarkOpacity = this.basicInfo.project.watermarkOpacity
  },
  methods: {
    initShowHead() {
      const unHeadList = [
        // /\/analysis\/behavior/,
        // /\/analysis\/v3\/behavior\/\d*/,
        // /\/analysis\/v3\/attribute\/\d*/,
        // /\/analysis\/segment\/\d*/,
        // /\/analysis\/template\/\d*/,
        // /\/analysis\/advance\/\d*/,
        // /\/analysis\/combinedList\/\d*/,
        // /\/analysis\/combination\/\d*/,
      ]
      if (unHeadList.some(s => s.test(this.$route.path))) {
        this.isShowHead = false
      } else {
        this.isShowHead = true
      }
    },
    init() {
      const listDivs = document.querySelectorAll('.el-submenu-list .unanalysisitem')
      if (listDivs.length > 0) {
        const firstDiv = listDivs[0]
        firstDiv.classList.add('border-item')
      }
    },
    openLeft() {
      this.$set(this.headdata, 'closeLeft', !this.headdata.closeLeft)
      this.$emit('getInfo', this.headdata)
      this.$store.commit('setCloseLeft', this.headdata.closeLeft)
    },
    handleSelect(key) {
      //暂时注释 切换菜单左侧展示当前菜单子选项
    },
    async setUnit() {
      this.$store.commit('setPageunit', this.radioUnit)
      let param = {
        axisUnit: this.radioUnit,
      }
      await putAxisunit(param)
      this.getHomeInfo()
      this.dialogUnit = false
    },
    async setwatermark() {
      const param = {
        disableWatermark: this.disableWatermark,
        opacity: this.watermarkOpacity,
      }
      await putWatermark(param)
      this.getHomeInfo()
      this.dialogwatermark = false
    },
    setdialogTheme() {
      this.dialogTheme = true
    },
    setdialogUnit() {
      this.dialogUnit = true
    },
    signout() {
      // removeToken()
      // location.reload()
      location.href = `${BI_config.mpUrl}/a/passport/logout?callbackUrl=${BI_config.mpUrl}`
    },
    async setTheme() {
      let theme = this.basicInfo.project.theme
      let param = {
        theme: theme,
        mainColor: this.radioMainColor,
        contrastTrendColor: this.contrastColor,
      }
      await putTheme(param)
      this.getHomeInfo()
      this.dialogTheme = false
    },
    async getHomeInfo() {
      this.info = await getHomeInfo()
      this.$store.commit('setBasicInfo', this.info.data)
      this.setMainColor()
    },
    setMainColor() {
      let mainColor = 'lan'
      switch (this.basicInfo.project.mainColor) {
        case 0:
          mainColor = 'lan'
          break
        case 1:
          mainColor = 'cheng'
          break
        case 2:
          mainColor = 'qing'
          break
        case 3:
          mainColor = 'hong'
          break
        case 4:
          mainColor = 'zi'
          break
      }
      // window.document.documentElement.setAttribute('data-high', mainColor)
      document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-high', mainColor)

      let contrastTrendColor = this.basicInfo.project.contrastTrendColor == 0 ? 'up_green_red' : 'up_red_green'
      document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-contrastColor', contrastTrendColor)
    },
    // 跳转个人详情
    searchUser() {
      this.dialogUser = true
    },
    openHelp() {
      window.open(`${BI_config.docsUrl}`)
    },
    toWorkbench() {
      window.open(`${BI_config.mpUrl}`)
    },
    onInput() {
      let that = this
      this.userFilterLoading = true
      clearTimeout(that.timer)
      that.timer = setTimeout(function() {
        that.getUserList()
      }, 1000)
    },
    onEnter() {
      clearTimeout(this.timer)
    },
    async getUserList() {
      let param = {
        code: this.modelUser,
        fuzzy: this.modelUserVal,
      }
      let retrievalRes = await getUserRetrieval(param)
      let wordsMode = this.modelUser
      this.showList = retrievalRes.data.map(x => {
        let keyValIndex = x[wordsMode].indexOf(this.modelUserVal)
        x.splits = []
        x.splits[0] = x[wordsMode].substring(0, keyValIndex)
        x.splits[1] = x[wordsMode].substring(keyValIndex + this.modelUserVal.length)
        return x
      })

      this.userFilterLoading = false
    },
    userClose() {
      clearTimeout(this.timer)
      this.modelUser = BI_config.mobileCode || '_user_mobile'
      this.modelUserVal = ''
      this.showList = []

      this.userFilterLoading = false
    },
    userSelectChange() {
      clearTimeout(this.timer)
      this.modelUserVal = ''
      this.showList = []
      this.userFilterLoading = false
    },

    checkLang() {
      let lang = this.$i18n.locale == 'EN' ? 'CN' : 'EN'
      this.$i18n.locale = lang
    },
    formatTooltip(number) {
      return number + '%'
    },
  },
  mounted() {
    const user = this.basicInfo.user
    // InitUserly({
    //   mallId: '',
    //   visitorId: user.id,
    //   userName: user.name,
    //   userType: user.identityType,
    //   mallName: '',
    // })
    this.init()
  },
}
</script>
<style lang="scss">
@import '@/assets/style/v3/head.scss';
.analysis-popper {
  width: auto;
  &.marginLeft0 {
    margin-left: 0;
  }
  &.marginLeft1 {
    margin-left: 0;
  }
  &.marginLeft2 {
    margin-left: -40px;
  }
  &.marginLeft3 {
    margin-left: -95px;
  }
  &.marginLeft4 {
    margin-left: -135px;
  }
  &.marginLeft5 {
    margin-left: -180px;
  }
}
.malls {
  margin-left: 20px;
}
</style>

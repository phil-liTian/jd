<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 选项卡 -->
        <el-tabs>
          <el-tab-pane v-for="(item, index) in tabs" :key="index" :label="item.name">
            <div class="panel">
              <div class="panel__title">服务号</div>
              <div class="panel__body">
                <div class="name">服务号授权：</div>
                <div class="content">
                  <div class="content__list">
                    <template v-if="!list.length">
                      <div class="tip-text" style="line-height: 32px">未授权</div>
                    </template>
                    <template v-else>
                      <div v-for="(item, index) in list" :key="index" class="item">
                        <span v-if="!item.isEdit" class="item__field wd-200">{{ item.customName || '-' }}</span>
                        <el-input v-else v-model="item.customName" placeholder="请输入自定义名称" clearable maxlength="10"
                          class="wd-200" @blur="handleSetName(item, index)"></el-input>
                        <span class="item__field wd-200">{{ item.appId }}</span>
                        <el-link type="primary" class="item__btn" @click="handleDel(item)">取消授权</el-link>
                        <el-link type="primary" class="item__btn mg-l-20"
                          @click="$set(list[index], 'isEdit', true)">设置名称</el-link>
                      </div>
                    </template>
                  </div>
                  <div class="content__btn mg-t-8">
                    <el-button type="primary" @click="handleAdd">添加授权</el-button>
                  </div>
                </div>
              </div>
            </div>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import { queryWeixinMpAuthorizePageUrl, queryServiceNoAuthList, addServiceNoAuth, delServiceNoAuth, setServiceNoAuthName } from '@/api/authorization'

export default {
  components: {},
  data () {
    return {
      // 集团ID
      groupId: this.$route.query.mgroupID ? parseInt(this.$route.query.mgroupID) : undefined,
      // 选项卡
      tabs: [{ name: '微信' }],
      // 微信后台授权页面url
      wxAuthPageUrl: '',
      // 服务号授权列表
      list: [],
    };
  },
  computed: {},
  async created () {
    await this.bindServiceNoAuth()
    this.getWeixinMpAuthorizePageUrl()
    this.getServiceNoAuthList()
  },
  mounted () { },
  methods: {
    /**
     * 绑定服务号授权
     */
    bindServiceNoAuth () {
      return new Promise(async (resolve) => {
        // 当地址栏携带auth_code参数时，调授权接口完成绑定（新增）操作
        const auth_code = this.$route.query.auth_code
        if (auth_code) {
          const para = {}
          para.mallGroupId = this.groupId
          para.authCode = auth_code
          const res = await addServiceNoAuth(para)
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            this.$message.success('授权成功!');
          } else {
            this.$message.error(res?.d?.msg);
          }
          const query = Object.assign({}, this.$route.query)
          delete query.auth_code
          this.$router.replace({
            path: this.$route.path,
            query
          })
        } else {
          resolve()
        }
      })
    },

    /**
     * 查询微信后台授权页面url
     */
    async getWeixinMpAuthorizePageUrl () {
      const para = {}
      para.redirectUrl = `${location.origin}${location.pathname}?mgroupID=${this.groupId}`
      para.authType = 1
      para.mallId = 0
      const res = await queryWeixinMpAuthorizePageUrl(para)
      if (res.m == 1 && res.d && res.d.bizCode == 1) {
        this.wxAuthPageUrl = res.d.data
      } else {
        this.$message.error(res?.d?.msg);
      }
    },

    /**
     * 查询服务号授权列表
     */
    async getServiceNoAuthList () {
      const para = {}
      para.mallGroupId = this.groupId
      const res = await queryServiceNoAuthList(para)
      if (res.m == 1 && res.d && res.d.bizCode == 1) {
        this.list = res.d.data || []
      } else {
        this.$message.error(res?.d?.msg);
      }
    },

    /**
     * 添加授权
     */
    handleAdd () {
      this.$confirm('你即将前往微信的页面进行公众号授权登录，请确认页面域名为 mp.weixin.qq.com', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        window.location.href = this.wxAuthPageUrl
      })
    },

    /**
     * 取消授权
     */
    handleDel (item) {
      this.$confirm(`您是否确认将【${item.appId}】取消授权`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        const para = {}
        para.mallGroupId = this.groupId
        para.appId = item.appId
        const res = await delServiceNoAuth(para)
        if (res.m == 1 && res.d && res.d.bizCode == 1) {
          this.$message.success('取消成功!');
          this.getServiceNoAuthList()
        } else {
          this.$message.error(res?.d?.msg);
        }
      })
    },

    /**
     * 设置名称
     */
    async handleSetName (item, index) {
      const para = {}
      para.mallGroupId = this.groupId
      para.appId = item.appId
      para.customName = item.customName
      const res = await setServiceNoAuthName(para)
      if (res.m == 1 && res.d && res.d.bizCode == 1) {
        this.$message.success('设置成功!');
        this.$set(this.list[index], 'isEdit', false)
      } else {
        this.$message.error(res?.d?.msg);
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.panel {
  padding: 0 20px;
  margin-bottom: 20px;

  &:last-child {
    margin-bottom: 0;
  }

  &__title {
    padding: 10px 0;
    font-size: 16px;
    color: #303133;
    border-bottom: 1px solid #ddd;
    margin-bottom: 20px;
  }

  &__body {
    display: flex;
    align-items: flex-start;
    line-height: 32px;

    .name {
      width: 110px;
      text-align: right;
      margin-right: 15px;
    }

    .content {
      &__list {
        .item {
          display: flex;
          align-items: center;
          margin-bottom: 10px;

          &:last-child {
            margin-bottom: 0;
          }
        }
      }
    }
  }
}

.tip-text {
  color: #737373;
  line-height: normal;
}
</style>

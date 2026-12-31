<template>
  <div class="switch-template">
    <div class="switch-template-item empty-box" v-if="templateType == 'empty'" @click="addProfileInfo">
      <i class="iconfont iconjia2"></i>
      <span>添加画像信息</span>
    </div>
    <template v-if="templateList.length">
      <div class="switch-template-item" v-for="(item, index) in templateList" :key="index">
        <h3>{{ item.name }}</h3>
        <p>{{ item.description }}</p>
        <div class="switch-template-btn">
          <el-button class="cancel" size="small" round @click="savedebounce(item)">使 用</el-button>
        </div>
      </div>
    </template>
    <addProfileInfo
      v-if="dialogProfileInfo"
      :propDialogVisible="dialogProfileInfo"
      @changeTemplate="changeTemplate"
      @changeCard="item => changeCard(item, 'addcard')"
      @close="dialogProfileInfo = false"
    />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import addProfileInfo from './addProfileInfo.vue'
import { getCdpInsightTemplateBookmarks } from '@/api/cdpapi'

export default {
  props: ['templateType', 'templateList'],
  data() {
    return {
      dialogProfileInfo: false,

      savedebounce: _.debounce(
        item => {
          this.save(item)
        },
        500,
        {
          trailing: true,
        }
      ),
    }
  },
  components: { addProfileInfo },
  watch: {},
  computed: {
    ...mapState({
      scatterMeta: state => state.scatterMeta,
    }),
  },
  async created() {},
  methods: {
    addProfileInfo() {
      this.dialogProfileInfo = true
    },
    changeCard(item, type) {
      this.$emit('changeCard', item)
    },

    changeTemplate(item) {
      this.$emit('changeTemplate', item)
    },
    async save(item) {
      this.Event.$emit('clear-card-list')
      const res = await getCdpInsightTemplateBookmarks({ dashboardID: item.id })
      const bookmarks = res.data || []
      this.$emit('changeTemplate', bookmarks)
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.switch-template {
  width: 100%;
  display: flex;
  flex-wrap: wrap;
  margin: 0 8px 10px;
  .switch-template-item {
    flex-shrink: 0;
    width: calc(25% - 16px);
    margin: 8px;
    padding-top: 10px;
    box-shadow: 0 2px 25px 0 rgba(0, 0, 0, 0.08);
    border-radius: 6px;
    h3 {
      line-height: 32px;
      padding: 0 10px;
    }
    p {
      height: 90px;
      padding: 0 10px;
      font-size: 12px;
      line-height: 18px;
      color: #7b829d;
      display: -webkit-box;
      -webkit-box-orient: vertical;
      -webkit-line-clamp: 5;
      overflow: hidden;
      text-overflow: ellipsis;
    }
    .switch-template-btn {
      margin-top: 10px;
      padding: 15px 10px;
      border-top: 1px solid #ecf0f9;
      text-align: right;
    }
  }
}
.empty-box {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  i {
    @include high_color1($highcolor-cheng);
    margin-bottom: 8px;
  }
  span {
    color: #999;
    @include high_color1($highcolor-cheng);
  }
}
</style>

<template>
  <div class="home taglist">
    <div class="home-top dis_flex" :style="{ width: '100%' }">
      <h2>用户画像分析</h2>
      <div class="btns dis_flex">
        <el-popover v-model="visible" placement="bottom-end" title="" width="400" trigger="click" @show="showpop">
          <div class="insight-pop-content">
            <ul>
              <li><el-input v-model="detail.name" size="small" maxlength="30" show-word-limit style="margin-top: 10px;"></el-input></li>
              <!-- <li>
                <label>备注</label
                ><el-input :rows="3" size="small" type="textarea" maxlength="300" placeholder="可输入备注信息，300字以内" v-model="detail.content"></el-input>
              </li> -->
            </ul>

            <div class="popover-btns">
              <el-button size="mini" round @click="visible = false">取消</el-button>
              <el-button size="mini" round @click="savebtn" type="primary">确定</el-button>
            </div>
          </div>
          <el-button :type="'primary'" size="small" slot="reference" :disabled="!selections.length">
            保存为画像报告
          </el-button>
        </el-popover>
      </div>
    </div>
    <!-- 无数据 -->
    <div class="empty" v-if="!selections.length">
      <addTargetAudience :key="targetKey" btnname="添加目标人群" type="add" @change="changeTarget" />
    </div>
    <div class="page-main insight-page" v-if="selections.length">
      <!-- 画像人群 -->
      <Persona v-if="selectionLoad" :key="targetKey" :selections="selections" @change="changeTarget" @del="del" />
      <!-- 画像信息 -->
      <ProfileInfo ref="profileInfoRef" v-if="selectionLoad" :detail="detail" />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { getSegmentMetadata } from '@/api/bi'
import BI_config from '@/utils/config'
import addTargetAudience from './components/switch/addTargetAudience.vue'
import Persona from './components/Persona.vue'
import ProfileInfo from './components/ProfileInfo.vue'
import { getCdpInsight, postCdpInsightSelection, postCdpInsight, putCdpInsight, getCdpInsightBookmarks } from '@/api/cdpapi'

// 如果是编辑：先获取详情，根据规则获取圈定群体, 同时获取卡片列表
// 编辑卡片后

export default {
  name: 'taglist',
  data() {
    return {
      insightID: '',
      targetKey: 0,
      detail: { name: '' },
      copyDetail: {},
      visible: false,
      selections: [],
      selectionLoad: false,
    }
  },
  components: { addTargetAudience, Persona, ProfileInfo },
  computed: {
    ...mapState({
      segmentMeta: state => state.segmentMeta,
    }),
  },
  async created() {
    this.insightID = this.$route.query.insightID
  },
  methods: {
    async init() {
      await this.getRules()
      await this.getSelections()
    },
    // 获取详情 和 卡片
    async getRules() {
      if (this.insightID) {
        await Promise.all([getCdpInsight(this.insightID), getCdpInsightBookmarks(this.insightID)]).then(v => {
          this.detail = v[0].data
          this.detail.bookmarks = v[1].data
          this.copyDetail = _.cloneDeep(this.detail)
        })
      } else if (this.$route.hash) {
        const que = this.$commonJs.getUrl(this.$route.hash)
        this.detail = {
          actor: 'user',
          bookmarks: [],
          targets: [{ ...que, rule: JSON.stringify(que.rule) }],
        }
        this.copyDetail = _.cloneDeep(this.detail)
      } else {
        this.detail = {
          actor: 'user',
          bookmarks: [],
          targets: [],
        }
        this.copyDetail = _.cloneDeep(this.detail)
      }
    },
    // 获取规则圈定群体
    getSelections() {
      let loadNums = 0
      this.selections = this.detail.targets || []
      this.selections.forEach(async x => {
        const param = { ...x, actor: 'user' }
        const res = await postCdpInsightSelection(param)
        x.result = res.data
        loadNums++
        if (loadNums == this.selections.length) {
          this.selectionLoad = true
        }
      })
    },

    // 添加目标人群
    async changeTarget({ rule, type, idx }) {
      const param = { ...rule, actor: 'user' }
      const res = await postCdpInsightSelection(param)
      const newitem = {
        ...rule,
        result: res.data,
      }
      if (type == 'edit') {
        this.selections[idx] = newitem
        this.detail.targets[idx] = newitem
      } else {
        this.selections.push(newitem)
      }
      this.selectionLoad = true
      this.targetKey++

      setTimeout(() => {
        if (this.detail.targets.length == 1) {
          this.Event.$emit('target-single-change', idx)
        } else {
          this.Event.$emit('target-compare-change', idx)
        }
      }, 500)
    },
    del(idx) {
      this.selections.splice(idx, 1)
    },

    showpop() {
      if (!this.detail.name && this.detail.targets && this.detail.targets.length) {
        if (this.detail.targets[0].name) {
          this.$set(this.detail, 'name', this.detail.targets[0].name || '')
          this.$forceUpdate()
        }
      }
    },

    addAontrast() {},
    savebtn() {
      if (!this.detail.name) {
        this.$message.error('画像名称不能为空')
        return
      }
      if (this.detail.name.length > 30) {
        this.$message.error('画像名称长度超出限制')
        return
      }
      const { bookmarks, enableTGI } = this.$refs['profileInfoRef'].exportParams()
      const newbookmarks = this.initChangeBookmark(bookmarks)
      const param = {
        actor: 'user',
        id: this.detail.id,
        name: this.detail.name,
        content: this.detail.content,
        enableTGI: enableTGI,
        targets: this.selections.map(x => {
          return {
            name: x.name,
            reference: x.reference,
            rule: x.rule,
          }
        }),
        bookmarks: newbookmarks,
      }
      if (this.detail.id) {
        putCdpInsight(param).then(v => {
          this.$message.success('保存成功')
          this.$router.push({
            path: `${BI_config.analysisProxy}/insight/list/${this.$route.params.projectID}`,
          })
        })
      } else {
        postCdpInsight(param).then(v => {
          this.$message.success('保存成功')
          this.$router.push({
            path: `${BI_config.analysisProxy}/insight/list/${this.$route.params.projectID}`,
          })
        })
      }
    },
    initChangeBookmark(bookmarks) {
      // 判断是否是编辑 删除 新增
      const oldBookmarks = this.copyDetail.bookmarks
      // 删除
      const delBookmarks = oldBookmarks
        .filter(x => !bookmarks.find(y => y.id == x.id))
        .map(x => {
          return {
            id: x.id,
            op: 'D',
          }
        })
      const newbookmarks = bookmarks
        .map(x => {
          if (x.id) {
            const findOld = oldBookmarks.find(y => y.id == x.id)
            if (findOld && x.definition != findOld.definition) {
              if (this.detail.id) {
                return {
                  ...x,
                  op: 'U',
                }
              } else {
                return {
                  ...x,
                }
              }
            }
          } else {
            if (this.detail.id) {
              return {
                ...x,
                op: 'C',
              }
            } else {
              return {
                ...x,
              }
            }
          }
        })
        .filter(x => x)

      return [...delBookmarks, ...newbookmarks]
    },
  },
  async mounted() {
    await this.init()
  },
}
</script>

<style lang="scss">
@import '@/assets/style/component/group-popper.scss';

.portrait {
  border: 1px solid #e8ecf6;
  margin-bottom: 15px;
  padding: 10px 10px;
  border-radius: 10px;
  .portrait-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    h3 {
      font-size: 16px;
      color: #244159;
      padding-left: 8px;
    }
    .head-r {
      display: flex;
      align-items: center;
      .el-button {
        margin-left: 10px;
      }
      .el-checkbox {
        margin-right: 5px;
      }
    }
  }
}
</style>

<style lang="scss" scoped>
.home {
  height: 100%;
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  background: #fff;
  .home-top {
    position: relative !important;
    border-radius: 10px 10px 0 0;
  }
  .page-main {
    background: #fff;
    padding: 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
    border-radius: 0 0 10px 10px;
  }
}
.empty {
  width: calc(100% - 40px);
  height: calc(100% - 70px);
  margin: 0 20px;
  display: flex;
  align-items: center;
  justify-content: center;
  border: 1px solid #e8ecf6;
  border-radius: 8px;
  background: #fff;
}
.insight-pop-content {
  ul {
    li {
      display: flex;
      align-items: center;
      margin-bottom: 10px;
      label {
        flex-shrink: 0;
        width: 74px;
      }
    }
  }
  .popover-btns {
    margin-top: 20px;
  }
}
</style>

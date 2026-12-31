<template>
  <div class="home" v-if="isLoaded">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2 v-if="isDefault">预设标签</h2>
      <h2 v-if="isCustom">自定义标签</h2>
      <div class="btns dis_flex">
        <el-button
          v-if="isDefault && ((tag.id && $commonJs._point('BI_F0016')) || (!tag.id && $commonJs._point('BI_F0015')))"
          type="primary"
          size="small"
          @click="save"
        >
          保存
        </el-button>
        <el-button
          v-if="isCustom && ((tag.id && $commonJs._point('BI_F0023')) || (!tag.id && $commonJs._point('BI_F0022')))"
          type="primary"
          size="small"
          @click="save"
        >
          保存
        </el-button>
      </div>
    </div>
    <div class="body">
      <div class="condition">
        <div class="label">基础信息：</div>
        <div class="basicinfo">
          <div class="rowlist">
            <div class="label">标签对象</div>
            <el-select
              size="small"
              v-model="tag.actor"
              placeholder="请选择"
              :key="unique"
              :disabled="tag.id > 0 || iscopy"
              @change="onCategoryChanged(tag.actor)"
            >
              <el-option v-for="option in metadata.categories" :key="option.code" :label="option.name" :value="option.code"></el-option>
            </el-select>
          </div>
          <div class="rowlist">
            <div class="label"><span class="required">*</span>标签名称</div>
            <el-input size="small" v-model="tag.nameCN" maxlength="30" placeholder="30字以内" :disabled="tag.id > 0"></el-input>
          </div>
          <div class="rowlist">
            <div class="label"><span class="required">*</span>标签分类</div>
            <el-cascader
              v-model="tag.labelCategoryID"
              :options="labelCategories"
              :props="{ label: 'name', value: 'id', emitPath: false }"
              clearable
              @change="changeCascader"
            ></el-cascader>
          </div>
          <!-- <div class="rowlist" v-if="isDefault">
            <div class="label"><span class="required">*</span>标签分类</div>
            <span>{{ labelCategoryName }}</span>
          </div> -->
          <div class="rowlist">
            <div class="label">标签描述</div>
            <el-input
              :rows="3"
              size="small"
              type="textarea"
              class="textarea"
              maxlength="100"
              placeholder="可输入备注信息，100字以内"
              v-model="tag.content"
            ></el-input>
          </div>
        </div>
      </div>
      <!-- <tagMethods ref="tagmethodsRef" v-if="!isDefault" :metadata="metadata" :parameter="tag.definition" :tagid="tag.id" /> -->
      <tagMethods ref="tagmethodsRef" :metadata="metadata" :parameter="tag.definition" :tagid="$route.params.tagID" />
      <!-- <rule-segment ref="segment" v-if="isDefault" :metadata="metadata" :parameter="tag.definition" @onEventsChanged="onEventsChanged"></rule-segment> -->
      <!-- <rule-group ref="group" :key="unique" :options="groupOptions" :parameter="tag.definition.group" v-if="groupOptions.length > 0 && isDefault"></rule-group> -->
      <rule-plan ref="plan" :parameter="tag.triggerRule"></rule-plan>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import rulePlan from '@/views/Tag/rulePlan'
import ruleGroup from '@/views/Tag/ruleGroup'
import ruleSegment from '@/views/Tag/ruleSegment'
import tagMethods from '@/views/Tag/tagMethods/index.vue'
import BI_config from '@/utils/config'
import _ from 'lodash'
import { getActors, getTag, putTag, postTag, getLabelMetadata, getTagHistoryDays, getTagCategoryDropdown, getDefaultCategoryName } from '@/api/bi'
import { getCategoryCascading, getProjectDropdown, getGroupLabelMetadata, postLabelmodel, putLabelmodel } from '@/api/tagtree'
import { getProjectList } from '@/api/bimApi'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  name: 'tagBuild',
  data() {
    return {
      unique: 0,
      visible: false,
      metadata: null,
      isLoaded: false,
      isOverride: false,
      historyDates: [],
      tag: {
        id: null,
        actor: '',
        nameCN: '',
        nameEN: '',
        content: '',
        labelType: '',
        definition: {},
        cycleDay: null,
        triggerRule: null,
        labelGroupID: null,
        labelCategoryID: null,
      },
      groupOptions: [],
      labelCategories: [],
      entityProperties: [],
      labelCategoryName: '',
      cycleDay: '',
      iscopy: false, //是否副本
      save: _.debounce(
        () => {
          this.onSave()
        },
        300,
        {
          trailing: true,
        }
      ),

      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { ruleSegment, ruleGroup, rulePlan, tagMethods },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      labelMeta: state => state.labelMeta,
      groupLabelProjects: state => state.groupLabelProjects,
    }),
    isCustom: function() {
      return this.tag.labelType.toLowerCase() == 'custom'
    },
    isDefault: function() {
      return this.tag.labelType.toLowerCase() == 'default'
    },
  },
  methods: {
    overrideChange() {
      if (this.isOverride) {
        this.cycleDay = this.historyDates[0]
      } else {
        this.cycleDay = null
      }
    },
    async onCategoryChanged(category) {
      await this.getLabelCascading()
      this.tag.labelCategoryID = ''
      this.$refs.segment.onCategoryChanged(category)
      this.entityProperties = this.metadata.categories.find(x => x.code == category).entities
      this.groupOptions = [{ properties: this.entityProperties }]
      this.unique++
    },
    onEventsChanged(events) {
      let filtered = events.filter(x => ['CommonGroup', 'ConsecutiveGroup', 'ConsecutiveGroupTrend'].includes(x.mode) && x.hasDone)
      if (filtered.length == 0 || events.length > filtered.length) {
        this.groupOptions = [{ properties: this.entityProperties }]
      } else {
        let matched = this.metadata.eventGroups
          .map(x => x.events)
          .reduce((x, y) => x.concat(y))
          .filter(x => events.some(e => e.id == x.id))

        let groups = events.map(x => x.groups).reduce((x, y) => x.filter(gx => y.includes(gx)))
        let eventProperties = matched[0].propertyGroups[0].properties.filter(px => groups.includes(px.code))
        eventProperties = eventProperties.map(x => {
          x.eventID = matched[0].id
          return x
        })
        let entityProperties = matched[0].propertyGroups[1].properties.filter(
          px => groups.includes(px.code) || this.entityProperties.some(ex => ex.code == px.code)
        )

        this.groupOptions =
          eventProperties.length == 0
            ? [{ properties: entityProperties }]
            : [
                { groupName: '事件属性', properties: eventProperties },
                { groupName: '实体属性', properties: entityProperties },
              ]
      }

      if (this.$refs.group) {
        this.tag.definition.group = this.$refs.group.getGroup().value
      }
      this.unique++
    },
    redirectToIndex() {
      setTimeout(() => {
        let customPage = this.$router.resolve({
          path: `${BI_config.analysisProxy}/tag/list/${this.$route.params.projectID}/Custom?projectID=${this.$route.params.projectID}&labelCode=${this.$route.query.labelCode}&labelCategoryID=${this.$route.query.labelCategoryID}`,
        })
        let defaultPage = this.$router.resolve({
          path: `${BI_config.analysisProxy}/tag/default/${this.$route.params.projectID}?projectID=${this.$route.params.projectID}&labelCode=${this.$route.query.labelCode}&labelCategoryID=${this.$route.query.labelCategoryID}`,
        })
        location.href = this.isDefault ? defaultPage.href : customPage.href
      }, 500)
    },
    async getLabelCascading() {
      const param = {
        actor: this.tag.actor,
        labelType: this.$route.params.labelType,
      }
      let labelCategories = await getCategoryCascading(param)
      this.labelCategories = this.initLabels(labelCategories.data)
    },
    initLabels(list = []) {
      return list.map(node => {
        if (node.children.length) {
          const children = this.initLabels(node.children)
          return {
            ...node,
            children,
          }
        } else {
          return {
            ...node,
            children: null,
          }
        }
      })
    },
    changeCascader(item) {
      const obj = {
        default: 'Default',
        thirdParty: 'ThirdParty',
        custom: 'Custom',
      }
      this.$router.replace({
        path: this.$route.path,
        query: { ...this.$route.query, labelCode: obj[this.tag.labelType], labelCategoryID: item },
      })
    },

    async onSave() {
      if (!this.tag.nameCN) {
        this.$message.warning('请填写标签名称')
        return
      }

      let nameValidation = this.$commonJs.containsSpecialCharacters(this.tag.nameCN)
      if (!nameValidation.isValid) {
        this.$message.warning(`标签名称不能包含${nameValidation.pattern}等特殊符号`)
        return
      }

      if (!this.tag.labelCategoryID) {
        this.$message.warning('请填写标签分类')
        return
      }
      let segment = ''
      // if (this.isDefault) {
      //   segment = this.$refs.segment.getSegment()
      // } else if (!this.isDefault) {
      //   segment = this.$refs.tagmethodsRef.exportParam()
      // }
      segment = this.$refs.tagmethodsRef.exportParam()
      if (!segment) {
        this.$message.warning('配置规则不完整')
        return
      }

      // this.tag.actor = segment.category
      this.tag.definition = segment || {}
      this.tag.labelSource = this.$route.query.labelSource || 'Tag'
      this.tag.triggerRule = this.$refs.plan.getPlan()
      this.tag.cycleDay = this.cycleDay
      // 预设标签配置分组
      // if (this.isDefault) {
      //   let group = this.$refs.group.getGroup()
      //   if (!group.isValid) {
      //     this.$message.warning('分组区间配置不完整')
      //     return
      //   }
      //   this.tag.definition.group = group.value
      // } else if (!this.isDefault) {
      //   this.tag.definition = JSON.stringify(this.tag.definition)
      // }
      this.tag.definition = JSON.stringify(this.tag.definition)
      // 集团标签
      if (this.isGroupLabel) {
        this.tag.isGroupLabel = true
      }
      if (this.tag.id) {
        putLabelmodel(this.tag).then(v => {
          this.visible = false
          this.$message.success('保存成功')
          this.redirectToIndex()
        })
      } else {
        postLabelmodel(this.tag).then(v => {
          this.visible = false
          this.$message.success('保存成功')
          this.tag.id = v.data
          this.redirectToIndex()
        })
      }
    },
    // async onSave() {
    //   if (!this.tag.nameCN) {
    //     this.$message.warning('请填写标签名称')
    //     return
    //   }

    //   let nameValidation = this.$commonJs.containsSpecialCharacters(this.tag.nameCN)
    //   if (!nameValidation.isValid) {
    //     this.$message.warning(`标签名称不能包含${nameValidation.pattern}等特殊符号`)
    //     return
    //   }

    //   if (!this.tag.labelCategoryID) {
    //     this.$message.warning('请填写标签分类')
    //     return
    //   }
    //   let segment = this.$refs.segment.getSegment()
    //   if (!segment) {
    //     this.$message.warning('配置规则不完整')
    //     return
    //   }
    //   this.tag.actor = segment.category
    //   this.tag.definition = segment || {}
    //   this.tag.labelSource = 'Tag'
    //   this.tag.triggerRule = this.$refs.plan.getPlan()
    //   this.tag.cycleDay = this.cycleDay
    //   // 预设标签配置分组
    //   if (this.isDefault) {
    //     let group = this.$refs.group.getGroup()
    //     if (!group.isValid) {
    //       this.$message.warning('分组区间配置不完整')
    //       return
    //     }
    //     this.tag.definition.group = group.value
    //   }
    //   // 集团标签
    //   if (this.isGroupLabel) {
    //     this.tag.isGroupLabel = true
    //   }

    //   if (this.tag.id) {
    //     putTag(this.tag).then(v => {
    //       this.visible = false
    //       this.$message.success('保存成功')
    //       this.redirectToIndex()
    //     })
    //   } else {
    //     postTag(this.tag).then(v => {
    //       this.visible = false
    //       this.$message.success('保存成功')
    //       this.tag.id = v.data
    //       this.redirectToIndex()
    //     })
    //   }
    // },
  },
  async created() {
    let actors = ['user', 'shop']
    let labelType = this.$route.params.labelType
    if (labelType) {
      this.tag.labelType = labelType
      if (this.isDefault) actors = ['user']
    }
    if (this.isGroupLabel) {
      if (this.labelMeta && this.labelMeta.categories) {
        this.metadata = this.labelMeta
      } else if (!this.labelMeta.categories) {
        let metadata = await getGroupLabelMetadata()
        this.$store.commit('setlabelMeta', metadata.data)
        this.metadata = metadata.data
      }
    } else {
      if (this.labelMeta && this.labelMeta.length) {
        this.metadata = this.labelMeta
      } else if (!this.labelMeta.length) {
        let metadata = await getLabelMetadata()
        metadata.data.eventGroups = metadata.data.eventGroups
          .map(x => {
            x.events = x.events.filter(
              c => !c.projectIDs || !c.projectIDs.length || (c.projectIDs && c.projectIDs.length && c.projectIDs.includes(Number(this.$route.params.projectID)))
            )
            return x
          })
          .filter(x => x.events.length)
        this.$store.commit('setlabelMeta', metadata.data)
        this.metadata = metadata.data
      }
    }
    await Promise.all(
      actors.map(async x => {
        let event = this.metadata.categories.find(c => x == c.code)
        if (event) {
          event = await metadataJs.ensureHasDetail(event, { source: 'labelentity' })
        }
      })
    )
    this.metadata.categories = this.metadata.categories.filter(x => actors.includes(x.code))
    this.tag.actor = this.$route.query.category || this.metadata.categories[0].code
    this.tag.definition.category = this.$route.query.category || this.metadata.categories[0].code
    await this.getLabelCascading()

    // 集团项目
    if (this.isGroupLabel && !this.groupLabelProjects.length) {
      let groupLabels = await getProjectList({
        paging: {
          index: 0,
          size: 1000,
        },
      })
      const datalist = groupLabels.data.list.map(x => {
        return {
          id: x.projectID,
          name: x.name,
        }
      })
      this.$store.commit('setGroupLabelProjects', datalist)
    }

    let labelCategoryID = this.$route.params.labelCategoryID
    if (labelCategoryID) {
      this.tag.labelCategoryID = parseInt(labelCategoryID)
    }
    let id = this.$route.params.tagID
    if (id) {
      let response = await getTag(id)
      this.tag = response.data
      this.tag.labelType = this.tag.labelType.toLowerCase()
      this.tag.definition = JSON.parse(this.tag.definition)
      if (this.tag.labelCategoryID == 0) this.tag.labelCategoryID = null
      let res = await getTagHistoryDays(id)
      this.historyDates = res.data
    }

    console.log(this)
    let ids = []
    if (this.tag.definition && this.tag.definition && this.tag.definition.events) {
      this.tag.definition.events.forEach(d => {
        ids.push(d.id)
      })
    } else if (this.tag.definition && this.tag.definition && Array.isArray(this.tag.definition)) {
      this.tag.definition.forEach(d => {
        if (d.spec && d.spec.filter) {
          if (d.spec && d.spec.filter.behavior) {
            d.spec.filter.behavior.events.forEach(c => {
              ids.push(c.id)
            })
          }
          if (d.spec && d.spec.filter.sequence) {
            d.spec.filter.sequence.events.forEach(c => {
              ids.push(c.id)
            })
          }
        }
        if (d.spec && d.spec.paging) {
          ids.push(d.spec.paging.id)
        }
      })
    }

    ids = [...new Set(ids)]
    await Promise.all(
      ids.map(async x => {
        await metadataJs.ensureHasDetail({ id: x }, { source: 'labelbehavior' })
      })
    )

    // 初始化分组选项
    this.entityProperties = this.metadata.categories.find(x => x.code == this.tag.actor).entities
    this.groupOptions = [{ properties: this.entityProperties }]
    if (this.tag.definition.filter && this.tag.definition.filter.behavior) {
      this.onEventsChanged(this.tag.definition.filter.behavior.events)
    }
    this.isLoaded = true

    if (this.tag.labelType == 'default' && this.tag.labelCategoryID) {
      // let category = await getDefaultCategoryName(this.tag.labelCategoryID)
      // this.labelCategoryName = category.data.name
      // this.tag.labelGroupID = category.data.pid
    }

    this.$trackView({ system: 'BI', module: '标签管理', pageName: this.tag.id ? '标签编辑' : '标签新建', path: this.$route.path })
    // 是否副本
    this.iscopy = this.$route.query.iscopy === 'true' ? true : false
    if (this.iscopy) {
      this.tag.nameCN = ''
      this.tag.id = ''
    }
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.home {
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  h2 {
    flex: 1;
  }
  .home-top {
    padding-right: 15px;
  }
  .btns {
    span {
      cursor: pointer;
      color: #adb5bd;
    }
    .el-button {
      margin-left: 15px;
      border-radius: 20px;
    }
  }

  .body {
    background: #fff;
    padding: 60px 0 20px;
    border-top: 1px solid #e8ecf6;
    border-bottom: 1px solid #e8ecf6;
    .condition {
      display: flex;
      font-size: 14px;
      line-height: 32px;
      margin-top: 15px;
      padding-right: 10px;
      .label {
        width: 130px;
        font-size: 14px;
        text-align: right;
        margin-right: 10px;
      }
      > .label {
        font-weight: bold;
      }
      .basicinfo {
        flex: 1;
        padding-bottom: 5px;
        .rowlist {
          flex: 1;
          display: flex;
          margin-bottom: 10px;
          .label {
            width: 73px;
            text-align: right;

            > span.required {
              color: red;
            }
          }
          .el-input,
          .el-select,
          .el-cascader {
            width: 500px;
          }
          .el-textarea {
            width: 500px;
          }
        }
      }
    }
  }
}

i.categories {
  color: #666;
  cursor: pointer;
  font-size: 16px;
  line-height: 33px;
  margin-left: 10px;
}
</style>

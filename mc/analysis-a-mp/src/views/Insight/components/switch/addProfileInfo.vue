<template>
  <div>
    <!-- 添加画像信息 -->
    <el-dialog class="thmemBottomMenu" title="添加画像信息" :visible.sync="dialogProfileInfo" :close-on-click-modal="false" width="60%" @close="close">
      <div class="profile-list">
        <div
          class="profile-item"
          :class="{ active: activeInfo == item.type }"
          v-for="(item, index) in profileList"
          :key="index"
          @click="activeInfo = item.type"
        >
          <i class="iconfont" :class="item.icon"></i>
          <div class="item-r">
            <h3>{{ item.title }}</h3>
            <p>{{ item.content }}</p>
          </div>
        </div>
      </div>
      <div class="profile-main">
        <div class="tag-item" v-if="activeInfo == 'attributeTag'">
          <div class="tag-list">
            <span v-for="(tagitem, tagidx) in selectProperties" :key="tagitem.code">
              {{ tagitem.name }}
              <i class="el-icon-close" @click="delProperties(tagidx)"></i>
            </span>
          </div>
          <el-button class="addbtn" type="text" @click="dialogPropertieVisible = true" size="small"><i class="plusicon">+</i>添加属性</el-button>
          <!-- <div class="tag-list">
            <span v-for="(tagitem, tagidx) in selectTags" :key="tagitem">
              {{ tagitem }}
              <i class="el-icon-close" @click="deltag(tagidx)"></i>
            </span>
          </div>
          <el-button class="addbtn" type="text" @click="dialogTagVisible = true" size="small"><i class="plusicon">+</i>添加标签</el-button> -->
        </div>
        <div class="attribute-item" v-if="activeInfo == 'attributeCross'">
          <div class="item">
            <label>分组一：</label>
            <groupTemp ref="groupTempRef1" />
          </div>
          <div class="item">
            <label>分组二：</label>
            <groupTemp ref="groupTempRef2" />
          </div>
        </div>
        <div class="behavior-item" v-if="activeInfo == 'templateScatter'">
          <tempTemplateScatter ref="behaviorref" />
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="cancel">取 消</el-button>
        <el-button type="primary" size="small" @click="add">确 定</el-button>
      </div>
    </el-dialog>

    <!-- 添加属性弹窗 -->
    <tempProperties
      v-if="dialogPropertieVisible"
      :modelValue.sync="dialogPropertieVisible"
      :groupData="attributeTagGroupData"
      :tags="selectProperties"
      @confirm="propertieConfirm"
    />
    <!-- 添加标签弹窗 -->
    <tempTag v-if="dialogTagVisible" :modelValue.sync="dialogTagVisible" :tags="selectTags" @confirm="handleConfirm" />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import tempProperties from './tempProperties.vue'
import tempTag from './tempTag.vue'
import groupTemp from './groupTemp.vue'
import tempTemplateScatter from './tempTemplateScatter.vue'
import { getScatterMetadata } from '@/api/attributeApi'
import tempJs from './temp'

export default {
  props: ['propDialogVisible'],
  data() {
    return {
      dialogProfileInfo: false,
      profileList: [],
      definitionObj: {},
      activeInfo: 'attributeTag',

      // 属性
      dialogPropertieVisible: false,
      selectProperties: [],
      attributeTagGroupData: [],
      dialogTagVisible: false,
      selectTags: [],

      // 属性交叉

      // 分布分析
    }
  },
  components: { tempProperties, tempTag, groupTemp, tempTemplateScatter },
  watch: {},
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
      operator: state => state.operator,
    }),
  },
  async created() {
    this.initDefinition()
    this.dialogProfileInfo = this.propDialogVisible
    this.attributeTagGroupData = await tempJs.attributeTagGroupData(this)
    if (!this.scatterMeta) {
      let scattermetares = await getScatterMetadata()
      this.$store.commit('setscatterMeta', scattermetares.data)
    }
  },
  methods: {
    initDefinition() {
      this.profileList = [
        {
          type: 'attributeTag',
          // title: '标签/属性分布',
          title: '属性分布',
          content: '分析单个属性的数据，如选择 “性别”属性，查询画像人群中的男、女比例',
          icon: 'iconjia2',
        },
        {
          type: 'attributeCross',
          title: '属性交叉分布',
          content: '分析两个属性维度之间交叉关系数据，如选择 “性别、职业” ，查询 “女性白领” 的比例',
          icon: 'iconjia2',
        },
        {
          type: 'templateScatter',
          title: '用户行为分布',
          content: '分析用户行为的指标分布，如查询画像人群在过去180天的消费金额的人数分布',
          icon: 'iconjia2',
        },
      ]

      this.definitionObj = {
        attributeTag: {
          actor: 'user',
          nameCN: '用户总人数',
          content: '',
          category: 'attribute',
          definition:
            '{"parameter":{"metaSource":"BI","category":"user","paging":{"top":10,"orders":[{"index":0,"usage":"Measure","direction":"desc"}],"mode":"TOP","value":[]},"groups":[{"code":"_gender","preset":"raw_value","category":"user","dataType":"String","ranges":[]}],"measures":[{"code":"fixed_user_mid_distinct","category":"user","dataType":"ID","sequence":0}]},"settings":{"type":"bar","nameCN":"用户总人数","nameEN":"","analysisVersion":"3.0","themeSet":{"chartMainColor":"0","categoryColor":"0"},"styleSet":{"direction":"vertical","enableCompress":false,"showXAxis":true,"showXAxisTitle":false,"enableOptimizexAxis":true,"showYAxis":true,"yAxisLine":true,"yAxisformat":{"thousands":true,"percent":false,"digit":null},"yAxisNumUnit":"none","showYAxisTitle":false,"areaYAxis":["",""],"gridLine":"none","enableSlider":false,"sublineradio":false,"enableLable":true,"enableLegend":false,"aggregation":"none","numberunit":"none","enableLegendPosition":"centerOnBottom"},"propGroupSet":{"props":[{"alias":"m0","fullAlias":"user_fixed_user_mid_distinct","code":"fixed_user_mid_distinct","aggregation":"","target":"","dataFilter":{"showMeasure":true,"filterMeasure":false,"filterType":"","start":null,"end":null},"dataFormat":{"format":{"digit":0,"percent":false,"thousands":true},"countUnit":"none","unitSuffix":""},"rename":{"renameValue":"总人数","originalValue":"总人数"},"usage":"Measure"}],"groups":[{"alias":"g0","fullAlias":"user__gender_dim","code":"_gender","hideUnknown":false,"rename":{"renameValue":"性别","originalValue":"性别"},"usage":"Group"}]}}}',
        },
        attributeCross: {
          actor: 'user',
          nameCN: '用户总人数交叉分布',
          content: '',
          category: 'attribute',
          definition:
            '{"parameter":{"metaSource":"BI","category":"user","paging":{"top":10,"orders":[{"index":0,"usage":"Measure","direction":"desc"}],"mode":"TOP","value":[]},"groups":[{"code":"_gender","preset":"raw_value","category":"user","dataType":"String","ranges":[]},{"mode":"","code":"_age","preset":"number_range","category":"user","dataType":"Int","ranges":[{"alias":"1以下(不含1)","end":1},{"alias":"1以上(含1)","start":1}]}],"measures":[{"code":"fixed_user_mid_distinct","category":"user","dataType":"ID","sequence":0}]},"settings":{"type":"bar","nameCN":"用户总人数交叉分布","nameEN":"","analysisVersion":"3.0","themeSet":{"chartMainColor":"0","categoryColor":"0"},"styleSet":{"direction":"vertical","showXAxis":true,"showXAxisTitle":false,"enableOptimizexAxis":true,"showYAxis":true,"yAxisLine":true,"yAxisformat":{"thousands":true,"percent":false,"digit":null},"yAxisNumUnit":"none","showYAxisTitle":false,"areaYAxis":["",""],"gridLine":"none","enableSlider":false,"sublineradio":false,"enableLable":true,"enableLegend":false,"enableStack":false,"enableLegendPosition":"centerOnBottom"},"propGroupSet":{"props":[{"alias":"m0","fullAlias":"user_fixed_user_mid_distinct","code":"fixed_user_mid_distinct","aggregation":"","target":"","dataFilter":{"showMeasure":true,"filterMeasure":false,"filterType":"","start":null,"end":null},"dataFormat":{"format":{"digit":0,"percent":false,"thousands":true},"countUnit":"none","unitSuffix":""},"rename":{"renameValue":"总人数","originalValue":"总人数"},"usage":"Measure"}],"groups":[{"alias":"g0","fullAlias":"user__gender_dim","code":"_gender","hideUnknown":false,"rename":{"renameValue":"性别","originalValue":"性别"},"usage":"Group"},{"alias":"g1","fullAlias":"user__age_dim","code":"_age","hideUnknown":false,"rename":{"renameValue":"年龄","originalValue":"年龄"},"usage":"Group"}]}}}',
        },
        templateScatter: {
          nameCN: '用户行为分布',
          content: '',
          category: 'template',
          definition:
            '{"parameter":{"metaSource":"BI","code":"distribution","usage":"Scatter","components":[{"code":"C100","type":"Scatter","source":"Nil","events":[{"type":"Event","id":25001,"measures":[{"code":"fixed_event_id_count","category":"event","dataType":"ID","sequence":0,"preset":"discrete","ranges":[]}]}]},{"code":"C101","type":"Group","source":"Event","eventIDs":[25001],"groups":[]},{"code":"C102","type":"Filter","source":"Event","eventIDs":[25001]},{"code":"C103","type":"Window","source":"Nil","timeWindow":{"unit":"unlimited","quantity":0}},{"code":"C104","type":"TimePicker","source":"Nil","timeRange":{"mode":"Absolute","end":"2024-12-27","start":"2024-12-20"}}]},"settings":{"type":"table_hotmap","nameCN":"用户行为分布","nameEN":"","propSet":{"groups":[],"props":[]},"themeSet":{"chartMainColor":"0","categoryColor":"0"},"filterSet":{"hideUnknown":false,"filterValue":false,"columns":[]},"styleSet":{"enablePaging":true,"enableTableRate":false}}}',
          referenceID: 56,
        },
      }
    },
    add() {
      let param = _.cloneDeep(this.definitionObj[this.activeInfo])
      const definition = JSON.parse(param.definition)
      if (this.activeInfo == 'attributeTag') {
        let groupNames = ''
        const groups = this.selectProperties.map(x => {
          groupNames += x.name
          return {
            code: x.code,
            preset: 'raw_value',
            category: x.category,
            dataType: x.dataType,
            ranges: [],
          }
        })
        param.nameCN = groupNames + '人数分布'
        definition.parameter.groups = groups
      } else if (this.activeInfo == 'attributeCross') {
        const group1 = this.$refs['groupTempRef1'].exportParam()
        const group2 = this.$refs['groupTempRef2'].exportParam()
        if (!group1.group.length || !group2.group.length) {
          this.$message.error('属性交叉分布分组不能为空')
          return
        }
        if (group1.group[0].code == group2.group[0].code) {
          this.$message.error('属性交叉分布分组不能相同')
          return
        }
        definition.parameter.groups[0] = group1.group[0]
        definition.parameter.groups[1] = group2.group[0]

        param.nameCN = group1.name + group2.name + '人数分布'
      } else if (this.activeInfo == 'templateScatter') {
        const scatterParam = this.$refs['behaviorref'].exportParam()
        definition.parameter.components.forEach(x => {
          if (x.type == 'Scatter') {
            x.events[0].id = scatterParam.Scatter.events[0].id
            x.events[0].measures = scatterParam.Scatter.events[0].measures
          } else if (x.type == 'Group') {
            x.eventIDs[0] = scatterParam.Scatter.events[0].id
            x.groups = scatterParam.Group
          } else if (x.type == 'Filter') {
            x.eventIDs[0] = scatterParam.Scatter.events[0].id
            if (scatterParam.Filter) {
              x.filter = scatterParam.Filter
            }
          } else if (x.type == 'TimePicker') {
            x.timeRange = scatterParam.TimePicker
          }
        })

        param.nameCN = scatterParam.eventName + '人数分布'
      }
      definition.settings.nameCN = param.nameCN
      param.definition = definition
      this.dialogProfileInfo = false
      this.$emit('changeCard', param)
    },
    handleConfirm(e) {
      if (!e.length) return
      this.selectTags = this.selectTags.length ? [...this.selectTags, ...e] : [...e]
      this.dialogTagVisible = false
    },
    deltag(idx) {
      this.selectTags.splice(idx, 1)
    },
    propertieConfirm(e) {
      if (!e.length) return
      this.selectProperties = this.selectProperties.length ? [...this.selectProperties, ...e] : [...e]
      this.dialogPropertieVisible = false
    },
    delProperties(idx) {
      this.selectProperties.splice(idx, 1)
    },
    cancel() {
      this.dialogProfileInfo = false
    },
    close() {
      this.$emit('close')
    },
    save(item) {
      this.$emit('changeCard', item)
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.profile-list {
  display: flex;
  margin: 0 10px;
  .profile-item {
    display: flex;
    align-items: center;
    border: 1px solid #ecf0f9;
    border-radius: 6px;
    margin: 0 10px;
    padding: 10px;
    cursor: pointer;
    &.active {
      @include high_border1($highcolor-cheng);
    }
    > i {
      margin-right: 10px;
    }
    .item-r {
      h3 {
        font-size: 14px;
        line-height: 32px;
      }
      p {
        font-size: 12px;
        color: #7b829d;
        line-height: 20px;
      }
    }
  }
}
.profile-main {
  margin: 30px 20px 40px;
  .tag-item {
    .tag-list {
      display: flex;
      flex-wrap: wrap;
      > span {
        display: block;
        line-height: 32px;
        background: #e9f3ff;
        border: 1px solid #cccccc;
        border-radius: 20px;
        padding: 0 10px;
        margin-top: 5px;
        margin-right: 5px;
        i {
          cursor: pointer;
          color: #ccc;
          &:hover {
            @include high_color1($highcolor-cheng);
          }
        }
      }
    }
  }
  .attribute-item {
    display: flex;
    .item {
      width: calc(50% - 20px);
      &:last-child {
        border-left: 1px solid #ecf0f8;
        padding-left: 20px;
      }
      .el-select {
        width: calc(100% - 80px);
      }
    }
  }
}
</style>

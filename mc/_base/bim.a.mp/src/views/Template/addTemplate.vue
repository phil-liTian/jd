<template>
  <div class="app-main addTemplate">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>新建模板</h1>
      </div>
      <div :key="jsonkey" class="page-main">
        <div class="add-item">
          <label><i class="red-icon">*</i>模板Code：</label>
          <div class="item-right">
            <el-input v-model="newTemp.code" size="small" />
          </div>
        </div>
        <div class="add-item">
          <label><i class="red-icon">*</i>中文标题：</label>
          <div class="item-right"><el-input v-model="newTemp.nameCN" size="small" /></div>
        </div>
        <div class="add-item">
          <label>英文标题：</label>
          <div class="item-right"><el-input v-model="newTemp.nameEN" size="small" /></div>
        </div>
        <div class="add-item">
          <label><i class="red-icon">*</i>模板类型：</label>
          <div class="item-right">
            <el-select v-model="newTemp.templateUsage" size="small" placeholder="请选择">
              <el-option v-for="item in usages" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </div>
        </div>

        <div class="add-item">
          <label>适用项目：</label>
          <div class="item-right">
            <el-radio v-model="newTemp.templateType" label="Common">所有项目</el-radio>
            <el-radio v-model="newTemp.templateType" label="Custom">指定项目</el-radio>
            <applyProject v-if="newTemp.templateType == 'Custom'" :projectids.sync="newTemp.projectIDs" />
          </div>
        </div>
        <div class="add-item">
          <label><i class="red-icon">*</i>模板搭建：</label>
          <div class="item-right">
            <el-button type="text" @click="jsonvisible = true">查看定义</el-button>
            <Build v-if="newTemp.definition" :usage.sync="newTemp.templateUsage" :tempbuild.sync="newTemp.definition" />
          </div>
        </div>
        <div class="add-item">
          <label>指标图表：</label>
          <div class="item-right chart-item">
            <div v-if="newTemp.definition" class="chart-left">
              <proptable v-if="behaviorMetadata" ref="proptableref" :tempdefinition="newTemp.definition" :templateUsage="newTemp.templateUsage" />
            </div>
            <div class="chart-right">
              <chart v-if="newTemp.definition" :charts="newTemp.definition.charts" />
            </div>
          </div>
        </div>
        <div class="save-btns">
          <el-button size="small"><router-link :to="manageProxy + '/manage/template'">返回</router-link></el-button>
          <el-popover v-model="savevisible" width="400" trigger="manual" placement="top-start">
            <div class="popover-title">保存</div>
            <div class="popover-content">
              <el-input
                v-model="newTemp.content"
                :rows="6"
                size="small"
                type="textarea"
                class="textarea"
                maxlength="100"
                placeholder="可输入模板描述信息，100字以内"
              />
              <div class="popover-btns">
                <el-button size="mini" round @click="savevisible = false">取消</el-button>
                <el-button size="mini" type="primary" round @click="save">确定</el-button>
              </div>
            </div>
            <el-button slot="reference" type="primary" size="small" @click="savevisible = true">保存</el-button>
          </el-popover>
        </div>
      </div>
      <el-dialog :close-on-click-modal="false" v-if="newTemp.definition" title="查看定义" :visible.sync="jsonvisible" width="40%">
        <editor :jsoncontent.sync="newTemp.definition" @changeEdit="changeEdit" />
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getTemplate, postTemplate, putTemplate } from '@/api/api'
import { getActor } from '@/api/biapi'
import Build from './build'
import applyProject from './applyProject'
import chart from './chart'
import editor from './editor'
import proptable from './components/proptable.vue'
import { templateUsages } from '../../datas/buildData'
import BI_config from '@/utils/config'
let guid = () => {
  let S4 = () => (((1 + Math.random()) * 0x10000) | 0).toString(16).substring(1)
  return S4() + S4() + '-' + S4() + '-' + S4() + '-' + S4() + '-' + S4() + S4() + S4()
}
export default {
  components: {
    Build,
    applyProject,
    chart,
    editor,
    proptable,
  },
  data() {
    var vm = this
    return {
      templateID: this.$route.params.templateID,
      newTemp: {},
      jsonvisible: false,
      editorOption: {},
      jsonkey: 0,
      savevisible: false,

      usages: templateUsages,
      manageProxy: BI_config.manageProxy,
    }
  },
  computed: {
    ...mapState({
      behaviorMetadata: state => state.behaviorMetadata,
      attrMetadata: state => state.attrMetadata,
      scatterMetadata: state => state.scatterMetadata,
    }),
  },
  created() {
    this.createdInit()
  },
  mounted() {},
  methods: {
    async createdInit() {
      let actorRes = await getActor()
      this.$store.commit('setActors', actorRes.data)
      if (this.templateID) {
        await getTemplate(this.templateID).then(v => {
          v.data.definition.columns = v.data.definition.columns ? v.data.definition.columns : []
          v.data.definition.charts = v.data.definition.charts ? v.data.definition.charts : []
          v.data.definition.columns.forEach(x => {
            x.uuid = guid()
            x.isEdit = false
          })
          this.newTemp = v.data
        })
      } else {
        this.newTemp = {
          code: '',
          nameCN: '',
          nameEN: '',
          content: '',
          templateUsage: 'Common',
          templateType: 'Common',
          projectIDs: [],
          definition: {
            components: [],
            columns: [],
            charts: [],
          },
        }
      }
    },
    getnewTemp() {},
    changeEdit(val) {
      this.jsonvisible = false
      if (val) {
        this.$set(this.newTemp, 'definition', val)
        this.jsonkey++
      }
    },
    saveEdit() {},

    save() {
      if (!this.newTemp.code) {
        this.$message({
          showClose: true,
          message: '模板Code不能为空',
          type: 'error',
        })
      } else if (!this.newTemp.nameCN) {
        this.$message({
          showClose: true,
          message: '中文标题不能为空',
          type: 'error',
        })
      } else if (this.newTemp.definition.components.length == 0) {
        this.$message({
          showClose: true,
          message: '模板不能为空',
          type: 'error',
        })
      } else {
        const eventcolumns = this.$refs['proptableref'].exportParam()
        if (!eventcolumns) {
          return
        }
        this.newTemp.definition.columns = eventcolumns.filter(x => !x.isEdit)
        this.newTemp.definition.columns.forEach(x => {
          delete x.isEdit
          delete x.uuid
        })
        // 计数器是否 阈值是否ok
        let isthresholdok = true
        this.newTemp.definition.components.forEach(x => {
          if (x.type === 'NumberPicker') {
            if (x.settings.countType === '1') {
              const threshold = x.settings.threshold
              if (!threshold[0] && threshold[0] !== 0 && !threshold[1] && threshold[1] !== 0) {
                x.settings.threshold = []
              } else if (threshold[0] && !threshold[1] && threshold[1] !== 0) {
                // x.settings.threshold = [threshold[0]]
                isthresholdok = false
              } else if (!threshold[0] && threshold[0] !== 0 && threshold[1]) {
                // x.settings.threshold = [threshold[1]]
                isthresholdok = false
              }
            }
          }
        })
        if (!isthresholdok) {
          this.$message({
            showClose: true,
            message: '计数器阈值不完整',
            type: 'error',
          })
          return
        }
        let dependentFixEventIDs = []
        this.newTemp.definition.components.forEach(component => {
          if (component.type == 'Event') {
            let eventsettings = component.settings.event
            if (eventsettings.isChange) {
              dependentFixEventIDs.push(...eventsettings.eventsCode)
            }
          } else if (component.settings.isFixed && component.settings.datasource == 'event') {
            dependentFixEventIDs.push(...component.settings.eventCode)
          }
        })

        this.newTemp.dependentFixEventIDs = [...new Set(dependentFixEventIDs)]
        // 指标
        const filterProps = this.$refs['proptableref'].exportpFilterParam()
        if (!filterProps) {
          return
        }
        this.newTemp.definition.filterProps = filterProps
        if (this.templateID) {
          putTemplate(this.newTemp)
            .then(v => {
              this.$message({
                message: '更新成功',
                type: 'success',
              })
              this.$router.push({ path: `${BI_config.manageProxy}/manage/template` })
            })
            .catch(v => {})
        } else {
          postTemplate(this.newTemp)
            .then(v => {
              this.$message({
                message: '保存成功',
                type: 'success',
              })
              this.$router.push({ path: `${BI_config.manageProxy}/manage/template` })
            })
            .catch(v => {})
        }
      }
    },
  },
}
</script>

<style lang="scss" scoped>
@import '@/assets/style/pages/addTemplate.scss';
.save-btns {
  display: flex;
  margin-left: 100px;
}
.popover-title {
  margin-bottom: 10px;
  color: #244159;
}
.popover-btns {
  display: flex;
  margin-top: 10px;
  justify-content: flex-end;
}
</style>

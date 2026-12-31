<template>
  <el-dialog :append-to-body="true" body-class="docdialog" width="830px" v-model="addvisible" title="文档创建" @close="closedialog">
    <div class="doccreate">
      <div class="item">
        <label><i class="redicon">*</i> 标题：</label><el-input v-model="docTitle"></el-input>
      </div>
      <div class="item">
        <label>关联业务：</label>
        <div class="retated">
          <div class="treebox">
            <div class="tree-head">{{ leftscale }}项</div>
            <!-- <el-input class="search-input" v-model="leftkeyword" size="mini" placeholder="请输入" suffix-icon="el-icon-search" @input="filterleft" /> -->
            <div class="relatedlist">
              <div class="itemlist" v-for="(list, index) in showList" :key="index">
                <div class="grouphead">
                  <el-icon @click="closegroup(index)">
                    <caret-bottom v-if="!list.isclose" />
                    <caret-right v-if="list.isclose" />
                  </el-icon>
                  <el-checkbox
                    v-model="list.checked"
                    :label="list.name"
                    :indeterminate="list.isIndeterminate"
                    @change="(t) => checkAllChange(t, index)"
                  ></el-checkbox>
                </div>
                <el-checkbox-group v-if="!list.isclose" v-model="relateds" @change="checkeditemChange">
                  <el-checkbox v-for="c in list.children" :key="c.id" :label="c.id">{{ c.name }}</el-checkbox>
                </el-checkbox-group>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="addvisible = false">取消</el-button>
        <el-button type="primary" @click="save">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted, computed, watch } from 'vue'
import { useStore } from 'vuex'
import { ElMessageBox, ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import _ from 'lodash'
import { docTemps } from './doctemp'
import { GetServiceGroup, Postdoclist, Putdoclist } from '@/api/docapi'

export default defineComponent({
  name: 'transfer',
  props: ['addVisible', 'addType', 'docinfo'],
  components: {},
  setup(props, context) {
    const route = useRoute()
    const router = useRouter()
    let addvisible = ref(props.addVisible)
    let addType = ref(props.addType)
    let docinfo = ref(props.docinfo)
    // 初始获取所有业务数据树，和已关联业务id，根据已关联业务id，禁用左侧相关业务，右侧展示相关业务
    let state = reactive({
      docTitle: '',
      copyData: [], // 拷贝原始数据
      relateds: [], // 已关联
      showList: [], // 显示数据
      checkedids: [], // 选择业务id
      allservice: [], //所有业务点
      leftscale: '', // 占比

      defaultProps: {
        label: 'name',
      },
    })

    // 编辑
    if (docinfo && docinfo.value && docinfo.value.id) {
      state.docTitle = docinfo.value.title
      state.relateds = docinfo.value.relateds
    }

    const init = async () => {
      // 所有业务 和 关联业务
      const res: any = await GetServiceGroup(1)
      state.copyData = _.cloneDeep(res)
      res.forEach((x: any) => {
        state.allservice = state.allservice.concat(x.children)
      })
      getShowList()
    }
    const getShowList = () => {
      const copylist = _.cloneDeep(state.copyData)
      state.showList = copylist
      initList()
    }
    const initList = () => {
      let newlist: any = _.cloneDeep(state.showList)
      const relateds: any = state.relateds
      newlist = newlist.map((x: any) => {
        const checkedItem = x.children.filter((c: any) => relateds.includes(c.id))
        if (checkedItem.length == 0) {
          x.checked = false
          x.isIndeterminate = false
        }
        if (checkedItem.length == x.children.length) {
          x.checked = true
          x.isIndeterminate = false
        }
        if (checkedItem.length > 0 && checkedItem.length < x.children.length) {
          x.checked = false
          x.isIndeterminate = true
        }
        return x
      })

      state.leftscale = relateds.length + '/' + state.allservice.length
      state.showList = newlist
    }
    const checkAllChange = (type: any, idx: number) => {
      const list: any = state.showList[idx]
      const ids = list.children.map((x: any) => x.id)
      if (type) {
        const newids: any = [...new Set([...state.relateds, ...ids])].sort()
        state.relateds = newids
      } else {
        state.relateds = state.relateds.filter((x) => !ids.includes(x))
      }
      initList()
    }
    const checkeditemChange = (item: any) => {
      initList()
    }
    const closegroup = (idx: number) => {
      let list: any = state.showList[idx]
      list.isclose = !list.isclose
    }

    const closedialog = () => {
      context.emit('closedialog')
    }

    const save = async () => {
      if (!state.docTitle) {
        ElMessage({
          type: 'error',
          message: '标题不能为空',
        })
        return
      }
      if (docinfo && docinfo.value && docinfo.value.id) {
        const copyitem: any = docinfo.value
        const param = {
          title: state.docTitle,
          relateds: state.relateds,
        }
        await Putdoclist(copyitem.id, param)
        context.emit('savedoclist')
      } else {
        const pid = route.query.docID ? Number(route.query.docID) : Number(route.query.docType)
        const content = addType.value === 'folder' ? '' : docTemps['temp' + route.query.docType].list[0].content
        const param = {
          title: state.docTitle,
          content: content,
          category: addType.value,
          relateds: state.relateds,
          state: 'draft',
          majorType: route.query.docType,
          pid,
        }
        Postdoclist(param).then((v: any) => {
          //文章创建成功跳转到编辑
          if (addType.value === 'article') {
            router.push({ path: '/a/mdocs/Oper/Markdown', query: { docType: route.query.docType, docID: v._id } })
          }
          context.emit('savedoclist')
        })
      }
      addvisible.value = false
    }

    let visible = computed(() => props.addVisible)
    watch(visible, (newValue, oldValue) => {
      addvisible.value = visible
    })

    onMounted(async () => {
      init()
    })
    return {
      ...toRefs(state),
      addvisible,
      checkAllChange,
      checkeditemChange,
      closegroup,
      closedialog,
      save,
    }
  },
})
</script>

<style lang="scss" scoped>
.docdialog {
  .doccreate {
    .item {
      display: flex;
      margin-bottom: 15px;
      label {
        flex-shrink: 0;
        width: 80px;
        line-height: 32px;
        .redicon {
          color: red;
        }
      }
      .el-input {
        width: 300px;
      }
      .retated {
        flex: 1;
        min-height: 300px;
        max-height: 400px;
        .treebox {
          border: 1px solid #dcdfe6;
          height: 100%;
          .tree-head {
            line-height: 32px;
            border-bottom: 1px solid #dcdfe6;
            padding-left: 10px;
          }
          .relatedlist {
            height: calc(100% - 60px);
            overflow: auto;
            .itemlist {
              padding-left: 5px;
              .grouphead {
                .el-icon {
                  width: 20px;
                  font-size: 18px;
                  margin-right: 5px;
                  cursor: pointer;
                }
              }
              .el-checkbox-group {
                padding-left: 25px;
                .el-checkbox {
                  height: 24px;
                }
                line-height: 24px;
              }
            }
          }
          .search-input {
            margin: 10px;
          }
        }
      }
    }
  }
}
</style>

<template>
  <el-dialog
    class="thmemBottomMenu addtagdialog el-dialog--tag"
    title="添加标签"
    :visible.sync="modelValue"
    width="800px"
    :append-to-body="true"
    @close="handleClose"
    :show-close="false"
  >
    <div class="dialog-body el-dialog--tag-body">
      <div class="el-scrollbar-col">
        <el-tree
          class="tag-el-tree"
          style="max-width: 400px"
          :data="defaultGroupList"
          node-key="id"
          default-expand-all
          :expand-on-click-node="false"
          :props="{ class: customNodeClass }"
          @node-click="handleClickNode"
        />
      </div>
      <div class="el-scrollbar-col">
        <el-form :model="searchForm" label-width="auto" size="large">
          <el-form-item label="">
            <el-input v-model="searchForm.tagGroupName" placeholder="请输入关键字" clearable icon="el-icon-search" @input="handleInput" />
          </el-form-item>
        </el-form>
        <template v-if="tagsChildren && tagsChildren.length">
          <el-checkbox-group v-model="stagingTag">
            <el-checkbox
              v-for="(item, index) in tagsChildren"
              :key="index"
              :label="item.label"
              :value="item.label"
              :disabled="isActive(item.label, 'active')"
              :checked="isActive(item.label, 'active')"
            ></el-checkbox>
          </el-checkbox-group>
        </template>
      </div>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" size="small" @click="handleCancel">取 消</el-button>
      <el-button type="primary" size="small" @click="handleSubmit">确 定</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { getLabelOptionsForFilter } from '@/api/common'

export default {
  props: ['modelValue', 'tags'],
  data() {
    return {
      searchForm: { tagGroupName: '' },
      defaultMapData: {},
      defaultGroupList: [],
      stagingTag: [],
      tagsChildren: [],
      filterTagChildren: [],

      tagData: [],
      list: [],
    }
  },
  components: {},
  watch: {
    tags: function(value) {
      if (value) {
        this.$emit('confirm-map', this.getMapTags(value))
      }
    },
  },
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
      grouppreset: state => state.grouppreset,
    }),
  },
  async created() {
    this.init()
    this.stagingTag = this.tags
  },
  methods: {
    async init() {
      // const res = await getLabelOptionsForFilter({ actor: 'user' })
      this.tagData = [
        {
          id: 0,
          value: 'custom',
          label: '自定义标签',
          isTag: false,
          isGroupLabel: false,
          children: [
            {
              id: 23360,
              value: '23360',
              label: '营销测试108',
              isTag: false,
              isGroupLabel: false,
              children: [
                {
                  id: 242213,
                  value: 'ces11',
                  group: 'ces11',
                  label: 'ces11',
                  isTag: true,
                  isGroupLabel: false,
                  uniqueID: '242213_ces11',
                },
                {
                  id: 242214,
                  value: 'ces12',
                  group: 'ces12',
                  label: 'ces12',
                  isTag: true,
                  isGroupLabel: false,
                  uniqueID: '242214_ces12',
                },
                {
                  id: 242215,
                  value: '复制了副本标签',
                  group: '复制了副本标签',
                  label: '复制了副本标签',
                  isTag: true,
                  isGroupLabel: false,
                  uniqueID: '242215_复制了副本标签',
                },
                {
                  id: 242277,
                  value: '集团吧',
                  group: '集团吧',
                  label: '集团吧',
                  isTag: true,
                  isGroupLabel: true,
                  uniqueID: '242277_集团吧',
                },
                {
                  id: 242315,
                  value: '标签项目',
                  group: '标签项目',
                  label: '标签项目',
                  isTag: true,
                  isGroupLabel: false,
                  uniqueID: '242315_标签项目',
                },
                {
                  id: 242317,
                  value: 'er4',
                  group: 'er4',
                  label: 'er4',
                  isTag: true,
                  isGroupLabel: false,
                  uniqueID: '242317_er4',
                },
              ],
              uniqueID: '23360_营销测试108',
            },
            {
              id: 23567,
              value: '23567',
              label: '成人分类108',
              isTag: false,
              isGroupLabel: false,
              children: [
                {
                  id: 242327,
                  value: '住建空间OMO',
                  group: '住建空间OMO',
                  label: '住建空间OMO',
                  isTag: true,
                  isGroupLabel: true,
                  uniqueID: '242327_住建空间OMO',
                },
              ],
              uniqueID: '23567_成人分类108',
            },
            {
              id: 24339,
              value: '24339',
              label: '用户价值度',
              isTag: false,
              isGroupLabel: false,
              children: [
                {
                  id: 244195,
                  value: '用户价值度_低',
                  group: '用户价值度_低',
                  label: '用户价值度_低',
                  isTag: true,
                  isGroupLabel: true,
                  uniqueID: '244195_用户价值度_低',
                },
                {
                  id: 244193,
                  value: '用户价值度_中',
                  group: '用户价值度_中',
                  label: '用户价值度_中',
                  isTag: true,
                  isGroupLabel: true,
                  uniqueID: '244193_用户价值度_中',
                },
                {
                  id: 244196,
                  value: '用户价值度_无',
                  group: '用户价值度_无',
                  label: '用户价值度_无',
                  isTag: true,
                  isGroupLabel: true,
                  uniqueID: '244196_用户价值度_无',
                },
                {
                  id: 244194,
                  value: '用户价值度_高',
                  group: '用户价值度_高',
                  label: '用户价值度_高',
                  isTag: true,
                  isGroupLabel: true,
                  uniqueID: '244194_用户价值度_高',
                },
              ],
              uniqueID: '24339_用户价值度',
            },
          ],
          uniqueID: '0_自定义标签',
        },
      ]
    },
    getMapTags(value = []) {
      const result = {}
      for (var key in this.defaultMapData) {
        const filterMapData = value.filter(item => this.defaultMapData[key].includes(item))
        if (filterMapData.length) {
          result[key] = filterMapData
        }
      }
      return result
    },
    findAllTagNodes(node, result = []) {
      // 如果当前节点的 isTag 属性为 true，添加到结果数组
      if (node?.isTag) {
        result.push(node)
      }
      // 如果当前节点有 children，递归查找子节点
      if (node?.children?.length > 0) {
        for (let child of node.children) {
          this.findAllTagNodes(child, result)
        }
      }
      return result
    },
    customNodeClass(data, node) {
      if (data?.isTag) {
        return 'is-tag'
      }
      return null
    },
    handleClickNode(e) {
      if (e.isTag) return
      this.getTags(e)
    },
    isActive(value, type) {
      if (type === 'active') {
        return this.tags.includes(value)
      }
    },
    handleClose() {
      this.searchForm.tagGroupName = ''
      this.$emit('update:modelValue', false)
    },
    handleCancel() {
      this.$emit('update:modelValue', false)
    },
    handleSubmit() {
      this.$emit('update:modelValue', false)
      const filterTag = this.stagingTag.filter(item => !this.tags.includes(item))
      this.$emit('confirm', filterTag)
    },
    handleInput(e) {
      this.tagsChildren = this.filterTagChildren.filter(item => item.label.match(new RegExp(e, 'gim')))
    },
    getTags(value) {
      const tagNodes = this.findAllTagNodes(value)
      this.tagsChildren = JSON.parse(JSON.stringify(tagNodes))
      this.filterTagChildren = JSON.parse(JSON.stringify(tagNodes))
    },
    flattenTags(tags) {
      const result = {}
      let labelKey = ''

      function traverse(tag, depth) {
        if (depth === 0) labelKey = tag.label
        if (tag.isTag) {
          if (!result[labelKey]) {
            result[labelKey] = []
          }
          result[labelKey].push(tag.label)
        } else if (tag.children) {
          tag.children.forEach(child => traverse(child, depth + 1))
        }
      }
      tags.forEach(tag => traverse(tag, 0))
      return result
    },
    getData() {
      this.defaultGroupList = this.tagData
      this.defaultMapData = this.flattenTags(this.defaultGroupList) // 先进行分组
      this.getTags(this.defaultGroupList[0])
    },
  },
  mounted() {
    this.getData()
  },
}
</script>

<style lang="scss">
.el-dialog--tag {
  .tag-el-tree {
    .el-tree-node__content:hover {
      background: none !important;
    }
    .is-tag {
      > .el-tree-node__content {
        cursor: not-allowed;
      }
    }
  }
  .is-current:not(.is-tag) {
    > .el-tree-node__content {
      .el-tree-node__label {
        color: var(--el-color-primary);
      }
    }
  }
  .el-dialog__body {
    padding-top: 10px !important;
  }
  .el-form {
    .el-input {
      padding: 0 0 10px;
      .el-input__wrapper {
        border-radius: 20px !important;
      }
    }
  }
  .el-dialog--tag-body {
    display: flex;
    height: 430px;
    .el-scrollbar-col {
      flex: 1;
      min-height: 100%;
      position: relative;
      & + .el-scrollbar-col {
        border-left: 1px solid #e8ecf6;
        padding: 0 15px;
        .el-scrollbar {
          height: calc(100% - 50px);
        }
      }
    }
    .el-checkbox-group {
      .el-checkbox {
        display: inline-flex;
        width: 50%;
        margin-right: 0;
        height: 32px;
        line-height: 32px;
        align-items: center;
        .el-checkbox__label {
          text-overflow: ellipsis;
          overflow: hidden;
          white-space: nowrap;
        }
      }
    }
  }
  .dialog-footer {
    text-align: right;
    margin-top: 0 !important;
  }
}
</style>

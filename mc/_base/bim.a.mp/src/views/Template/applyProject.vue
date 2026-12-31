<template>
  <div v-if="applyList" class="applyProject">
    <div v-for="(p, i) in applyList" :key="i" class="apply-item">
      <span class="wordellipsis">{{ p }}<i @click="delProject(i)"/></span>
    </div>
    <!-- <div>
      <el-input v-model="addVal" size="small" class="addInput" @input="inputChange" />
      <ul>
        <li></li>
      </ul>
    </div> -->
    <el-autocomplete
      v-if="addInput"
      v-model="addVal"
      :fetch-suggestions="querySearchAsync"
      value-key="name"
      size="small"
      placeholder="请输入内容"
      class="addInput"
      @select="handleSelect"
    />
    <el-button type="text" @click="addProject">+添加项目</el-button>
  </div>
</template>

<script>
import { getProjectList } from '@/api/api'
export default {
  props: {
    projectids: {
      type: Array,
      default: function() {
        return []
      },
    },
  },
  data() {
    return {
      applyList: null,
      addInput: false,
      addVal: '',
      allProjects: null,
    }
  },
  created() {},
  mounted() {
    this.getAll()
  },
  methods: {
    inputChange(item) {},
    getAll() {
      getProjectList().then(v => {
        this.allProjects = v.data
        let showids = this.allProjects.filter(x => {
          return this.projectids.includes(x.id)
        })
        this.applyList = showids.map(x => {
          return x.name + '(' + x.id + ')'
        })
      })
    },
    addProject() {
      this.addInput = true
    },
    delProject(i) {
      this.applyList.splice(i, 1)
      this.projectids.splice(i, 1)
    },
    querySearchAsync(queryString, cb) {
      var restaurants = this.allProjects.filter(x => {
        return !this.projectids.includes(x.id)
      })
      var results = queryString ? restaurants.filter(this.createStateFilter(queryString)) : restaurants

      clearTimeout(this.timeout)
      this.timeout = setTimeout(() => {
        cb(results)
      }, 200)
    },
    createStateFilter(queryString) {
      return state => {
        return state.name.toLowerCase().includes(queryString.toLowerCase()) || state.id.toString().includes(queryString.toLowerCase())
      }
    },
    handleSelect(item) {
      this.addInput = false
      let list = item.name + '(' + item.id + ')'
      this.applyList.push(list)
      this.projectids.push(item.id)
      this.addVal = ''
    },
  },
}
</script>

<style lang="scss" scoped>
.applyProject {
  line-height: 32px;
  display: flex;
  flex-wrap: wrap;
  .apply-item {
    display: inline-block;
    margin-right: 10px;
    span {
      display: inline-block;
      border-radius: 20px;
      background: #e9f3ff;
      border: 1px solid #cdd6e1;
      font-size: 14px;
      color: #7b829e;
      padding: 0 10px;
      height: 32px;
      line-height: 30px;
      position: relative;
      cursor: pointer;
      width: 161px;
      text-overflow: ellipsis;
      i {
        display: none;
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        text-align: center;
        line-height: 100%;
        border-radius: 30px;
        background: #929daa;
        border: 1px solid #929daa;
        color: #fff;
        &::before {
          content: '删除';
          line-height: 30px;
          font-size: 14px;
        }
      }
      &:hover {
        i {
          display: block;
        }
      }
    }
  }
  .addInput {
    display: inline-block;
    width: 330px;
    margin-right: 10px;
  }
}
</style>

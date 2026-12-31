# mc_vue3_project

1。copy 项目整体到对应的 git 项目下，全局搜索 xxxxx 替换为自己的项目名称， 搜索 /a/shopping 替换为自己项目的目录
2。运行 npm i
3。src/store/user.ts 中 getPermission() 方法中 对自己的项目 siteID 进行筛选（新项目可向徐加银申请，老项目咨询）进行权限点筛查
4。 api 可在 src/api 目录先新建自己项目文件 xxx.ts 文件
5。页面直接在 src/views 下面添加按照给出的两个模板样式添加
page.ts 文件说明：
{ title:'xxxx' 当前文件标题
appId: '4', //商场层：5, 运营层 4, 集团层 15. 40:商户
activeMenu:'listTemp', // 当前活跃菜单名称
permission:[''],// 权限点 与 siteID 相关
}
6。项目中用到的 elementplus 组件以及 icon，使用到的 src/utils 目录下所有的方法以及 src/api 目录下的 api 均可自动引用 ，无需手动引入
7。项目中导出功能为基础功能均按照导出功能模板即可
8。页面访问地址为https://f.mp-t.mallcoo.cn:8082/a/shopping/formTemp
9。结合 AI 目前提示语为 比如生成 table 表格可使用，
第一步： @/src/views/listTemp 按照这个文件格式把 @/src/views/xxx.ts（一般为。net 项目中的.schtml 文件可以分功能段截取太长无法翻译） 文件 翻译为 vue3 使用 elementplus 组件。
翻译完后可提示 ai 再第二步：在@/src/api/ 文件夹下新增 template.ts 文件 参考@/src/api/general.ts 新增一个名字为 getTemplateListAPI 的接口名字 get 方法调用接口 api/template/add

使用过程中遇到问题直接联系，有好的推荐也可以直接修改功能分享到群

```sh
npm run dev
```

### Type-Check, Compile and Minify for Production

```sh
npm run build
```

### Lint with [ESLint](https://eslint.org/)

```sh
npm run lint
```

# vue-inset-loader 本地改造版

Author：zhuhongda

原项目地址：[vue-inset-loader](https://github.com/1977474741/vue-inset-loader)

#### 编译阶段在 sfc 模板指定位置插入自定义内容，适用于 webpack 构建的 vue 应用，常用于小程序需要全局引入组件的场景。（由于小程序没有开放根标签，没有办法在根标签下追加全局标签，所以要使用组件必须在当前页面引入组件标签）

### 外部依赖资源

```
"dependencies": {
  "vue-template-compiler": "^2.6.10",
  "strip-json-comments": "^2.0.1"
}
```

### 添加loader到vue.config.js 

```
const vueInsetLoader = path.resolve(__dirname, './loader/vue-inset-loader/index')

module.exports = {
  chainWebpack: (config) => {
    config.module
      .rule('vue')
      .test(/\.vue$/)
      .use(vueInsetLoader)
      .loader(vueInsetLoader)
      .options({
        insetPath: path.resolve(__dirname, './src/inset.json'),
        pagesPath: path.resolve(__dirname, './src/pages.json'),
      })
      .end()
  }
}
```

### 配置说明
#### inset.json

```
{
  "config": [
    {
      "label": "mc-ccc",
      "template": "<mc-ccc ref="xxx"></mc-ccc>"
    },
    {
      "label": "mc-abc",
      "template": "<mc-abc></mc-abc>"
    }
  ],
  "insetLabels": ["mc-ccc"]
}
```
- `config` (default: `[]`) 需要嵌入的配置标签列表
   - `label`(default: `''`) 标签名称
   - `template`(default: `''`) 标签模板
   - `excludeRoutePath`(default: `[]`) 指定全局嵌入时不需要嵌入的页面
   - `platform`(default: `['h5','mp-weixin','mp-alipay']`) 需要嵌入的平台，如需更改可自行组合
- `insetLabels`(default: `[]`) 嵌入到全局页面的标签，打包后会嵌入到所有页面
- `insetRootEle`(default: `"view"`) 嵌入页面的根元素的标签类型，支持正则，比如匹配任意标签 ".\*"

#### pages.json

```
"pages": [
  {
    "path": "v/xxx/xxx",
    "style": {
      "insetLabels": ["mc-abc"]
    }
  }
]

```
- `insetLabels`(default: `[]`) 嵌入到当前页面的标签，打包后只会嵌入到当前页面
- `insetRootEle`(default: `"view"`) 嵌入页面的根元素的标签类型，支持正则，比如匹配任意标签 ".\*"，优先级高于全局配置

import { assets as brandAssets } from '../BrandDetail/index.config'

// Figma 4671:78660：图片和图标素材
export const assets = {
  'nav-return': brandAssets['nav-return'],
  play: brandAssets.play,
}

// 默认排版遵循设计稿，接口内联样式及图片链接仍由后台内容决定
export const richTagStyle = {
  p: 'margin:0;line-height:1.5',
  img: 'max-width:100%;height:auto',
  ul: 'padding-left:1.5em;margin:0',
  ol: 'padding-left:1.5em;margin:0',
  li: 'margin:0 0 1em;line-height:1.5',
  table: 'max-width:100%',
}

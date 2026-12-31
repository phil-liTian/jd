/**
 * 注入 publicPath 全局变量的插件
 */

export function injectPublicPathPlugin(sitePath) {
  return {
    name: 'inject-public-path',
    transformIndexHtml(html) {
      const scriptTag = `<script>window.publicPath='${sitePath}';window.baseUrl='${sitePath}';window.projectUrl='${sitePath}';</script>`;
      return html.replace('</head>', `${scriptTag}</head>`);
    }
  };
}
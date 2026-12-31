/**
 * 动态设置favicon的简单方法
 * @param faviconUrl favicon的在线链接
 */
export function setFavicon(faviconUrl: string): void {
  // 查找现有的favicon元素
  let faviconElement = document.querySelector('link[rel*="icon"]') as HTMLLinkElement;
  
  // 如果不存在，创建一个新的
  if (!faviconElement) {
    faviconElement = document.createElement('link');
    faviconElement.rel = 'icon';
    document.head.appendChild(faviconElement);
  }
  
  // 设置新的favicon链接
  faviconElement.href = faviconUrl;
}


// import.meta.env.VITE_PIC_URL
try { 
  setFavicon('https://mem-i1-uat.shenyekeji.com/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico')
} catch(err) {
  console.log('err', err);
}
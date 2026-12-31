/*
 * @Author: phil
 * @Date: 2025-10-20 17:44:00
 */

/**
 * 动态创建script标签加载JS文件
 * @param url JS文件URL
 * @param options 配置选项
 * @returns Promise<HTMLScriptElement>
 */
export function loadScript(
  url: string,
  options: {
    id?: string;
    async?: boolean;
    defer?: boolean;
    crossOrigin?: string;
    integrity?: string;
    type?: string;
    charset?: string;
    onLoad?: (script: HTMLScriptElement) => void;
    onError?: (error: Event) => void;
  } = {}
): Promise<HTMLScriptElement> {
  return new Promise((resolve, reject) => {
    // 检查是否已经存在相同ID的script标签
    if (options.id && document.getElementById(options.id)) {
      const existingScript = document.getElementById(options.id) as HTMLScriptElement;
      resolve(existingScript);
      return;
    }

    // 创建script元素
    const script = document.createElement('script');
    script.src = url;

    // 设置属性
    if (options.id) script.id = options.id;
    if (options.async) script.async = true;
    if (options.defer) script.defer = true;
    if (options.crossOrigin) script.crossOrigin = options.crossOrigin;
    if (options.integrity) script.integrity = options.integrity;
    if (options.type) script.type = options.type;
    if (options.charset) script.charset = options.charset;

    // 加载成功回调
    script.onload = () => {
      if (options.onLoad) options.onLoad(script);
      resolve(script);
    };

    // 加载失败回调
    script.onerror = (error: Event | string) => {
      if (options.onError) options.onError(error as Event);
      reject(error);
    };

    // 添加到文档
    document.head.appendChild(script);
  });
}

/**
 * 批量加载多个JS文件
 * @param urls JS文件URL数组
 * @param options 配置选项
 * @returns Promise<HTMLScriptElement[]>
 */
export function loadScripts(
  urls: string[],
  options: {
    idPrefix?: string;
    async?: boolean;
    defer?: boolean;
    crossOrigin?: string;
    integrity?: string;
    type?: string;
    charset?: string;
    onLoad?: (script: HTMLScriptElement, index: number) => void;
    onError?: (error: Event, index: number) => void;
  } = {}
): Promise<HTMLScriptElement[]> {
  const promises = urls.map((url, index) => {
    const scriptOptions = {
      ...options,
      id: options.idPrefix ? `${options.idPrefix}-${index}` : undefined,
      onLoad: options.onLoad ? (script: HTMLScriptElement) => options.onLoad!(script, index) : undefined,
      onError: options.onError ? (error: Event) => options.onError!(error, index) : undefined,
    };
    return loadScript(url, scriptOptions);
  });

  return Promise.all(promises);
}

/**
 * 移除指定的script标签
 * @param id script标签的ID
 */
export function removeScript(id: string): void {
  const script = document.getElementById(id);
  if (script && script.tagName === 'SCRIPT') {
    script.remove();
  }
}

/**
 * 检查script是否已加载
 * @param id script标签的ID
 * @returns boolean
 */
export function isScriptLoaded(id: string): boolean {
  return !!document.getElementById(id);
}

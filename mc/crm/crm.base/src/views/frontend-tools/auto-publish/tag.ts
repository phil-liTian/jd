/** 校验 Git tag 名称（完整引用为 refs/tags/<name>）。 */
export function getTagNameError(name: string): string {
  if (!name) return '请输入统一的 tag 名称';
  if (
    name.startsWith('-') ||
    name.endsWith('.') ||
    name.includes('..') ||
    name.includes('@{') ||
    /[\x00-\x20\x7f~^:?*\[\\]/.test(name) ||
    name.split('/').some((part) => !part || part.startsWith('.') || part.endsWith('.lock'))
  ) {
    return 'tag 名称不符合 Git 规则，请勿使用空格、特殊字符或无效路径';
  }
  return '';
}

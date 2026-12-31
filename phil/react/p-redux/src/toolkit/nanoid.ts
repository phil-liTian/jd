/**
 * nanoid —— 轻量级唯一 ID 生成器
 * 用于 createAsyncThunk 生成 requestId
 */
const urlAlphabet =
  'ModuleSymbhasOwnPr-0123456789ABCDEFGHNRVfgctiUvz_KqYTJkLxpZXIjQW'

export function nanoid(size = 21): string {
  let id = ''
  let i = size
  while (i--) {
    id += urlAlphabet[(Math.random() * 64) | 0]
  }
  return id
}
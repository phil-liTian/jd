// 根据名字生成稳定的头像底色
const COLORS = ['#5865f2', '#f57c00', '#43a047', '#8e24aa', '#e53935', '#00897b']

export function avatarColor(name: string): string {
  let sum = 0
  for (const ch of name) sum += ch.charCodeAt(0)
  return COLORS[sum % COLORS.length]
}

export function humanSize(bytes: number): string {
  if (bytes >= 1024 * 1024) return (bytes / 1024 / 1024).toFixed(1) + ' MB'
  if (bytes >= 1024) return (bytes / 1024).toFixed(1) + ' KB'
  return bytes + ' B'
}
